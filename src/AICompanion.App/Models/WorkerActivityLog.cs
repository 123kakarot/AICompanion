namespace AICompanion.App.Models;

/// <summary>
/// Represents a single activity log entry for an AI worker.
/// </summary>
public class WorkerActivityLog
{
    public int Id { get; set; }
    public int WorkerId { get; set; }
    public string ActivityType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string? Details { get; set; }

    /// <summary>
    /// Emoji icon representing activity type.
    /// </summary>
    public string Icon => ActivityType switch
    {
        "TaskAssigned" => "📋",
        "TaskCompleted" => "✅",
        "ConversationStarted" => "💬",
        "MessageSent" => "📤",
        "MessageReceived" => "📥",
        "StatusChanged" => "🔄",
        "EnergyLow" => "⚠️",
        "RestStarted" => "😴",
        "RestCompleted" => "✨",
        "TeamDiscussion" => "👥",
        _ => "•"
    };

    /// <summary>
    /// Color for activity type badge.
    /// </summary>
    public string BadgeColor => ActivityType switch
    {
        "TaskAssigned" => "#2196F3",
        "TaskCompleted" => "#4CAF50",
        "ConversationStarted" or "MessageSent" or "MessageReceived" => "#9C27B0",
        "StatusChanged" => "#FF9800",
        "EnergyLow" => "#F44336",
        "RestStarted" or "RestCompleted" => "#FFC107",
        "TeamDiscussion" => "#00BCD4",
        _ => "#9E9E9E"
    };

    /// <summary>
    /// Formatted timestamp for display.
    /// </summary>
    public string FormattedTime => Timestamp.ToString("HH:mm:ss");

    /// <summary>
    /// Display text combining icon and description.
    /// </summary>
    public string DisplayText => $"{Icon} {Description}";
}
