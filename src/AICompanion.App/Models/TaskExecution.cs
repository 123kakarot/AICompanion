namespace AICompanion.App.Models;

/// <summary>
/// Database entity for tracking task execution history.
/// Stores interpretation, execution status, results, and metrics.
/// </summary>
public class TaskExecution : BaseEntity
{
    /// <summary>
    /// Foreign key to TaskItem being executed.
    /// </summary>
    public int TaskId { get; set; }

    /// <summary>
    /// Foreign key to AI worker executing the task.
    /// </summary>
    public int WorkerId { get; set; }

    /// <summary>
    /// Interpreted task type as string (for historical record).
    /// </summary>
    public string InterpretedType { get; set; } = string.Empty;

    /// <summary>
    /// JSON-serialized interpretation parameters.
    /// Preserves full interpretation for debugging and auditing.
    /// </summary>
    public string? InterpretedParameters { get; set; }

    /// <summary>
    /// Path to generated output file (if any).
    /// </summary>
    public string? OutputPath { get; set; }

    /// <summary>
    /// Execution status: Pending, Running, Completed, Failed.
    /// </summary>
    public string Status { get; set; } = "Pending";

    /// <summary>
    /// Error message if execution failed.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Number of retry attempts made.
    /// </summary>
    public int RetryCount { get; set; }

    /// <summary>
    /// Timestamp when execution started.
    /// </summary>
    public DateTime StartedAt { get; set; }

    /// <summary>
    /// Timestamp when execution completed (success or failure).
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// Execution duration in milliseconds.
    /// </summary>
    public int? DurationMs { get; set; }

    /// <summary>
    /// Worker energy consumed by this execution (percentage points).
    /// </summary>
    public int EnergyConsumed { get; set; } = 5;

    // Navigation properties
    public virtual TaskItem Task { get; set; } = null!;
    public virtual AiWorker Worker { get; set; } = null!;
}
