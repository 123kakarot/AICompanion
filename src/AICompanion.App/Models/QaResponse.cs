namespace AICompanion.App.Models;

/// <summary>
/// Stores Q&A training data for rule-based AI responses.
/// </summary>
public class QaResponse : BaseEntity
{
    /// <summary>
    /// Comma-separated keywords for matching user input.
    /// Example: "hello,hi,hey,greet"
    /// </summary>
    public string Keywords { get; set; } = string.Empty;

    /// <summary>
    /// Example question text (for reference).
    /// </summary>
    public string? QuestionExample { get; set; }

    /// <summary>
    /// The response to give when keywords match.
    /// Supports placeholders: {pending}, {overdue}, {time}
    /// </summary>
    public string Response { get; set; } = string.Empty;

    /// <summary>
    /// Category for organizing responses.
    /// </summary>
    public string? Category { get; set; }

    /// <summary>
    /// Priority for matching (higher wins when multiple match).
    /// </summary>
    public int Priority { get; set; } = 0;

    /// <summary>
    /// Whether this response is active.
    /// </summary>
    public bool IsActive { get; set; } = true;
}
