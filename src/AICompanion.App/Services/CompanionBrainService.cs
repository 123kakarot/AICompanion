using System.Text.Json;
using AICompanion.App.Data.Repositories;
using AICompanion.App.Models;
using AICompanion.App.Models.Dtos;
using AICompanion.App.Models.Enums;
using AICompanion.App.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Services;

/// <summary>
/// AI companion brain service for intelligent message processing and proactive behaviors.
/// </summary>
public class CompanionBrainService : ICompanionBrainService
{
    private readonly IClaudeService _claude;
    private readonly ITaskService _tasks;
    private readonly ICompanionStateService _stateService;
    private readonly IMessageRepository _messages;
    private readonly ILogger<CompanionBrainService> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public CompanionBrainService(
        IClaudeService claude,
        ITaskService tasks,
        ICompanionStateService stateService,
        IMessageRepository messages,
        ILogger<CompanionBrainService> logger)
    {
        _claude = claude;
        _tasks = tasks;
        _stateService = stateService;
        _messages = messages;
        _logger = logger;
    }

    public async Task<string> ProcessUserMessageAsync(string userId, string message)
    {
        try
        {
            // Build context
            var context = await GetCurrentContextAsync();

            // Get conversation history
            var history = await GetConversationHistoryAsync(userId, limit: 10);

            // Try to extract task from message
            var extractedTask = await ExtractTaskFromMessageAsync(message);
            if (extractedTask != null)
            {
                await _tasks.CreateTaskAsync(extractedTask);
                _logger.LogInformation("Extracted and created task: {Title}", extractedTask.Title);
            }

            // Build system prompt with context
            var systemPrompt = PromptTemplates.FormatPersonalityPrompt(
                context.Status,
                context.PendingTaskCount,
                context.OverdueTaskCount,
                context.NextDeadline?.ToString("g") ?? "None",
                context.CompletedTodayCount);

            // Add user message to history
            var chatMessages = history.ToList();
            chatMessages.Add(new ChatMessage(ChatMessage.UserRole, message));

            // Generate response
            var response = await _claude.GetCompletionAsync(systemPrompt, chatMessages);

            // Store both messages
            await StoreMessageAsync(userId, message, isFromUser: true);
            await StoreMessageAsync(userId, response, isFromUser: false);

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing user message");
            return "I'm having trouble processing your message right now. Please try again.";
        }
    }

    public async Task<string> PerformProactiveCheckInAsync()
    {
        try
        {
            var overdue = await _tasks.GetOverdueTasksAsync();
            var upcoming = await _tasks.GetUpcomingTasksAsync(TimeSpan.FromHours(24));
            var stats = await _tasks.GetStatisticsAsync();

            var prompt = PromptTemplates.FormatCheckInPrompt(
                overdue.Count(),
                upcoming.Count(),
                stats.PendingTasks);

            return await _claude.GetSimpleResponseAsync(prompt);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating proactive check-in");
            return "Hey! Just checking in to see how things are going.";
        }
    }

    public async Task<string> GenerateDailySummaryAsync()
    {
        try
        {
            var stats = await _tasks.GetStatisticsAsync();
            var pendingTasks = await _tasks.GetTasksForAISummaryAsync();
            var overdueCount = pendingTasks.Count(t =>
                t.Deadline.HasValue && t.Deadline < DateTime.UtcNow);

            var prompt = PromptTemplates.FormatDailySummaryPrompt(
                stats.CompletedToday,
                stats.PendingTasks,
                overdueCount);

            return await _claude.GetSimpleResponseAsync(prompt);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating daily summary");
            return "Your daily summary is unavailable right now.";
        }
    }

    public async Task<TaskCreateDto?> ExtractTaskFromMessageAsync(string message)
    {
        try
        {
            var prompt = PromptTemplates.TaskExtraction + "\n\nUser message: " + message;
            var result = await _claude.GetSimpleResponseAsync(prompt);

            // Clean up the response - remove markdown code blocks if present
            result = result.Trim();
            if (result.StartsWith("```json"))
                result = result[7..];
            else if (result.StartsWith("```"))
                result = result[3..];
            if (result.EndsWith("```"))
                result = result[..^3];
            result = result.Trim();

            // Check for null response
            if (result.Equals("null", StringComparison.OrdinalIgnoreCase))
                return null;

            // Try to parse as TaskExtractionResult
            var extracted = JsonSerializer.Deserialize<TaskExtractionResult>(result, JsonOptions);
            if (extracted == null || string.IsNullOrWhiteSpace(extracted.Title))
                return null;

            return new TaskCreateDto(
                Title: extracted.Title,
                Description: extracted.Description,
                Category: ParseCategory(extracted.Category),
                Location: extracted.Location,
                Deadline: extracted.Deadline,
                Priority: ParsePriority(extracted.Priority));
        }
        catch (JsonException ex)
        {
            _logger.LogDebug(ex, "Failed to parse task extraction result");
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error extracting task from message");
            return null;
        }
    }

    public async Task<string> GenerateReminderAsync(TaskItem task)
    {
        try
        {
            var prompt = PromptTemplates.FormatReminderPrompt(
                task.Title,
                task.Deadline?.ToString("g") ?? "No deadline",
                task.Priority.ToString(),
                task.Description);

            return await _claude.GetSimpleResponseAsync(prompt);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating reminder for task {TaskId}", task.Id);
            return $"Reminder: Don't forget about '{task.Title}'!";
        }
    }

    public async Task<CompanionContext> GetCurrentContextAsync()
    {
        var stats = await _tasks.GetStatisticsAsync();
        var upcoming = await _tasks.GetUpcomingTasksAsync(TimeSpan.FromDays(7));
        var nextDeadline = upcoming
            .Where(t => t.Deadline.HasValue)
            .OrderBy(t => t.Deadline)
            .FirstOrDefault()?.Deadline;

        return new CompanionContext(
            Status: _stateService.CurrentStatus.ToString(),
            PendingTaskCount: stats.PendingTasks,
            OverdueTaskCount: stats.OverdueTasks,
            NextDeadline: nextDeadline,
            CompletedTodayCount: stats.CompletedToday);
    }

    private async Task<IEnumerable<ChatMessage>> GetConversationHistoryAsync(string userId, int limit)
    {
        var messages = await _messages.GetByZaloUserIdAsync(userId, limit);
        return messages
            .OrderBy(m => m.SentAt)
            .Select(m => new ChatMessage(
                m.Direction == MessageDirection.Inbound ? ChatMessage.UserRole : ChatMessage.AssistantRole,
                m.Content ?? string.Empty));
    }

    private async Task StoreMessageAsync(string userId, string content, bool isFromUser)
    {
        var message = new Message
        {
            ZaloUserId = userId,
            Content = content,
            Direction = isFromUser ? MessageDirection.Inbound : MessageDirection.Outbound,
            SentAt = DateTime.UtcNow,
            IsRead = !isFromUser
        };
        await _messages.AddAsync(message);
    }

    private static TaskCategory ParseCategory(string? category)
    {
        return category?.ToLowerInvariant() switch
        {
            "work" => TaskCategory.Work,
            "personal" => TaskCategory.Personal,
            "urgent" => TaskCategory.Urgent,
            "routine" => TaskCategory.Routine,
            _ => TaskCategory.General
        };
    }

    private static TaskPriority ParsePriority(string? priority)
    {
        return priority?.ToLowerInvariant() switch
        {
            "low" => TaskPriority.Low,
            "high" => TaskPriority.High,
            "critical" => TaskPriority.Critical,
            _ => TaskPriority.Normal
        };
    }

    /// <summary>
    /// Internal class for JSON deserialization of task extraction.
    /// </summary>
    private class TaskExtractionResult
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; }
        public string? Location { get; set; }
        public DateTime? Deadline { get; set; }
        public string? Priority { get; set; }
    }
}
