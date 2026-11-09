using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PaymentListener.Models;
using PaymentListener.Services;

namespace PaymentListener.Tests;

public class PaymentFileProcessorTests
{
    [Fact]
    public async Task ProcessAsync_AcceptsValidRowsAndSkipsInvalidAndDuplicateRows()
    {
        var repository = new InMemoryPaymentRepository();
        var processor = new PaymentFileProcessor(repository);
        const string json = """
            [
              { "ppsn": "1234567T", "schemeCode": "SCHEME-A", "amount": 125.50, "entitlementDate": "2026-11-06" },
              { "ppsn": "", "schemeCode": "SCHEME-A", "amount": 20, "entitlementDate": "2026-11-06" },
              { "ppsn": "1234567t", "schemeCode": "scheme-a", "amount": 999, "entitlementDate": "2026-11-06" }
            ]
            """;

        await using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
        var result = await processor.ProcessAsync(stream, CancellationToken.None);

        Assert.Equal(1, result.AcceptedCount);
        Assert.Equal(1, result.DuplicateCount);
        Assert.Single(result.RowErrors);
        Assert.Contains("Row 2", result.RowErrors[0]);

        var payment = Assert.Single(repository.GetAll());
        Assert.Equal(125.50m, payment.Amount);
        Assert.Equal(new DateOnly(2026, 11, 6), payment.EntitlementDate);
    }

    [Fact]
    public async Task ProcessAsync_RequiresArrayRoot()
    {
        var processor = new PaymentFileProcessor(new InMemoryPaymentRepository());
        await using var stream = new MemoryStream(Encoding.UTF8.GetBytes("{}"));

        await Assert.ThrowsAsync<InvalidDataException>(() => processor.ProcessAsync(stream, CancellationToken.None));
    }

    [Fact]
    public async Task ProcessAsync_ThrowsForMalformedJson()
    {
        var processor = new PaymentFileProcessor(new InMemoryPaymentRepository());
        await using var stream = new MemoryStream(Encoding.UTF8.GetBytes("["));

        await Assert.ThrowsAnyAsync<JsonException>(() => processor.ProcessAsync(stream, CancellationToken.None));

    }
}

public class PaymentFileWatcherTests
{
    [Fact]
    public async Task Watcher_StoresPaymentAndArchivesInputFile()
    {
        var root = Path.Combine(Path.GetTempPath(), $"PaymentListener.Tests.{Guid.NewGuid():N}");
        Directory.CreateDirectory(root);

        try
        {
            var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings { ContentRootPath = root });
            builder.Logging.ClearProviders();
            builder.Services.AddSingleton<InMemoryPaymentRepository>();
            builder.Services.AddSingleton<PaymentFileProcessor>();
            builder.Services.Configure<FileWatcherOptions>(options =>
            {
                options.InputDirectory = "incoming";
                options.ProcessedDirectory = "processed";
                options.RejectedDirectory = "rejected";
            });
            builder.Services.AddHostedService<PaymentFileWatcher>();

            using var host = builder.Build();
            var repository = host.Services.GetRequiredService<InMemoryPaymentRepository>();
            await host.StartAsync();

            var inputPath = Path.Combine(root, "incoming", "batch.json");
            var archivedPath = Path.Combine(root, "processed", "batch.json");
            await File.WriteAllTextAsync(inputPath, """
                [{ "ppsn": "1234567T", "schemeCode": "SCHEME-A", "amount": 125.50, "entitlementDate": "2026-11-06" }]
                """);

            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            while (!File.Exists(archivedPath))
            {
                await Task.Delay(50, timeout.Token);
            }

            Assert.Single(repository.GetAll());
            await host.StopAsync();
        }
        finally
        {
            if (Directory.Exists(root))
            {
                Directory.Delete(root, recursive: true);
            }
        }
    }
}