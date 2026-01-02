using AICompanion.App.Models;

namespace AICompanion.App.Services.Interfaces;

/// <summary>
/// Service for managing AI-to-AI conversations with intelligent responses.
/// </summary>
public interface IAiConversationEngine
{
    /// <summary>
    /// Start a one-to-one conversation between two AI workers.
    /// </summary>
    Task<ConversationThread> StartConversationAsync(
        int initiatorWorkerId,
        int recipientWorkerId,
        string topic,
        string initialMessage,
        int? taskId = null,
        int maxTurns = 6);

    /// <summary>
    /// Continue conversation automatically for a specified number of turns.
    /// </summary>
    Task AutoContinueConversationAsync(
        int conversationThreadId,
        int remainingTurns,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Start a team discussion with multiple AI workers.
    /// </summary>
    Task<ConversationThread> StartTeamDiscussionAsync(
        int initiatorWorkerId,
        string teamName,
        string topic,
        string initialMessage,
        int? taskId = null);

    /// <summary>
    /// AI worker responds to the latest message in a conversation.
    /// Generates intelligent response using Claude API.
    /// </summary>
    Task<ConversationMessage> RespondToConversationAsync(
        int conversationThreadId,
        int respondingWorkerId);

    /// <summary>
    /// Get all active conversations for a worker.
    /// </summary>
    Task<IEnumerable<ConversationThread>> GetActiveConversationsAsync(int workerId);

    /// <summary>
    /// Get all conversations (active and inactive).
    /// </summary>
    Task<IEnumerable<ConversationThread>> GetAllConversationsAsync(bool includeInactive = true);

    /// <summary>
    /// Get conversation with all messages.
    /// </summary>
    Task<ConversationThread?> GetConversationAsync(int conversationThreadId);

    /// <summary>
    /// Close a conversation.
    /// </summary>
    Task<bool> CloseConversationAsync(int conversationThreadId);
}
