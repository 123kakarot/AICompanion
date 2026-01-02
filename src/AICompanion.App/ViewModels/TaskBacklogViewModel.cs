using System.Collections.ObjectModel;
using System.Windows;
using AICompanion.App.Core;
using AICompanion.App.Models;
using AICompanion.App.Models.Dtos;
using AICompanion.App.Models.Enums;
using AICompanion.App.Services.Interfaces;
using AICompanion.App.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.ViewModels;

/// <summary>
/// ViewModel for Task Backlog Window with status-based tabs (Backlog, In Progress, Completed).
/// </summary>
public partial class TaskBacklogViewModel : ViewModelBase
{
    private readonly ITaskService _taskService;
    private readonly IProjectService _projectService;
    private readonly ILogger<TaskBacklogViewModel> _logger;

    [ObservableProperty]
    private ObservableCollection<TaskItemViewModel> _backlogTasks = new();

    [ObservableProperty]
    private ObservableCollection<TaskItemViewModel> _inProgressTasks = new();

    [ObservableProperty]
    private ObservableCollection<TaskItemViewModel> _completedTasks = new();

    [ObservableProperty]
    private TaskItemViewModel? _selectedTask;

    [ObservableProperty]
    private int _selectedTabIndex = 0;

    [ObservableProperty]
    private int _backlogCount;

    [ObservableProperty]
    private int _inProgressCount;

    [ObservableProperty]
    private int _completedCount;

    public TaskBacklogViewModel(
        ITaskService taskService,
        IProjectService projectService,
        ILogger<TaskBacklogViewModel> logger)
    {
        _taskService = taskService;
        _projectService = projectService;
        _logger = logger;
    }

    /// <summary>
    /// Load all tasks and filter by status into appropriate collections.
    /// </summary>
    [RelayCommand]
    private async Task RefreshAsync()
    {
        try
        {
            _logger.LogInformation("Refreshing Task Backlog...");
            IsBusy = true;

            var filter = new TaskFilter(IncludeDeleted: false);
            var allTasks = await _taskService.GetTasksAsync(filter);

            BacklogTasks.Clear();
            InProgressTasks.Clear();
            CompletedTasks.Clear();

            foreach (var task in allTasks)
            {
                var vm = new TaskItemViewModel(task);

                switch (task.Status)
                {
                    case TaskItemStatus.Pending:
                        BacklogTasks.Add(vm);
                        break;
                    case TaskItemStatus.InProgress:
                        InProgressTasks.Add(vm);
                        break;
                    case TaskItemStatus.Completed:
                        CompletedTasks.Add(vm);
                        break;
                }
            }

            BacklogCount = BacklogTasks.Count;
            InProgressCount = InProgressTasks.Count;
            CompletedCount = CompletedTasks.Count;

            _logger.LogInformation("Task Backlog refreshed: Backlog={Backlog}, InProgress={InProgress}, Completed={Completed}",
                BacklogCount, InProgressCount, CompletedCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error refreshing Task Backlog");
            MessageBox.Show($"Error loading tasks: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Open TaskFormDialog to create a new task.
    /// </summary>
    [RelayCommand]
    private async Task NewTask()
    {
        try
        {
            var dialog = new TaskFormDialog();
            dialog.Owner = Application.Current.MainWindow;

            if (dialog.ShowDialog() == true && dialog.CreatedTask != null)
            {
                _logger.LogInformation("Task created: {Title}", dialog.CreatedTask.Title);
                await RefreshAsync(); // Reload to show new task
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating task");
            MessageBox.Show($"Error creating task: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Edit selected task.
    /// </summary>
    [RelayCommand]
    private async Task EditTask(TaskItemViewModel? task)
    {
        if (task == null) return;

        try
        {
            // For now, just show a message - full edit implementation can be added later
            MessageBox.Show($"Edit functionality for task '{task.Title}' will be implemented in Phase 2.",
                "Edit Task", MessageBoxButton.OK, MessageBoxImage.Information);

            // TODO: Open TaskFormDialog in edit mode
            // var dialog = new TaskFormDialog(task);
            // if (dialog.ShowDialog() == true) await RefreshAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error editing task {Id}", task.Id);
            MessageBox.Show($"Error: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Delete selected task with confirmation.
    /// </summary>
    [RelayCommand]
    private async Task DeleteTask(TaskItemViewModel? task)
    {
        if (task == null) return;

        var result = MessageBox.Show(
            $"Delete task '{task.Title}'?\n\nThis will soft-delete the task.",
            "Confirm Delete",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            try
            {
                var success = await _taskService.DeleteTaskAsync(task.Id);
                if (success)
                {
                    _logger.LogInformation("Task deleted: {Id} - {Title}", task.Id, task.Title);
                    await RefreshAsync();
                }
                else
                {
                    MessageBox.Show("Failed to delete task.", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting task {Id}", task.Id);
                MessageBox.Show($"Error deleting task: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
