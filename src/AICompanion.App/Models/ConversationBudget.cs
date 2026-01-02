namespace AICompanion.App.Models;

/// <summary>
/// Tracks token budget and usage for a conversation to prevent quota exhaustion.
/// </summary>
public class ConversationBudget
{
    /// <summary>
    /// ID of the conversation thread this budget applies to.
    /// </summary>
    public int ConversationThreadId { get; set; }

    /// <summary>
    /// Maximum tokens allowed for this conversation (default: 5000).
    /// </summary>
    public int MaxTokens { get; set; } = 5000;

    /// <summary>
    /// Tokens consumed so far in this conversation.
    /// </summary>
    public int TokensUsed { get; set; }

    /// <summary>
    /// Maximum number of messages allowed (prevents runaway conversations).
    /// Default: 20 messages.
    /// </summary>
    public int MaxMessages { get; set; } = 20;

    /// <summary>
    /// Number of messages sent so far.
    /// </summary>
    public int MessageCount { get; set; }

    /// <summary>
    /// Maximum responses per minute (rate limiting).
    /// Default: 3 responses per minute.
    /// </summary>
    public int MaxResponsesPerMinute { get; set; } = 3;

    /// <summary>
    /// Timestamp of last response for rate limiting.
    /// </summary>
    public DateTime LastResponseTime { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Count of responses in the current minute.
    /// </summary>
    public int ResponsesThisMinute { get; set; }

    /// <summary>
    /// Check if budget allows another response.
    /// </summary>
    public bool CanRespond()
    {
        // Check token budget
        if (TokensUsed >= MaxTokens)
            return false;

        // Check message limit
        if (MessageCount >= MaxMessages)
            return false;

        // Check rate limit
        var minuteAgo = DateTime.UtcNow.AddMinutes(-1);
        if (LastResponseTime > minuteAgo && ResponsesThisMinute >= MaxResponsesPerMinute)
            return false;

        return true;
    }

    /// <summary>
    /// Record a response and update budget.
    /// </summary>
    public void RecordResponse(int tokensUsed)
    {
        TokensUsed += tokensUsed;
        MessageCount++;

        // Reset rate limit counter if a minute has passed
        var minuteAgo = DateTime.UtcNow.AddMinutes(-1);
        if (LastResponseTime <= minuteAgo)
        {
            ResponsesThisMinute = 0;
        }

        ResponsesThisMinute++;
        LastResponseTime = DateTime.UtcNow;
    }

    /// <summary>
    /// Get remaining token budget.
    /// </summary>
    public int RemainingTokens => Math.Max(0, MaxTokens - TokensUsed);

    /// <summary>
    /// Get remaining message budget.
    /// </summary>
    public int RemainingMessages => Math.Max(0, MaxMessages - MessageCount);

    /// <summary>
    /// Get percentage of budget used.
    /// </summary>
    public double BudgetUsedPercentage => (double)TokensUsed / MaxTokens * 100.0;

    /// <summary>
    /// Check if budget is running low (>80% used).
    /// </summary>
    public bool IsLowBudget => BudgetUsedPercentage > 80.0;

    /// <summary>
    /// Check if budget is exhausted.
    /// </summary>
    public bool IsBudgetExhausted => TokensUsed >= MaxTokens || MessageCount >= MaxMessages;
}
