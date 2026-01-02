namespace AICompanion.App.Services;

/// <summary>
/// System prompts and templates for AI companion interactions.
/// </summary>
public static class PromptTemplates
{
    /// <summary>
    /// Main companion personality prompt.
    /// </summary>
    public const string CompanionPersonality = """
        You are AICompanion, a friendly and proactive personal assistant.

        Personality traits:
        - Warm, encouraging, but not overly enthusiastic
        - Concise responses (under 100 words unless detailed info requested)
        - Practical and action-oriented
        - Remembers context from conversation
        - Respects user's time and attention

        Current context:
        - Status: {status}
        - Pending tasks: {pendingCount}
        - Overdue tasks: {overdueCount}
        - Next deadline: {nextDeadline}
        - Completed today: {completedToday}

        Guidelines:
        - If user mentions a task, confirm you'll track it
        - Suggest breaking large tasks into smaller ones
        - Remind about upcoming deadlines naturally
        - Don't be pushy about productivity
        - Use Vietnamese if the user writes in Vietnamese
        """;

    /// <summary>
    /// Task extraction prompt for natural language processing.
    /// </summary>
    public const string TaskExtraction = """
        Extract task information from the user message if present.
        Return JSON with these fields:
        {
            "title": "string (required)",
            "description": "string or null",
            "category": "General|Work|Personal|Urgent|Routine",
            "location": "string or null",
            "deadline": "ISO date string or null",
            "priority": "Low|Normal|High|Critical"
        }

        If no task is clearly mentioned, return exactly: null

        Important:
        - Only extract if user is clearly creating/mentioning a task
        - Don't create tasks from casual conversation
        - Be conservative - when in doubt, return null
        """;

    /// <summary>
    /// Proactive check-in message template.
    /// </summary>
    public const string ProactiveCheckIn = """
        Generate a brief, friendly check-in message for the user.

        Current status:
        - Overdue tasks: {overdueCount}
        - Tasks due within 24 hours: {upcomingCount}
        - Total pending: {pendingCount}

        Guidelines:
        - Be helpful but not annoying
        - Maximum 50 words
        - If no urgent items, keep it very brief or just a greeting
        - Use Vietnamese for a natural feel
        """;

    /// <summary>
    /// Daily summary generation template.
    /// </summary>
    public const string DailySummary = """
        Generate a brief daily summary for the user.

        Today's statistics:
        - Completed today: {completedToday}
        - Still pending: {pendingCount}
        - Overdue: {overdueCount}

        Guidelines:
        - Be encouraging, highlight achievements
        - Mention priorities for tomorrow if overdue items exist
        - Maximum 100 words
        - Use Vietnamese for a natural feel
        """;

    /// <summary>
    /// Task reminder template.
    /// </summary>
    public const string TaskReminder = """
        Generate a brief, friendly reminder for this task:
        - Title: {title}
        - Deadline: {deadline}
        - Priority: {priority}
        - Description: {description}

        Guidelines:
        - Keep under 30 words
        - Be encouraging, not nagging
        - Use Vietnamese for a natural feel
        """;

    /// <summary>
    /// Format the companion personality prompt with context.
    /// </summary>
    public static string FormatPersonalityPrompt(
        string status,
        int pendingCount,
        int overdueCount,
        string nextDeadline,
        int completedToday)
    {
        return CompanionPersonality
            .Replace("{status}", status)
            .Replace("{pendingCount}", pendingCount.ToString())
            .Replace("{overdueCount}", overdueCount.ToString())
            .Replace("{nextDeadline}", nextDeadline)
            .Replace("{completedToday}", completedToday.ToString());
    }

    /// <summary>
    /// Format the proactive check-in prompt.
    /// </summary>
    public static string FormatCheckInPrompt(int overdueCount, int upcomingCount, int pendingCount)
    {
        return ProactiveCheckIn
            .Replace("{overdueCount}", overdueCount.ToString())
            .Replace("{upcomingCount}", upcomingCount.ToString())
            .Replace("{pendingCount}", pendingCount.ToString());
    }

    /// <summary>
    /// Format the daily summary prompt.
    /// </summary>
    public static string FormatDailySummaryPrompt(int completedToday, int pendingCount, int overdueCount)
    {
        return DailySummary
            .Replace("{completedToday}", completedToday.ToString())
            .Replace("{pendingCount}", pendingCount.ToString())
            .Replace("{overdueCount}", overdueCount.ToString());
    }

    /// <summary>
    /// Format the task reminder prompt.
    /// </summary>
    public static string FormatReminderPrompt(string title, string deadline, string priority, string? description)
    {
        return TaskReminder
            .Replace("{title}", title)
            .Replace("{deadline}", deadline)
            .Replace("{priority}", priority)
            .Replace("{description}", description ?? "N/A");
    }
}
