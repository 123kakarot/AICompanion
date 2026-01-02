using AICompanion.App.Models.Enums;

namespace AICompanion.App.Models;

/// <summary>
/// Represents a task managed by the AI companion.
/// Supports soft delete for audit trail.
/// </summary>
public class TaskItem : SoftDeleteEntity
{
    /// <summary>Task title/summary.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Detailed description of the task.</summary>
    public string? Description { get; set; }

    /// <summary>Category for organization.</summary>
    public TaskCategory Category { get; set; } = TaskCategory.General;

    /// <summary>Location context (e.g., "Work A", "Home", "Office B").</summary>
    public string? Location { get; set; }

    /// <summary>Task deadline (optional).</summary>
    public DateTime? Deadline { get; set; }

    /// <summary>Priority level.</summary>
    public TaskPriority Priority { get; set; } = TaskPriority.Normal;

    /// <summary>Current status.</summary>
    public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;

    /// <summary>Last reminder sent time.</summary>
    public DateTime? LastReminderAt { get; set; }

    /// <summary>Notes or additional context.</summary>
    public string? Notes { get; set; }

    /// <summary>ID of the AI worker assigned to this task (nullable).</summary>
    public int? AssignedWorkerId { get; set; }

    /// <summary>Navigation property to the assigned AI worker.</summary>
    public virtual AiWorker? AssignedWorker { get; set; }

    /// <summary>ID of the project this task belongs to (optional).</summary>
    public int? ProjectId { get; set; }

    /// <summary>Navigation property to the project.</summary>
    public virtual Project? Project { get; set; }

    /// <summary>Position in worker's task queue (1 = first, 2 = second, etc.).</summary>
    public int? QueuePosition { get; set; }

    /// <summary>Timestamp when task was assigned to worker.</summary>
    public DateTime? AssignedAt { get; set; }

    /// <summary>Timestamp when task started execution.</summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>Timestamp when task completed/cancelled.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Cancellation reason if status is Cancelled.</summary>
    public string? CancellationReason { get; set; }

    /// <summary>Task execution progress (0-100).</summary>
    public int ProgressPercentage { get; set; } = 0;

    /// <summary>Current status message (e.g., "Processing file 3 of 10").</summary>
    public string? StatusMessage { get; set; }

    /// <summary>Estimated completion time.</summary>
    public DateTime? EstimatedCompletionTime { get; set; }

    /// <summary>Output file path or result location.</summary>
    public string? OutputPath { get; set; }
}
