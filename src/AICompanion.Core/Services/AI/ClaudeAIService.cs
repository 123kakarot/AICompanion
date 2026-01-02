using AICompanion.Core.Interfaces;
using AICompanion.Core.Models;
using Anthropic;
using Anthropic.Models.Messages;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Runtime.CompilerServices;

namespace AICompanion.Core.Services.AI;

/// <summary>
/// Claude AI service implementation using official Anthropic SDK.
/// </summary>
public class ClaudeAIService : IAIService
{
    private readonly AnthropicClient _client;
    private readonly ILogger<ClaudeAIService> _logger;
    private readonly AIServiceOptions _options;

    public ClaudeAIService(IOptions<AIServiceOptions> options, ILogger<ClaudeAIService> logger)
    {
        _logger = logger;
        _options = options.Value;

        if (string.IsNullOrEmpty(_options.ApiKey))
        {
            _options.ApiKey = Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")
                ?? throw new InvalidOperationException("Claude API key not configured");
        }

        _client = new AnthropicClient { APIKey = _options.ApiKey };
    }

    public async Task<string> GetCompletionAsync(
        string systemPrompt,
        IEnumerable<ChatMessage> messages,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var messageList = messages.Select(m => new MessageParam
            {
                Role = m.IsUser ? Role.User : Role.Assistant,
                Content = m.Content
            }).ToList();

            var parameters = new MessageCreateParams
            {
                Model = _options.Model,
                MaxTokens = _options.MaxTokens,
                System = systemPrompt,
                Messages = messageList
            };

            var response = await _client.Messages.Create(parameters);
            var responseText = response.ToString() ?? string.Empty;

            _logger.LogDebug("Claude response: {Length} chars", responseText.Length);
            return responseText;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling Claude API");
            throw;
        }
    }

    public async IAsyncEnumerable<string> StreamCompletionAsync(
        string systemPrompt,
        IEnumerable<ChatMessage> messages,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        // For now, fall back to non-streaming and yield the result
        // TODO: Implement true streaming when SDK supports it
        var result = await GetCompletionAsync(systemPrompt, messages, cancellationToken);

        // Yield in chunks to simulate streaming
        const int chunkSize = 50;
        for (int i = 0; i < result.Length; i += chunkSize)
        {
            if (cancellationToken.IsCancellationRequested)
                yield break;

            yield return result.Substring(i, Math.Min(chunkSize, result.Length - i));
            await Task.Delay(10, cancellationToken);
        }
    }

    public async Task<string> GetSimpleResponseAsync(
        string prompt,
        CancellationToken cancellationToken = default)
    {
        var messages = new List<ChatMessage> { ChatMessage.User(prompt) };
        return await GetCompletionAsync("You are a helpful assistant.", messages, cancellationToken);
    }

    public Task<float[]> GenerateEmbeddingAsync(
        string text,
        CancellationToken cancellationToken = default)
    {
        // Claude doesn't have native embeddings API
        // For now, return a simple hash-based pseudo-embedding
        // TODO: Integrate with a proper embedding service (OpenAI, Cohere, etc.)
        var hash = text.GetHashCode();
        var embedding = new float[1536];
        var random = new Random(hash);
        for (int i = 0; i < embedding.Length; i++)
        {
            embedding[i] = (float)(random.NextDouble() * 2 - 1);
        }
        return Task.FromResult(embedding);
    }

    public int EstimateTokenCount(string text)
    {
        if (string.IsNullOrEmpty(text)) return 0;
        // Approximate: ~4 chars per token for English
        return (int)Math.Ceiling(text.Length / 4.0);
    }
}
