using System.IO;

namespace AICompanion.App.Configuration;

/// <summary>
/// Configuration options for TaskExecutorService.
/// Maps to "TaskExecutor" section in appsettings.json.
/// </summary>
public class TaskExecutorOptions
{
    /// <summary>
    /// Output directory for generated files.
    /// Default: C:\Users\{username}\Documents\AICompanion\Output
    /// </summary>
    public string OutputDirectory { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        "AICompanion",
        "Output");

    /// <summary>
    /// Maximum retry attempts for failed task execution.
    /// Default: 3
    /// </summary>
    public int MaxRetries { get; set; } = 3;

    /// <summary>
    /// Delay between retry attempts in milliseconds.
    /// Exponential backoff: delay * (retryCount ^ 2)
    /// Default: 2000ms (2 seconds)
    /// </summary>
    public int RetryDelayMs { get; set; } = 2000;

    /// <summary>
    /// Maximum number of concurrent task executions across all workers.
    /// Default: 3
    /// </summary>
    public int MaxConcurrentExecutions { get; set; } = 3;

    /// <summary>
    /// Default energy consumption percentage for tasks (if complexity not determined).
    /// Default: 5%
    /// </summary>
    public int DefaultEnergyConsumption { get; set; } = 5;

    /// <summary>
    /// Cooldown period after rate limit hit (milliseconds).
    /// Default: 60000ms (1 minute)
    /// </summary>
    public int RateLimitCooldownMs { get; set; } = 60000;
}
