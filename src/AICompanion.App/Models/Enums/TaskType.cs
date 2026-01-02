namespace AICompanion.App.Models.Enums;

/// <summary>
/// Enum for task classification types determined by TaskInterpreter.
/// </summary>
public enum TaskType
{
    /// <summary>
    /// Excel/spreadsheet generation (multiplication tables, reports, data exports)
    /// </summary>
    Excel = 0,

    /// <summary>
    /// Text file creation/editing (JSON, config files, README, etc.)
    /// </summary>
    File = 1,

    /// <summary>
    /// Code generation using CodeExecutionCoordinator pipeline
    /// </summary>
    Code = 2,

    /// <summary>
    /// Shell command execution (whitelisted commands only)
    /// </summary>
    Shell = 3,

    /// <summary>
    /// Research tasks (web search, summarization, information gathering)
    /// </summary>
    Research = 4,

    /// <summary>
    /// Code/project analysis tasks
    /// </summary>
    Analysis = 5,

    /// <summary>
    /// Unknown/unclassifiable - AI response only, no file generation
    /// </summary>
    Unknown = 99
}
