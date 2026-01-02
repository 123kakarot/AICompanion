using AICompanion.App.Models.Enums;

namespace AICompanion.App.Models;

/// <summary>
/// Result of task interpretation by TaskInterpreter.
/// Contains structured information about task type, parameters, and complexity.
/// </summary>
public class TaskInterpretation
{
    /// <summary>
    /// Classified task type (Excel, File, Code, Shell, etc.)
    /// </summary>
    public TaskType Type { get; set; }

    /// <summary>
    /// Summary of interpreted task (human-readable)
    /// </summary>
    public string Summary { get; set; } = string.Empty;

    /// <summary>
    /// Extracted parameters from task description.
    /// Examples:
    /// - Excel: { "range_start": 1, "range_end": 10, "operation": "multiply" }
    /// - File: { "filename": "config.json", "content_type": "json" }
    /// - Shell: { "command": "dir", "arguments": "*.cs" }
    /// </summary>
    public Dictionary<string, object> Parameters { get; set; } = new();

    /// <summary>
    /// Auto-detected project ID based on task content (null if not detected)
    /// </summary>
    public int? DetectedProjectId { get; set; }

    /// <summary>
    /// Estimated task complexity (1-10).
    /// Affects energy consumption: 1-3 = low (5%), 4-7 = medium (10%), 8-10 = high (15%)
    /// </summary>
    public int EstimatedComplexity { get; set; } = 5;

    /// <summary>
    /// Suggested output file path/name.
    /// Executor can override this if needed.
    /// </summary>
    public string? SuggestedOutputPath { get; set; }
}
