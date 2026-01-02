using AICompanion.Core.Interfaces;
using AICompanion.Core.Models;
using Microsoft.AspNetCore.SignalR;

namespace AICompanion.API.Hubs;

/// <summary>
/// SignalR hub for real-time chat with AI assistant.
/// </summary>
public class ChatHub : Hub
{
    private readonly IAIService _aiService;
    private readonly IMemoryService _memoryService;
    private readonly ILogger<ChatHub> _logger;

    // Store conversation history per connection
    private static readonly Dictionary<string, List<ChatMessage>> _conversations = new();

    public ChatHub(IAIService aiService, IMemoryService memoryService, ILogger<ChatHub> logger)
    {
        _aiService = aiService;
        _memoryService = memoryService;
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        _conversations[Context.ConnectionId] = new List<ChatMessage>();
        await Clients.Caller.SendAsync("Connected", new { ConnectionId = Context.ConnectionId });
        _logger.LogInformation("Client connected: {ConnectionId}", Context.ConnectionId);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _conversations.Remove(Context.ConnectionId);
        _logger.LogInformation("Client disconnected: {ConnectionId}", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }

    /// <summary>
    /// Send a message and receive AI response.
    /// </summary>
    public async Task SendMessage(string message)
    {
        try
        {
            var connectionId = Context.ConnectionId;

            // Get or create conversation history
            if (!_conversations.TryGetValue(connectionId, out var history))
            {
                history = new List<ChatMessage>();
                _conversations[connectionId] = history;
            }

            // Add user message to history
            history.Add(ChatMessage.User(message));

            // Get relevant memory context
            var relevantMemories = await _memoryService.GetRelevantContextAsync(message);
            var memoryContext = relevantMemories.Any()
                ? "\n\nRelevant context from memory:\n" + string.Join("\n", relevantMemories.Select(m => $"- {m.Title}: {m.Content}"))
                : "";

            var systemPrompt = BuildSystemPrompt() + memoryContext;

            // Stream the response
            await Clients.Caller.SendAsync("ResponseStarted");

            var fullResponse = new System.Text.StringBuilder();
            await foreach (var chunk in _aiService.StreamCompletionAsync(systemPrompt, history))
            {
                fullResponse.Append(chunk);
                await Clients.Caller.SendAsync("ResponseChunk", chunk);
            }

            // Add assistant response to history
            var responseText = fullResponse.ToString();
            history.Add(ChatMessage.Assistant(responseText));

            // Keep history manageable
            if (history.Count > 20)
            {
                history.RemoveRange(0, history.Count - 20);
            }

            await Clients.Caller.SendAsync("ResponseComplete", responseText);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing message");
            await Clients.Caller.SendAsync("Error", ex.Message);
        }
    }

    /// <summary>
    /// Clear conversation history.
    /// </summary>
    public async Task ClearHistory()
    {
        _conversations[Context.ConnectionId] = new List<ChatMessage>();
        await Clients.Caller.SendAsync("HistoryCleared");
    }

    /// <summary>
    /// Get current conversation history.
    /// </summary>
    public async Task GetHistory()
    {
        if (_conversations.TryGetValue(Context.ConnectionId, out var history))
        {
            await Clients.Caller.SendAsync("History", history);
        }
        else
        {
            await Clients.Caller.SendAsync("History", new List<ChatMessage>());
        }
    }

    private static string BuildSystemPrompt()
    {
        return """
            You are an intelligent AI assistant designed to help with software development tasks.

            Your capabilities include:
            - Answering programming questions with accurate, well-explained code
            - Providing critical analysis and debugging assistance
            - Explaining complex technical concepts clearly
            - Suggesting best practices and design patterns
            - Helping with code review and refactoring

            Guidelines:
            - Be concise but thorough
            - Provide code examples when helpful
            - Explain your reasoning
            - Ask clarifying questions when needed
            - Admit when you're uncertain

            You have access to the user's conversation history and relevant memories from past interactions.
            """;
    }
}
