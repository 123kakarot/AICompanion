using AICompanion.App.Data.Repositories;
using AICompanion.App.Models;
using AICompanion.App.Models.Dtos;
using AICompanion.App.Models.Enums;
using AICompanion.App.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Services;

/// <summary>
/// Service implementation for task management operations.
/// </summary>
public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;
    private readonly ILogger<TaskService> _logger;

    public TaskService(ITaskRepository repository, ILogger<TaskService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<TaskItem> CreateTaskAsync(TaskCreateDto dto)
    {
        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            Category = dto.Category,
            Location = dto.Location,
            Deadline = dto.Deadline,
            Priority = dto.Priority,
            Status = TaskItemStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _repository.AddAsync(task);
        _logger.LogInformation("Created task {TaskId}: {Title}", created.Id, created.Title);
        return created;
    }

    public async Task<TaskItem?> UpdateTaskAsync(int id, TaskUpdateDto dto)
    {
        var task = await _repository.GetByIdAsync(id);
        if (task == null)
        {
            _logger.LogWarning("Task {TaskId} not found for update", id);
            return null;
        }

        if (dto.Title != null) task.Title = dto.Title;
        if (dto.Description != null) task.Description = dto.Description;
        if (dto.Category.HasValue) task.Category = dto.Category.Value;
        if (dto.Location != null) task.Location = dto.Location;
        if (dto.Deadline.HasValue) task.Deadline = dto.Deadline.Value;
        if (dto.Priority.HasValue) task.Priority = dto.Priority.Value;
        if (dto.Status.HasValue) task.Status = dto.Status.Value;

        task.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(task);
        _logger.LogInformation("Updated task {TaskId}", id);
        return task;
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        var task = await _repository.GetByIdAsync(id);
        if (task == null)
        {
            _logger.LogWarning("Task {TaskId} not found for deletion", id);
            return false;
        }

        await _repository.SoftDeleteAsync(id);
        _logger.LogInformation("Soft deleted task {TaskId}", id);
        return true;
    }

    public async Task<TaskItem?> GetTaskAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<TaskItem>> GetTasksAsync(TaskFilter filter)
    {
        return await _repository.GetByFilterAsync(filter);
    }

    public async Task<IEnumerable<TaskItem>> GetOverdueTasksAsync()
    {
        return await _repository.GetOverdueAsync();
    }

    public async Task<IEnumerable<TaskItem>> GetTasksByLocationAsync(string location)
    {
        return await _repository.GetByLocationAsync(location);
    }

    public async Task<IEnumerable<TaskItem>> GetUpcomingTasksAsync(TimeSpan window)
    {
        var deadline = DateTime.UtcNow.Add(window);
        return await _repository.GetUpcomingAsync(deadline);
    }

    public async Task<IEnumerable<TaskItem>> GetTasksForAISummaryAsync()
    {
        var filter = new TaskFilter(
            Status: null,
            IncludeDeleted: false
        );

        var tasks = await _repository.GetByFilterAsync(filter);

        // Return only pending and in-progress tasks for AI context
        return tasks.Where(t =>
            t.Status == TaskItemStatus.Pending ||
            t.Status == TaskItemStatus.InProgress);
    }

    public async Task<bool> CompleteTaskAsync(int id)
    {
        var task = await _repository.GetByIdAsync(id);
        if (task == null)
        {
            _logger.LogWarning("Task {TaskId} not found for completion", id);
            return false;
        }

        task.Status = TaskItemStatus.Completed;
        task.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(task);
        _logger.LogInformation("Completed task {TaskId}: {Title}", id, task.Title);
        return true;
    }

    public async Task<TaskStatistics> GetStatisticsAsync()
    {
        var allTasks = await _repository.GetAllAsync();
        var taskList = allTasks.ToList();

        var today = DateTime.UtcNow.Date;
        var weekStart = today.AddDays(-(int)today.DayOfWeek);

        var totalTasks = taskList.Count;
        var pendingTasks = taskList.Count(t => t.Status == TaskItemStatus.Pending);
        var overdueTasks = taskList.Count(t =>
            t.Deadline < DateTime.UtcNow &&
            t.Status != TaskItemStatus.Completed);
        var completedToday = taskList.Count(t =>
            t.Status == TaskItemStatus.Completed &&
            t.UpdatedAt.Date == today);
        var completedThisWeek = taskList.Count(t =>
            t.Status == TaskItemStatus.Completed &&
            t.UpdatedAt >= weekStart);

        return new TaskStatistics(
            totalTasks,
            pendingTasks,
            overdueTasks,
            completedToday,
            completedThisWeek);
    }

    public async Task<bool> AssignTaskToWorkerAsync(int taskId, int workerId)
    {
        try
        {
            var task = await _repository.GetByIdAsync(taskId);
            if (task == null)
            {
                _logger.LogWarning("Task {TaskId} not found for assignment", taskId);
                return false;
            }

            // Update task status to In Progress
            task.Status = TaskItemStatus.InProgress;
            task.UpdatedAt = DateTime.UtcNow;
            await _repository.UpdateAsync(task);

            _logger.LogInformation("Assigned task {TaskId} to worker {WorkerId}", taskId, workerId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error assigning task {TaskId} to worker {WorkerId}", taskId, workerId);
            return false;
        }
    }

    // ==================== Team-Based Filtering ====================

    public async Task<IEnumerable<TaskItem>> GetTasksByTeamAsync(string teamName)
    {
        try
        {
            var filter = new TaskFilter(IncludeDeleted: false);
            var allTasks = await GetTasksAsync(filter);

            return allTasks
                .Where(t => t.AssignedWorker != null &&
                           t.AssignedWorker.TeamName == teamName)
                .OrderBy(t => t.AssignedWorker!.WorkerId)
                .ThenBy(t => t.QueuePosition);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving tasks for team {TeamName}", teamName);
            throw;
        }
    }

    public async Task<IEnumerable<TaskItem>> GetTasksByWorkerAsync(int workerId)
    {
        try
        {
            var filter = new TaskFilter(IncludeDeleted: false);
            var allTasks = await GetTasksAsync(filter);

            return allTasks
                .Where(t => t.AssignedWorkerId == workerId &&
                           (t.Status == TaskItemStatus.Pending ||
                            t.Status == TaskItemStatus.InProgress))
                .OrderBy(t => t.QueuePosition);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving tasks for worker {WorkerId}", workerId);
            throw;
        }
    }
}
