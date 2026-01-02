namespace AICompanion.App.Models.Enums;

/// <summary>
/// Types of schedules for the companion.
/// </summary>
public enum ScheduleType
{
    /// <summary>Wake-up schedule (when companion becomes active).</summary>
    WakeUp = 0,

    /// <summary>Rest schedule (when companion goes to sleep).</summary>
    Rest = 1,

    /// <summary>Break schedule (lunch, etc.).</summary>
    Break = 2,

    /// <summary>Quiet hours (no notifications).</summary>
    QuietHours = 3,

    /// <summary>Custom recurring schedule.</summary>
    Custom = 4
}
