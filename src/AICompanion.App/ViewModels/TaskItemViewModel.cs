using AICompanion.App.Core;
using AICompanion.App.Models;
using AICompanion.App.Models.Enums;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AICompanion.App.ViewModels;

/// <summary>
/// ViewModel for a single task item in the task list.
/// </summary>
public partial class TaskItemViewModel : ViewModelBase
{
    private readonly TaskItem _task;

    public TaskItemViewModel(TaskItem task)
    {
        _task = task;
    }

    public int Id => _task.Id;

    public string Title
    {
        get => _task.Title;
        set
        {
            if (_task.Title != value)
            {
                _task.Title = value;
                OnPropertyChanged();
            }
        }
    }

    public string? Description
    {
        get => _task.Description;
        set
        {
            if (_task.Description != value)
            {
                _task.Description = value;
                OnPropertyChanged();
            }
        }
    }

    public TaskCategory Category
    {
        get => _task.Category;
        set
        {
            if (_task.Category != value)
            {
                _task.Category = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CategoryDisplay));
            }
        }
    }

    public string CategoryDisplay => Category.ToString();

    public TaskPriority Priority
    {
        get => _task.Priority;
        set
        {
            if (_task.Priority != value)
            {
                _task.Priority = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PriorityDisplay));
                OnPropertyChanged(nameof(PriorityColor));
            }
        }
    }

    public string PriorityDisplay => Priority.ToString();

    public string PriorityColor => Priority switch
    {
        TaskPriority.Low => "#808080",
        TaskPriority.Normal => "#4CAF50",
        TaskPriority.High => "#FF9800",
        TaskPriority.Critical => "#F44336",
        _ => "#808080"
    };

    public TaskItemStatus Status
    {
        get => _task.Status;
        set
        {
            if (_task.Status != value)
            {
                _task.Status = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(StatusDisplay));
                OnPropertyChanged(nameof(IsCompleted));
                OnPropertyChanged(nameof(TaskOpacity));
                OnPropertyChanged(nameof(TitleDecoration));
            }
        }
    }

    public string StatusDisplay => Status switch
    {
        TaskItemStatus.InProgress => "In Progress",
        TaskItemStatus.OnHold => "On Hold",
        _ => Status.ToString()
    };

    public bool IsCompleted => Status == TaskItemStatus.Completed;

    /// <summary>
    /// Opacity for completed tasks (dimmed).
    /// </summary>
    public double TaskOpacity => IsCompleted ? 0.5 : 1.0;

    /// <summary>
    /// Text decoration for completed tasks (strikethrough).
    /// </summary>
    public string TitleDecoration => IsCompleted ? "Strikethrough" : "None";

    public DateTime? Deadline
    {
        get => _task.Deadline;
        set
        {
            if (_task.Deadline != value)
            {
                _task.Deadline = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DeadlineDisplay));
                OnPropertyChanged(nameof(IsOverdue));
            }
        }
    }

    public string DeadlineDisplay => Deadline?.ToString("g") ?? "No deadline";

    public bool IsOverdue => Deadline.HasValue &&
                             Deadline < DateTime.UtcNow &&
                             Status != TaskItemStatus.Completed;

    public string? Location
    {
        get => _task.Location;
        set
        {
            if (_task.Location != value)
            {
                _task.Location = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// ID of the assigned AI worker (nullable).
    /// </summary>
    public int? AssignedWorkerId => _task.AssignedWorkerId;

    /// <summary>
    /// True if task has an assigned worker.
    /// </summary>
    public bool HasAssignedWorker => _task.AssignedWorker != null;

    /// <summary>
    /// Display string for assigned worker.
    /// </summary>
    public string AssignedWorkerDisplay =>
        _task.AssignedWorker != null
            ? $"👤 {_task.AssignedWorker.WorkerId}"
            : string.Empty;

    /// <summary>
    /// Assigned worker's team name (if assigned).
    /// </summary>
    public string? AssignedWorkerTeam => _task.AssignedWorker?.TeamName;

    /// <summary>
    /// Queue position for this task (1-based, null if not queued).
    /// </summary>
    public int? QueuePosition => _task.QueuePosition;

    /// <summary>
    /// Task execution progress (0-100%).
    /// </summary>
    public int ProgressPercentage => _task.ProgressPercentage;

    /// <summary>
    /// Current status message during execution.
    /// </summary>
    public string? StatusMessage => _task.StatusMessage;

    /// <summary>
    /// Estimated completion time.
    /// </summary>
    public DateTime? EstimatedCompletionTime => _task.EstimatedCompletionTime;

    /// <summary>
    /// Display string for estimated completion (e.g., "~5 minutes remaining").
    /// </summary>
    public string EstimatedTimeDisplay
    {
        get
        {
            if (!EstimatedCompletionTime.HasValue)
                return string.Empty;

            var remaining = EstimatedCompletionTime.Value - DateTime.UtcNow;
            if (remaining.TotalSeconds < 0)
                return "Completing...";

            if (remaining.TotalHours >= 1)
                return $"~{(int)remaining.TotalHours}h {remaining.Minutes}m remaining";
            if (remaining.TotalMinutes >= 1)
                return $"~{(int)remaining.TotalMinutes}m remaining";

            return $"~{(int)remaining.TotalSeconds}s remaining";
        }
    }

    /// <summary>
    /// Output file path or result location.
    /// </summary>
    public string? OutputPath => _task.OutputPath;

    /// <summary>
    /// True if task has output path.
    /// </summary>
    public bool HasOutputPath => !string.IsNullOrWhiteSpace(_task.OutputPath);

    /// <summary>
    /// Get the underlying TaskItem model.
    /// </summary>
    public TaskItem GetModel() => _task;
}
