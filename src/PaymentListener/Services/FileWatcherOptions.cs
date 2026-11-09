namespace PaymentListener.Services;

public sealed class FileWatcherOptions
{
    public string InputDirectory { get; set; } = "data/incoming";
    public string ProcessedDirectory { get; set; } = "data/processed";
    public string RejectedDirectory { get; set; } = "data/rejected";
}