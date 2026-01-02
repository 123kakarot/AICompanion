namespace AICompanion.Core.Models;

/// <summary>
/// Types of memory entries stored by the AI.
/// </summary>
public enum MemoryType
{
    Problem,
    Solution,
    Insight,
    Preference,
    CodePattern,
    Conversation
}

/// <summary>
/// A memory entry representing learned information.
/// </summary>
public class MemoryEntry : BaseEntity
{
    public MemoryType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public Dictionary<string, object>? Context { get; set; }
    public float[]? Embedding { get; set; }
    public decimal ImportanceScore { get; set; } = 0.5m;
    public DateTime? LastAccessedAt { get; set; }
    public List<string> Tags { get; set; } = [];
}

/// <summary>
/// Daily summary of AI activities and learnings.
/// </summary>
public class DailySummary : BaseEntity
{
    public DateOnly Date { get; set; }
    public int ProblemsSolved { get; set; }
    public int ConversationsCount { get; set; }
    public List<string> KeyLearnings { get; set; } = [];
    public string Summary { get; set; } = string.Empty;
}
