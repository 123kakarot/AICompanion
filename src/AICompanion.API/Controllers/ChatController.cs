using AICompanion.Core.Interfaces;
using AICompanion.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace AICompanion.API.Controllers;

/// <summary>
/// REST API for chat interactions.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly IAIService _aiService;
    private readonly IMemoryService _memoryService;
    private readonly ILogger<ChatController> _logger;

    public ChatController(
        IAIService aiService,
        IMemoryService memoryService,
        ILogger<ChatController> logger)
    {
        _aiService = aiService;
        _memoryService = memoryService;
        _logger = logger;
    }

    /// <summary>
    /// Send a message and get AI response.
    /// </summary>
    [HttpPost("message")]
    public async Task<ActionResult<ChatResponse>> SendMessage([FromBody] ChatRequest request)
    {
        try
        {
            var messages = request.History?.Select(h => new ChatMessage(h.Role, h.Content)).ToList()
                ?? new List<ChatMessage>();

            messages.Add(ChatMessage.User(request.Message));

            // Get relevant memory context
            var relevantMemories = await _memoryService.GetRelevantContextAsync(request.Message);
            var memoryContext = relevantMemories.Any()
                ? "\n\nRelevant context:\n" + string.Join("\n", relevantMemories.Select(m => $"- {m.Title}"))
                : "";

            var systemPrompt = request.SystemPrompt ?? BuildDefaultSystemPrompt();
            systemPrompt += memoryContext;

            var response = await _aiService.GetCompletionAsync(systemPrompt, messages);

            return Ok(new ChatResponse
            {
                Message = response,
                TokensUsed = _aiService.EstimateTokenCount(response)
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing chat message");
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    /// <summary>
    /// Simple question-answer endpoint.
    /// </summary>
    [HttpPost("ask")]
    public async Task<ActionResult<ChatResponse>> Ask([FromBody] SimpleQuestion request)
    {
        try
        {
            var response = await _aiService.GetSimpleResponseAsync(request.Question);
            return Ok(new ChatResponse
            {
                Message = response,
                TokensUsed = _aiService.EstimateTokenCount(response)
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing question");
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    private static string BuildDefaultSystemPrompt()
    {
        return """
            You are an intelligent AI assistant for software development.
            Be helpful, accurate, and concise. Provide code examples when appropriate.
            """;
    }
}

public record ChatRequest
{
    public string Message { get; init; } = string.Empty;
    public string? SystemPrompt { get; init; }
    public List<MessageHistory>? History { get; init; }
}

public record MessageHistory
{
    public string Role { get; init; } = "user";
    public string Content { get; init; } = string.Empty;
}

public record ChatResponse
{
    public string Message { get; init; } = string.Empty;
    public int TokensUsed { get; init; }
}

public record SimpleQuestion
{
    public string Question { get; init; } = string.Empty;
}
