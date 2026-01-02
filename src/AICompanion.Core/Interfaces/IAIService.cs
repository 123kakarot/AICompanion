using AICompanion.Core.Models;

namespace AICompanion.Core.Interfaces;

/// <summary>
/// Low-level AI service for Claude API interactions.
/// </summary>
public interface IAIService
{
    /// <summary>
    /// Get AI completion with conversation history.
    /// </summary>
    Task<string> GetCompletionAsync(
        string systemPrompt,
        IEnumerable<ChatMessage> messages,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get AI completion with streaming response.
    /// </summary>
    IAsyncEnumerable<string> StreamCompletionAsync(
        string systemPrompt,
        IEnumerable<ChatMessage> messages,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get simple AI response without history.
    /// </summary>
    Task<string> GetSimpleResponseAsync(
        string prompt,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Generate embedding vector for text.
    /// </summary>
    Task<float[]> GenerateEmbeddingAsync(
        string text,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Estimate token count for text.
    /// </summary>
    int EstimateTokenCount(string text);
}

/// <summary>
/// Configuration for AI service.
/// </summary>
public class AIServiceOptions
{
    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "claude-sonnet-4-20250514";
    public int MaxTokens { get; set; } = 4096;
    public double Temperature { get; set; } = 0.7;
}
