using AICompanion.App.Models.Enums;

namespace AICompanion.App.Models;

/// <summary>
/// Represents a notification in the system.
/// </summary>
public class Notification : BaseEntity
{
    /// <summary>
    /// Title of the notification.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Detailed message content.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Type of notification (Info, Success, Warning, Error).
    /// </summary>
    public NotificationType Type { get; set; } = NotificationType.Info;

    /// <summary>
    /// Category for grouping notifications.
    /// </summary>
    public string Category { get; set; } = "General";

    /// <summary>
    /// Icon to display (emoji or icon name).
    /// </summary>
    public string Icon { get; set; } = "🔔";

    /// <summary>
    /// Whether the notification has been read.
    /// </summary>
    public bool IsRead { get; set; } = false;

    /// <summary>
    /// Whether to show as toast popup.
    /// </summary>
    public bool ShowToast { get; set; } = true;

    /// <summary>
    /// Related entity ID (project, worker, task, etc.).
    /// </summary>
    public int? RelatedEntityId { get; set; }

    /// <summary>
    /// Type of related entity.
    /// </summary>
    public string? RelatedEntityType { get; set; }

    /// <summary>
    /// Action URL or navigation target.
    /// </summary>
    public string? ActionUrl { get; set; }

    /// <summary>
    /// Priority level (0 = Low, 1 = Normal, 2 = High, 3 = Critical).
    /// </summary>
    public int Priority { get; set; } = 1;

    /// <summary>
    /// When the notification was read.
    /// </summary>
    public DateTime? ReadAt { get; set; }

    /// <summary>
    /// When the notification expires (auto-archive).
    /// </summary>
    public DateTime? ExpiresAt { get; set; }
}
