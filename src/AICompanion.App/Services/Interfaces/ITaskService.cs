using AICompanion.App.Models;
using AICompanion.App.Models.Dtos;
using AICompanion.App.Models.Enums;

namespace AICompanion.App.Services.Interfaces;

/// <summary>
/// Service interface for task management operations.
/// </summary>
public interface ITaskService
{
    /// <summary>
    /// Create a new task.
    /// </summary>
    Task<TaskItem> CreateTaskAsync(TaskCreateDto dto);

    /// <summary>
    /// Update an existing task.
    /// </summary>
    Task<TaskItem?> UpdateTaskAsync(int id, TaskUpdateDto dto);

    /// <summary>
    /// Soft delete a task (preserves audit trail).
    /// </summary>
    Task<bool> DeleteTaskAsync(int id);

    /// <summary>
    /// Get a task by ID.
    /// </summary>
    Task<TaskItem?> GetTaskAsync(int id);

    /// <summary>
    /// Get tasks by filter criteria.
    /// </summary>
    Task<IEnumerable<TaskItem>> GetTasksAsync(TaskFilter filter);

    /// <summary>
    /// Get all overdue tasks (past deadline, not completed).
    /// </summary>
    Task<IEnumerable<TaskItem>> GetOverdueTasksAsync();

    /// <summary>
    /// Get tasks by location context.
    /// </summary>
    Task<IEnumerable<TaskItem>> GetTasksByLocationAsync(string location);

    /// <summary>
    /// Get tasks due within a time window.
    /// </summary>
    Task<IEnumerable<TaskItem>> GetUpcomingTasksAsync(TimeSpan window);

    /// <summary>
    /// Get tasks for AI summary context.
    /// Returns pending and in-progress tasks.
    /// </summary>
    Task<IEnumerable<TaskItem>> GetTasksForAISummaryAsync();

    /// <summary>
    /// Mark a task as completed.
    /// </summary>
    Task<bool> CompleteTaskAsync(int id);

    /// <summary>
    /// Get task statistics.
    /// </summary>
    Task<TaskStatistics> GetStatisticsAsync();

    /// <summary>
    /// Assign a task to an AI worker.
    /// </summary>
    Task<bool> AssignTaskToWorkerAsync(int taskId, int workerId);

    // ==================== Team-Based Filtering ====================

    /// <summary>
    /// Get all tasks assigned to workers in a specific team.
    /// </summary>
    Task<IEnumerable<TaskItem>> GetTasksByTeamAsync(string teamName);

    /// <summary>
    /// Get all tasks assigned to a specific worker (ordered by queue position).
    /// </summary>
    Task<IEnumerable<TaskItem>> GetTasksByWorkerAsync(int workerId);
}

/// <summary>
/// Task statistics for dashboard display.
/// </summary>
public record TaskStatistics(
    int TotalTasks,
    int PendingTasks,
    int OverdueTasks,
    int CompletedToday,
    int CompletedThisWeek);
