namespace AICompanion.App.Services.Interfaces;

/// <summary>
/// Service interface for Claude AI interactions.
/// </summary>
public interface IClaudeService
{
    /// <summary>
    /// Get AI completion with conversation history.
    /// </summary>
    /// <param name="systemPrompt">System prompt defining AI behavior.</param>
    /// <param name="messages">Conversation history with role and content.</param>
    /// <returns>AI response text.</returns>
    Task<string> GetCompletionAsync(string systemPrompt, IEnumerable<ChatMessage> messages);

    /// <summary>
    /// Get simple AI response without history.
    /// </summary>
    /// <param name="prompt">User prompt.</param>
    /// <returns>AI response text.</returns>
    Task<string> GetSimpleResponseAsync(string prompt);

    /// <summary>
    /// Estimate token count for text (approximate).
    /// </summary>
    int EstimateTokenCount(string text);
}

/// <summary>
/// Represents a chat message for AI conversation.
/// </summary>
public record ChatMessage(string Role, string Content)
{
    public const string UserRole = "user";
    public const string AssistantRole = "assistant";

    public bool IsUser => Role == UserRole;
    public bool IsAssistant => Role == AssistantRole;
}
