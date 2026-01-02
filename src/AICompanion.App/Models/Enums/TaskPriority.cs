namespace AICompanion.App.Models.Enums;

/// <summary>
/// Priority levels for tasks.
/// </summary>
public enum TaskPriority
{
    /// <summary>Low priority - can be deferred.</summary>
    Low = 0,

    /// <summary>Normal priority - standard handling.</summary>
    Normal = 1,

    /// <summary>High priority - needs attention soon.</summary>
    High = 2,

    /// <summary>Critical priority - immediate attention required.</summary>
    Critical = 3
}
