using System.Linq;
using AICompanion.App.Services.Interfaces;
using Anthropic;
using Anthropic.Models.Messages;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Services;

/// <summary>
/// Claude AI service implementation using official Anthropic SDK.
/// </summary>
public class ClaudeService : IClaudeService
{
    private readonly AnthropicClient _client;
    private readonly ILogger<ClaudeService> _logger;
    private readonly string _model;
    private readonly int _maxTokens;

    public ClaudeService(IConfiguration config, ILogger<ClaudeService> logger)
    {
        _logger = logger;

        var apiKey = config["Claude:ApiKey"]
            ?? Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")
            ?? throw new InvalidOperationException("Claude API key not configured");

        _model = config["Claude:Model"] ?? "claude-sonnet-4-20250514";
        _maxTokens = config.GetValue("Claude:MaxTokens", 1024);

        _client = new AnthropicClient { APIKey = apiKey };
    }

    public async Task<string> GetCompletionAsync(string systemPrompt, IEnumerable<ChatMessage> messages)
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
                Model = _model,
                MaxTokens = _maxTokens,
                System = systemPrompt,
                Messages = messageList
            };

            var response = await _client.Messages.Create(parameters);

            // Extract text content from response
            // ContentBlock.Value contains the text content
            var responseText = string.Empty;
            if (response.Content != null && response.Content.Count > 0)
            {
                var contentBlock = response.Content[0];
                responseText = contentBlock.Value?.ToString() ?? string.Empty;
            }

            _logger.LogDebug("Claude response received: {Length} chars", responseText.Length);
            return responseText;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling Claude API");
            throw;
        }
    }

    public async Task<string> GetSimpleResponseAsync(string prompt)
    {
        var messages = new List<ChatMessage>
        {
            new(ChatMessage.UserRole, prompt)
        };

        return await GetCompletionAsync("You are a helpful assistant.", messages);
    }

    public int EstimateTokenCount(string text)
    {
        // Approximate: ~4 chars per token for English text
        // This is a rough estimate; actual tokenization varies
        if (string.IsNullOrEmpty(text)) return 0;
        return (int)Math.Ceiling(text.Length / 4.0);
    }
}
