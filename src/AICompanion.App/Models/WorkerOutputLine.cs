namespace AICompanion.App.Models;

/// <summary>
/// Represents a single line of output from an AI worker's detailed monitor.
/// </summary>
public class WorkerOutputLine
{
    public string Timestamp { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Icon representing the output type.
    /// </summary>
    public string TypeIcon => Type switch
    {
        "Info" => "ℹ️",
        "Success" => "✅",
        "Error" => "❌",
        "Warning" => "⚠️",
        "Code" => "📝",
        "Thinking" => "🤔",
        "API" => "🌐",
        "Database" => "🗄️",
        "Task" => "📋",
        "Message" => "💬",
        "System" => "⚙️",
        _ => "•"
    };

    /// <summary>
    /// Color for the content based on type.
    /// </summary>
    public string ContentColor => Type switch
    {
        "Info" => "#CCCCCC",
        "Success" => "#4EC9B0",
        "Error" => "#F48771",
        "Warning" => "#DCDCAA",
        "Code" => "#9CDCFE",
        "Thinking" => "#C586C0",
        "API" => "#4FC1FF",
        "Database" => "#CE9178",
        "Task" => "#569CD6",
        "Message" => "#D7BA7D",
        "System" => "#808080",
        _ => "#CCCCCC"
    };
}
