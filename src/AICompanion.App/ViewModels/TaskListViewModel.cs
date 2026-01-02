using System.Collections.ObjectModel;
using AICompanion.App.Core;
using AICompanion.App.Models.Dtos;
using AICompanion.App.Models.Enums;
using AICompanion.App.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.ViewModels;

/// <summary>
/// ViewModel for the task list view.
/// </summary>
public partial class TaskListViewModel : ViewModelBase
{
    private readonly ITaskService _taskService;
    private readonly ILogger<TaskListViewModel> _logger;

    /// <summary>
    /// Event raised when a task is completed with the task title.
    /// </summary>
    public event Action<string>? TaskCompleted;

    /// <summary>
    /// Event raised when a task is deleted with the task title.
    /// </summary>
    public event Action<string>? TaskDeleted;

    /// <summary>
    /// Event raised when show completed is toggled.
    /// </summary>
    public event Action<bool>? ShowCompletedToggled;

    /// <summary>
    /// Event raised when tasks are refreshed.
    /// </summary>
    public event Action<int>? TasksRefreshed;

    /// <summary>
    /// Event raised when filters are cleared.
    /// </summary>
    public event Action? FiltersCleared;

    /// <summary>
    /// Event raised when a task is selected.
    /// </summary>
    public event Action<string?>? TaskSelected;

    [ObservableProperty]
    private ObservableCollection<TaskItemViewModel> _tasks = new();

    [ObservableProperty]
    private TaskItemViewModel? _selectedTask;

    [ObservableProperty]
    private TaskItemStatus? _statusFilter;

    [ObservableProperty]
    private TaskCategory? _categoryFilter;

    [ObservableProperty]
    private bool _showCompleted;

    [ObservableProperty]
    private int _totalCount;

    [ObservableProperty]
    private int _overdueCount;

    public TaskListViewModel(ITaskService taskService, ILogger<TaskListViewModel> logger)
    {
        _taskService = taskService;
        _logger = logger;
    }

    /// <summary>
    /// Load tasks from the service.
    /// </summary>
    [RelayCommand]
    public async Task RefreshAsync()
    {
        try
        {
            _logger.LogInformation("=== TaskListViewModel.RefreshAsync START ===");
            IsBusy = true;

            var filter = new TaskFilter(
                Category: CategoryFilter,
                Status: StatusFilter,
                IncludeDeleted: false);

            _logger.LogInformation("Calling TaskService.GetTasksAsync with filter: Category={Category}, Status={Status}, IncludeDeleted={IncludeDeleted}",
                filter.Category, filter.Status, filter.IncludeDeleted);

            var tasks = await _taskService.GetTasksAsync(filter);

            _logger.LogInformation("TaskService returned {Count} tasks", tasks?.Count() ?? 0);

            Tasks.Clear();

            if (tasks == null)
            {
                _logger.LogWarning("⚠️ TaskService returned NULL!");
                return;
            }

            var taskList = tasks.ToList();
            _logger.LogInformation("Processing {Count} tasks...", taskList.Count);

            foreach (var task in taskList)
            {
                _logger.LogDebug("Task: {Title}, Status: {Status}, Completed: {IsCompleted}",
                    task.Title, task.Status, task.Status == TaskItemStatus.Completed);

                if (!ShowCompleted && task.Status == TaskItemStatus.Completed)
                {
                    _logger.LogDebug("Skipping completed task: {Title}", task.Title);
                    continue;
                }

                Tasks.Add(new TaskItemViewModel(task));
            }

            // Update counts
            var stats = await _taskService.GetStatisticsAsync();
            TotalCount = stats.TotalTasks;
            OverdueCount = stats.OverdueTasks;

            _logger.LogDebug("Loaded {Count} tasks", Tasks.Count);
            TasksRefreshed?.Invoke(Tasks.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load tasks");
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Mark selected task as completed.
    /// </summary>
    [RelayCommand]
    private async Task CompleteTaskAsync()
    {
        if (SelectedTask == null) return;

        var taskTitle = SelectedTask.Title;

        try
        {
            var success = await _taskService.CompleteTaskAsync(SelectedTask.Id);
            if (success)
            {
                _logger.LogInformation("Task {TaskId} completed", SelectedTask.Id);
                TaskCompleted?.Invoke(taskTitle);
                await RefreshAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to complete task {TaskId}", SelectedTask.Id);
        }
    }

    /// <summary>
    /// Delete selected task.
    /// </summary>
    [RelayCommand]
    private async Task DeleteTaskAsync()
    {
        if (SelectedTask == null) return;

        var taskTitle = SelectedTask.Title;

        try
        {
            var success = await _taskService.DeleteTaskAsync(SelectedTask.Id);
            if (success)
            {
                _logger.LogInformation("Task {TaskId} deleted", SelectedTask.Id);
                TaskDeleted?.Invoke(taskTitle);
                await RefreshAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete task {TaskId}", SelectedTask.Id);
        }
    }

    /// <summary>
    /// Apply filter and refresh.
    /// </summary>
    [RelayCommand]
    private async Task ApplyFilterAsync()
    {
        await RefreshAsync();
    }

    /// <summary>
    /// Clear all filters.
    /// </summary>
    [RelayCommand]
    private async Task ClearFilterAsync()
    {
        StatusFilter = null;
        CategoryFilter = null;
        ShowCompleted = false;
        FiltersCleared?.Invoke();
        await RefreshAsync();
    }

    partial void OnShowCompletedChanged(bool value)
    {
        ShowCompletedToggled?.Invoke(value);
        // Use dispatcher to properly handle async refresh from property change
        System.Windows.Application.Current.Dispatcher.InvokeAsync(async () => await RefreshAsync());
    }

    partial void OnSelectedTaskChanged(TaskItemViewModel? value)
    {
        TaskSelected?.Invoke(value?.Title);
    }
}
