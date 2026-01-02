using AICompanion.Core.Models;

namespace AICompanion.Core.Interfaces;

/// <summary>
/// Service for managing AI conversations with context and history.
/// </summary>
public interface IConversationService
{
    /// <summary>
    /// Send a message and get AI response with full context.
    /// </summary>
    Task<ConversationMessage> SendMessageAsync(
        Guid threadId,
        string message,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Send a message with streaming response.
    /// </summary>
    IAsyncEnumerable<string> StreamMessageAsync(
        Guid threadId,
        string message,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get or create a conversation thread.
    /// </summary>
    Task<ConversationThread> GetOrCreateThreadAsync(
        string? projectContext = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get conversation history for a thread.
    /// </summary>
    Task<IEnumerable<ConversationMessage>> GetHistoryAsync(
        Guid threadId,
        int limit = 50,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Clear conversation history for a thread.
    /// </summary>
    Task ClearHistoryAsync(Guid threadId, CancellationToken cancellationToken = default);

    /// <summary>
    /// List all conversation threads.
    /// </summary>
    Task<IEnumerable<ConversationThread>> ListThreadsAsync(
        int limit = 20,
        CancellationToken cancellationToken = default);
}
