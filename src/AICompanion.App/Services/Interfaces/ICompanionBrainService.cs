using AICompanion.App.Models;
using AICompanion.App.Models.Dtos;

namespace AICompanion.App.Services.Interfaces;

/// <summary>
/// Service interface for AI companion brain operations.
/// Handles intelligent message processing, proactive behaviors, and context-aware responses.
/// </summary>
public interface ICompanionBrainService
{
    /// <summary>
    /// Process a user message and generate an AI response.
    /// Also extracts tasks if mentioned in the message.
    /// </summary>
    /// <param name="userId">Zalo user ID.</param>
    /// <param name="message">User's message text.</param>
    /// <returns>AI-generated response.</returns>
    Task<string> ProcessUserMessageAsync(string userId, string message);

    /// <summary>
    /// Generate a proactive check-in message based on current tasks and deadlines.
    /// </summary>
    /// <returns>Check-in message.</returns>
    Task<string> PerformProactiveCheckInAsync();

    /// <summary>
    /// Generate a daily summary of tasks and productivity.
    /// </summary>
    /// <returns>Daily summary message.</returns>
    Task<string> GenerateDailySummaryAsync();

    /// <summary>
    /// Extract a task from natural language message.
    /// </summary>
    /// <param name="message">User message to analyze.</param>
    /// <returns>Extracted task or null if no task detected.</returns>
    Task<TaskCreateDto?> ExtractTaskFromMessageAsync(string message);

    /// <summary>
    /// Generate a reminder message for a specific task.
    /// </summary>
    /// <param name="task">Task to remind about.</param>
    /// <returns>Reminder message text.</returns>
    Task<string> GenerateReminderAsync(TaskItem task);

    /// <summary>
    /// Build current context for AI interactions.
    /// </summary>
    /// <returns>Current companion context.</returns>
    Task<CompanionContext> GetCurrentContextAsync();
}

/// <summary>
/// Represents the current context for AI interactions.
/// </summary>
public record CompanionContext(
    string Status,
    int PendingTaskCount,
    int OverdueTaskCount,
    DateTime? NextDeadline,
    int CompletedTodayCount);
