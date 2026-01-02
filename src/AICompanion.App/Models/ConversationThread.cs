namespace AICompanion.App.Models;

/// <summary>
/// Represents a conversation thread between AI workers.
/// </summary>
public class ConversationThread : BaseEntity
{
    /// <summary>
    /// Topic or purpose of the conversation.
    /// </summary>
    public string Topic { get; set; } = string.Empty;

    /// <summary>
    /// Type of conversation (OneToOne, TeamDiscussion, Broadcast).
    /// </summary>
    public string Type { get; set; } = "OneToOne";

    /// <summary>
    /// ID of the AI worker who started the conversation.
    /// </summary>
    public int InitiatorWorkerId { get; set; }

    /// <summary>
    /// Team name for team discussions (null for one-to-one).
    /// </summary>
    public string? TeamName { get; set; }

    /// <summary>
    /// Related task ID if discussing a specific task.
    /// </summary>
    public int? TaskId { get; set; }

    /// <summary>
    /// Whether the conversation is still active.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// When the conversation was closed.
    /// </summary>
    public DateTime? ClosedAt { get; set; }

    /// <summary>
    /// Navigation property to the initiating AI worker.
    /// </summary>
    public virtual AiWorker? Initiator { get; set; }

    /// <summary>
    /// Navigation property to the related task.
    /// </summary>
    public virtual TaskItem? Task { get; set; }

    /// <summary>
    /// Collection of messages in this conversation.
    /// </summary>
    public virtual ICollection<ConversationMessage> Messages { get; set; } = new List<ConversationMessage>();
}
