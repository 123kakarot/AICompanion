namespace AICompanion.App.Models.Enums;

/// <summary>
/// View modes for project display.
/// </summary>
public enum ViewMode
{
    /// <summary>Grid view with detailed columns.</summary>
    Grid = 0,

    /// <summary>Compact list view.</summary>
    List = 1,

    /// <summary>Kanban board with drag-and-drop.</summary>
    Kanban = 2,

    /// <summary>Timeline/Gantt view.</summary>
    Timeline = 3
}
