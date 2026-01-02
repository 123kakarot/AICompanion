using AICompanion.App.Models.Enums;

namespace AICompanion.App.Models;

/// <summary>
/// Represents the AI companion's current state and configuration.
/// Single instance per installation (single-user design).
/// </summary>
public class CompanionState : BaseEntity
{
    /// <summary>Name of the companion (customizable).</summary>
    public string Name { get; set; } = "AICompanion";

    /// <summary>Current operational status.</summary>
    public CompanionStatus Status { get; set; } = CompanionStatus.Resting;

    /// <summary>Last time the companion woke up.</summary>
    public DateTime? LastWakeTime { get; set; }

    /// <summary>Last time the companion went to rest.</summary>
    public DateTime? LastRestTime { get; set; }

    /// <summary>JSON metadata for extensible properties (stored as string).</summary>
    public string? Metadata { get; set; }

    // Navigation properties
    public ICollection<Schedule> Schedules { get; set; } = [];
    public ICollection<Message> Messages { get; set; } = [];
}
