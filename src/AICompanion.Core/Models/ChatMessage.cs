namespace AICompanion.Core.Models;

/// <summary>
/// Represents a chat message for AI conversation.
/// </summary>
public record ChatMessage(string Role, string Content)
{
    public const string UserRole = "user";
    public const string AssistantRole = "assistant";
    public const string SystemRole = "system";

    public bool IsUser => Role == UserRole;
    public bool IsAssistant => Role == AssistantRole;
    public bool IsSystem => Role == SystemRole;

    public static ChatMessage User(string content) => new(UserRole, content);
    public static ChatMessage Assistant(string content) => new(AssistantRole, content);
    public static ChatMessage System(string content) => new(SystemRole, content);
}

/// <summary>
/// Represents a conversation thread with history.
/// </summary>
public class ConversationThread
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? Title { get; set; }
    public string? ProjectContext { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime LastMessageAt { get; set; } = DateTime.UtcNow;
    public int MessageCount { get; set; }
    public string Status { get; set; } = "active";
    public List<ConversationMessage> Messages { get; set; } = [];
}

/// <summary>
/// Represents a single message in a conversation.
/// </summary>
public class ConversationMessage
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ThreadId { get; set; }
    public string Role { get; set; } = ChatMessage.UserRole;
    public string Content { get; set; } = string.Empty;
    public int? TokensUsed { get; set; }
    public List<ToolCall>? ToolCalls { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Represents a tool/function call in a message.
/// </summary>
public class ToolCall
{
    public string Name { get; set; } = string.Empty;
    public Dictionary<string, object>? Arguments { get; set; }
    public string? Result { get; set; }
}
