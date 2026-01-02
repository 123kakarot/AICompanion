namespace AICompanion.App.Models;

/// <summary>
/// Represents a message exchanged between AI workers for task coordination and collaboration.
/// </summary>
public class AiCommunication : BaseEntity
{
    /// <summary>
    /// ID of the AI worker sending the message.
    /// </summary>
    public int FromWorkerId { get; set; }

    /// <summary>
    /// ID of the AI worker receiving the message. NULL for broadcast messages to all team members.
    /// </summary>
    public int? ToWorkerId { get; set; }

    /// <summary>
    /// Type of message (TaskOffer, Response, Update, Complete, Query).
    /// </summary>
    public string MessageType { get; set; } = string.Empty;

    /// <summary>
    /// Message content or communication details.
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Related task ID if this communication is about a specific task.
    /// </summary>
    public int? TaskId { get; set; }

    /// <summary>
    /// Capability score (0-100) for Response messages indicating worker's ability to handle the task.
    /// </summary>
    public int? CapabilityScore { get; set; }

    /// <summary>
    /// Whether the message has been read by the recipient.
    /// </summary>
    public bool IsRead { get; set; }

    /// <summary>
    /// Navigation property to the sender AI worker.
    /// </summary>
    public virtual AiWorker? FromWorker { get; set; }

    /// <summary>
    /// Navigation property to the recipient AI worker.
    /// </summary>
    public virtual AiWorker? ToWorker { get; set; }

    /// <summary>
    /// Navigation property to the related task.
    /// </summary>
    public virtual TaskItem? Task { get; set; }
}
