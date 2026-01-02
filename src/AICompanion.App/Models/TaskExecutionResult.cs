namespace AICompanion.App.Models;

/// <summary>
/// Result of task execution by ITaskExecutor implementations.
/// Contains success status, output information, and execution metrics.
/// </summary>
public class TaskExecutionResult
{
    /// <summary>
    /// Indicates if task executed successfully.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Path to generated output file (Excel, text file, etc.)
    /// Null if task produces no file output.
    /// </summary>
    public string? OutputPath { get; set; }

    /// <summary>
    /// Human-readable summary of execution result.
    /// Examples:
    /// - "Created multiplication_table.xlsx with 10x10 grid"
    /// - "Generated config.json with 5 settings"
    /// - "Executed command successfully: dir *.cs (15 files found)"
    /// </summary>
    public string? Summary { get; set; }

    /// <summary>
    /// Error message if execution failed.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Execution duration in milliseconds.
    /// </summary>
    public int DurationMs { get; set; }

    /// <summary>
    /// Number of retry attempts made (0 if succeeded on first try).
    /// </summary>
    public int RetryCount { get; set; }
}
