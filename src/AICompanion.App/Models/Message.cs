using AICompanion.App.Models.Enums;

namespace AICompanion.App.Models;

/// <summary>
/// Represents a message exchanged via Zalo OA.
/// </summary>
public class Message : BaseEntity
{
    /// <summary>FK to CompanionState.</summary>
    public int CompanionId { get; set; }

    /// <summary>Zalo user ID who sent/received the message.</summary>
    public string ZaloUserId { get; set; } = string.Empty;

    /// <summary>Direction: inbound (from user) or outbound (to user).</summary>
    public MessageDirection Direction { get; set; }

    /// <summary>Message content (text).</summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>When the message was sent/received.</summary>
    public DateTime SentAt { get; set; } = DateTime.UtcNow;

    /// <summary>Whether the message has been read/processed.</summary>
    public bool IsRead { get; set; }

    /// <summary>JSON metadata (attachments, Zalo message ID, etc.) stored as string.</summary>
    public string? Metadata { get; set; }

    // Navigation property
    public CompanionState Companion { get; set; } = null!;
}
