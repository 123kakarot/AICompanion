namespace AICompanion.App.Services.Interfaces;

/// <summary>
/// Service for Google Gemini API integration.
/// </summary>
public interface IGeminiService
{
    /// <summary>
    /// Get completion from Gemini with system prompt and conversation history.
    /// </summary>
    Task<string> GetCompletionAsync(string systemPrompt, IEnumerable<ChatMessage> messages);

    /// <summary>
    /// Get simple response from Gemini.
    /// </summary>
    Task<string> GetSimpleResponseAsync(string prompt);
}
