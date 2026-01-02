namespace AICompanion.App.Models.Enums;

/// <summary>
/// Status of a task item.
/// </summary>
public enum TaskItemStatus
{
    /// <summary>Task is pending/not started.</summary>
    Pending = 0,

    /// <summary>Task is currently in progress.</summary>
    InProgress = 1,

    /// <summary>Task is completed.</summary>
    Completed = 2,

    /// <summary>Task is cancelled.</summary>
    Cancelled = 3,

    /// <summary>Task is on hold.</summary>
    OnHold = 4
}
