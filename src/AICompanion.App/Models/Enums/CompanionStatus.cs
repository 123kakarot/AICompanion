namespace AICompanion.App.Models.Enums;

/// <summary>
/// Represents the current operational status of the AI companion.
/// </summary>
public enum CompanionStatus
{
    /// <summary>Companion is in rest mode (quiet hours).</summary>
    Resting = 0,

    /// <summary>Companion is awake and actively monitoring.</summary>
    Awake = 1,

    /// <summary>Companion is busy processing a task.</summary>
    Busy = 2,

    /// <summary>Companion is paused by user.</summary>
    Paused = 3
}
