using System.Collections.Generic;

namespace AICompanion.App.Helpers;

/// <summary>
/// Helper class for generating unique avatars for AI workers.
/// Provides color schemes, emojis, and initials based on worker properties.
/// </summary>
public static class AvatarHelper
{
    /// <summary>
    /// Color palette for AI worker avatars (Material Design inspired).
    /// Each worker gets a unique color based on their ID.
    /// </summary>
    private static readonly List<string> AvatarColors = new()
    {
        "#FF6B6B", // Red
        "#4ECDC4", // Teal
        "#45B7D1", // Blue
        "#FFA07A", // Light Salmon
        "#98D8C8", // Mint
        "#F7DC6F", // Yellow
        "#BB8FCE", // Purple
        "#85C1E2", // Sky Blue
        "#F8B195", // Peach
        "#C06C84", // Mauve
        "#6C5B7B", // Deep Purple
        "#355C7D"  // Navy
    };

    /// <summary>
    /// Team-based emoji mappings.
    /// </summary>
    private static readonly Dictionary<string, string> TeamEmojis = new()
    {
        { "Backend Development", "💻" },
        { "Frontend Team", "🎨" },
        { "Fast Tasks & Support", "⚡" },
        { "Full-Stack Development", "🌐" },
        { "Development", "💻" },
        { "DevOps", "🚀" },
        { "QA", "🔍" },
        { "Design", "🎨" }
    };

    /// <summary>
    /// Status-based expression emojis.
    /// </summary>
    private static readonly Dictionary<string, string> StatusExpressions = new()
    {
        { "Available", "😊" },
        { "Working", "🤔" },
        { "Resting", "😴" },
        { "Idle", "🙂" },
        { "Busy", "💪" },
        { "Error", "😰" }
    };

    /// <summary>
    /// Gets the avatar color for a worker based on their ID.
    /// </summary>
    public static string GetAvatarColor(string workerId)
    {
        if (string.IsNullOrEmpty(workerId))
            return AvatarColors[0];

        // Extract number from worker ID (e.g., "AI_001" -> 1)
        var numberPart = workerId.Replace("AI_", "").Replace("_", "");
        if (int.TryParse(numberPart, out int workerNum))
        {
            var index = (workerNum - 1) % AvatarColors.Count;
            return AvatarColors[index];
        }

        // Fallback: hash the worker ID
        var hash = workerId.GetHashCode();
        return AvatarColors[Math.Abs(hash) % AvatarColors.Count];
    }

    /// <summary>
    /// Gets the initials from worker ID for display.
    /// Example: "AI_001" -> "A1", "AI_012" -> "A12"
    /// </summary>
    public static string GetInitials(string workerId)
    {
        if (string.IsNullOrEmpty(workerId))
            return "??";

        // Extract number from worker ID
        var numberPart = workerId.Replace("AI_", "").Replace("_", "");
        return $"A{numberPart}";
    }

    /// <summary>
    /// Gets the team emoji based on team name.
    /// </summary>
    public static string GetTeamEmoji(string? teamName)
    {
        if (string.IsNullOrEmpty(teamName))
            return "🤖";

        // Try exact match
        if (TeamEmojis.TryGetValue(teamName, out var emoji))
            return emoji;

        // Try partial match
        foreach (var kvp in TeamEmojis)
        {
            if (teamName.Contains(kvp.Key, StringComparison.OrdinalIgnoreCase))
                return kvp.Value;
        }

        return "🤖"; // Default robot emoji
    }

    /// <summary>
    /// Gets the expression emoji based on worker status.
    /// </summary>
    public static string GetStatusExpression(string status)
    {
        if (string.IsNullOrEmpty(status))
            return "🙂";

        if (StatusExpressions.TryGetValue(status, out var expression))
            return expression;

        return "🙂"; // Default smile
    }

    /// <summary>
    /// Gets the expression emoji based on worker status and energy level.
    /// Low energy workers show tired expression regardless of status.
    /// </summary>
    public static string GetStatusExpression(string status, int energyLevel)
    {
        // Low energy = tired expression
        if (energyLevel < 30)
            return "😓";

        return GetStatusExpression(status);
    }

    /// <summary>
    /// Gets a combined display emoji (team emoji + expression).
    /// Example: "💻🤔" for Backend worker who is Working.
    /// </summary>
    public static string GetCombinedEmoji(string? teamName, string status, int energyLevel)
    {
        var teamEmoji = GetTeamEmoji(teamName);
        var expressionEmoji = GetStatusExpression(status, energyLevel);
        return $"{teamEmoji}{expressionEmoji}";
    }
}
