using System.Text.Json;
using System.Threading.Channels;
using Microsoft.Extensions.Options;

namespace PaymentListener.Services;

public sealed class PaymentFileWatcher : BackgroundService
{
    private static readonly TimeSpan StabilityInterval = TimeSpan.FromMilliseconds(250);
    private const int StabilityAttempts = 40;

    private readonly FileWatcherOptions _options;
    private readonly PaymentFileProcessor _processor;
    private readonly IHostEnvironment _environment;
    private readonly ILogger<PaymentFileWatcher> _logger;
    private readonly Channel<string> _fileQueue = Channel.CreateUnbounded<string>(new UnboundedChannelOptions
    {
        SingleReader = true,
        SingleWriter = false
    });
    private readonly HashSet<string> _queuedFiles = new(StringComparer.OrdinalIgnoreCase);
    private readonly object _queueLock = new();

    public PaymentFileWatcher(
        IOptions<FileWatcherOptions> options,
        PaymentFileProcessor processor,
        IHostEnvironment environment,
        ILogger<PaymentFileWatcher> logger)
    {
        _options = options.Value;
        _processor = processor;
        _environment = environment;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var inputDirectory = ResolveDirectory(_options.InputDirectory);
        var processedDirectory = ResolveDirectory(_options.ProcessedDirectory);
        var rejectedDirectory = ResolveDirectory(_options.RejectedDirectory);

        Directory.CreateDirectory(inputDirectory);
        Directory.CreateDirectory(processedDirectory);
        Directory.CreateDirectory(rejectedDirectory);

        using var watcher = new FileSystemWatcher(inputDirectory, "*.json")
        {
            NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size
        };
        watcher.Created += (_, args) => EnqueueFile(args.FullPath);
        watcher.Changed += (_, args) => EnqueueFile(args.FullPath);
        watcher.Renamed += (_, args) => EnqueueFile(args.FullPath);
        watcher.Error += (_, args) =>
        {
            _logger.LogWarning(args.GetException(), "File watcher reported an error; rescanning the input directory.");
            try
            {
                foreach (var path in Directory.EnumerateFiles(inputDirectory, "*.json", SearchOption.TopDirectoryOnly))
                {
                    EnqueueFile(path);
                }
            }
            catch (IOException exception)
            {
                _logger.LogError(exception, "Unable to rescan the payment input directory.");
            }
        };
        watcher.EnableRaisingEvents = true;

        foreach (var path in Directory.EnumerateFiles(inputDirectory, "*.json", SearchOption.TopDirectoryOnly))
        {
            EnqueueFile(path);
        }

        await foreach (var path in _fileQueue.Reader.ReadAllAsync(stoppingToken))
        {
            var shouldRetry = false;
            try
            {
                shouldRetry = await ProcessFileAsync(path, processedDirectory, rejectedDirectory, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Payment file processing failed; the file remains in the input folder.");
                shouldRetry = File.Exists(path);
            }
            finally
            {
                lock (_queueLock)
                {
                    _queuedFiles.Remove(path);
                }
            }

            if (shouldRetry && !stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
                EnqueueFile(path);
            }
        }
    }

    private void EnqueueFile(string path)
    {
        if (!string.Equals(Path.GetExtension(path), ".json", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var fullPath = Path.GetFullPath(path);
        lock (_queueLock)
        {
            if (_queuedFiles.Add(fullPath))
            {
                _fileQueue.Writer.TryWrite(fullPath);
            }
        }
    }

    private async Task<bool> ProcessFileAsync(
        string path,
        string processedDirectory,
        string rejectedDirectory,
        CancellationToken cancellationToken)
    {
        var stream = await OpenWhenReadyAsync(path, cancellationToken);
        if (stream is null)
        {
            _logger.LogWarning("Payment file did not become available for reading and remains in the input folder.");
            return File.Exists(path);
        }

        var archiveDirectory = processedDirectory;
        await using (stream)
        {
            try
            {
                var result = await _processor.ProcessAsync(stream, cancellationToken);
                if (result.RowErrors.Count > 0)
                {
                    _logger.LogWarning(
                        "Payment file processed with {AcceptedCount} accepted, {DuplicateCount} duplicate, and {InvalidCount} invalid rows. Details: {RowErrors}",
                        result.AcceptedCount,
                        result.DuplicateCount,
                        result.RowErrors.Count,
                        string.Join("; ", result.RowErrors));
                }
                else
                {
                    _logger.LogInformation(
                        "Payment file processed with {AcceptedCount} accepted and {DuplicateCount} duplicate rows.",
                        result.AcceptedCount,
                        result.DuplicateCount);
                }
            }
            catch (JsonException)
            {
                _logger.LogWarning("Payment file contains malformed JSON and will be rejected.");
                archiveDirectory = rejectedDirectory;
            }
            catch (InvalidDataException)
            {
                _logger.LogWarning("Payment file must contain a JSON array and will be rejected.");
                archiveDirectory = rejectedDirectory;
            }
        }

        MoveToArchive(path, archiveDirectory);
        return false;
    }

    private static async Task<FileStream?> OpenWhenReadyAsync(string path, CancellationToken cancellationToken)
    {
        long? previousLength = null;
        DateTime previousWriteTime = default;

        for (var attempt = 0; attempt < StabilityAttempts; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                var fileInfo = new FileInfo(path);
                if (!fileInfo.Exists)
                {
                    return null;
                }

                if (previousLength == fileInfo.Length && previousWriteTime == fileInfo.LastWriteTimeUtc)
                {
                    try
                    {
                        return new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None);
                    }
                    catch (IOException)
                    {
                    }
                }

                previousLength = fileInfo.Length;
                previousWriteTime = fileInfo.LastWriteTimeUtc;
            }
            catch (IOException)
            {
            }

            await Task.Delay(StabilityInterval, cancellationToken);
        }

        return null;
    }

    private static void MoveToArchive(string sourcePath, string archiveDirectory)
    {
        var destinationPath = Path.Combine(archiveDirectory, Path.GetFileName(sourcePath));
        if (File.Exists(destinationPath))
        {
            var name = Path.GetFileNameWithoutExtension(sourcePath);
            var extension = Path.GetExtension(sourcePath);
            destinationPath = Path.Combine(archiveDirectory, $"{name}-{DateTimeOffset.UtcNow:yyyyMMddHHmmssfff}-{Guid.NewGuid():N}{extension}");
        }

        File.Move(sourcePath, destinationPath);
    }

    private string ResolveDirectory(string path) =>
        Path.GetFullPath(path, _environment.ContentRootPath);
}