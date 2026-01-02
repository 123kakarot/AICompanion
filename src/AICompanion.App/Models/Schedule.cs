using AICompanion.App.Models.Enums;

namespace AICompanion.App.Models;

/// <summary>
/// Represents a schedule for companion behavior (wake/rest/break times).
/// </summary>
public class Schedule : BaseEntity
{
    /// <summary>FK to CompanionState.</summary>
    public int CompanionId { get; set; }

    /// <summary>Type of schedule (wake, rest, break, quiet hours).</summary>
    public ScheduleType Type { get; set; }

    /// <summary>Cron expression for schedule timing (e.g., "0 8 * * 1-5" for weekdays 8am).</summary>
    public string CronExpression { get; set; } = string.Empty;

    /// <summary>Human-readable description.</summary>
    public string? Description { get; set; }

    /// <summary>Whether this schedule is currently active.</summary>
    public bool IsActive { get; set; } = true;

    // Navigation property
    public CompanionState Companion { get; set; } = null!;
}
