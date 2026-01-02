namespace AICompanion.App.Models.Enums;

/// <summary>
/// Status of a project in the system.
/// </summary>
public enum ProjectStatus
{
    /// <summary>Project is actively being worked on.</summary>
    Active = 0,

    /// <summary>Project is temporarily paused.</summary>
    OnHold = 1,

    /// <summary>Project has been completed.</summary>
    Completed = 2,

    /// <summary>Project is archived (historical).</summary>
    Archived = 3
}
