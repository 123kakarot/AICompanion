using AICompanion.App.Core;
using AICompanion.App.Helpers;
using AICompanion.App.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AICompanion.App.ViewModels;

/// <summary>
/// ViewModel for a single AI worker in the grid.
/// </summary>
public partial class AiWorkerViewModel : ViewModelBase
{
    private readonly AiWorker _worker;

    public AiWorkerViewModel(AiWorker worker)
    {
        _worker = worker;
    }

    public int Id => _worker.Id;

    public string WorkerId
    {
        get => _worker.WorkerId;
        set
        {
            if (_worker.WorkerId != value)
            {
                _worker.WorkerId = value;
                OnPropertyChanged();
            }
        }
    }

    public string ModelName
    {
        get => _worker.ModelName;
        set
        {
            if (_worker.ModelName != value)
            {
                _worker.ModelName = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DisplayName));
            }
        }
    }

    /// <summary>
    /// Display name combining worker ID and model name.
    /// </summary>
    public string DisplayName => $"{WorkerId} - {ModelName}";

    public string AvatarPath
    {
        get => _worker.AvatarPath;
        set
        {
            if (_worker.AvatarPath != value)
            {
                _worker.AvatarPath = value;
                OnPropertyChanged();
            }
        }
    }

    public int EnergyLevel
    {
        get => _worker.EnergyLevel;
        set
        {
            if (_worker.EnergyLevel != value)
            {
                _worker.EnergyLevel = Math.Clamp(value, 0, 100);
                OnPropertyChanged();
                OnPropertyChanged(nameof(EnergyDisplay));
                OnPropertyChanged(nameof(EnergyColor));
                OnPropertyChanged(nameof(IsLowEnergy));
                OnPropertyChanged(nameof(StatusExpression));
                OnPropertyChanged(nameof(CombinedEmoji));
            }
        }
    }

    /// <summary>
    /// Display string for energy level.
    /// </summary>
    public string EnergyDisplay => $"{EnergyLevel}%";

    /// <summary>
    /// Color indicator based on energy level.
    /// </summary>
    public string EnergyColor => EnergyLevel switch
    {
        >= 80 => "#4CAF50", // Green
        >= 50 => "#FF9800", // Orange
        >= 20 => "#F44336", // Red
        _ => "#B71C1C"      // Dark Red
    };

    /// <summary>
    /// True if energy is below 20%.
    /// </summary>
    public bool IsLowEnergy => EnergyLevel < 20;

    public string Status
    {
        get => _worker.Status;
        set
        {
            if (_worker.Status != value)
            {
                _worker.Status = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(StatusColor));
                OnPropertyChanged(nameof(IsAvailable));
                OnPropertyChanged(nameof(IsWorking));
                OnPropertyChanged(nameof(IsResting));
                OnPropertyChanged(nameof(StatusExpression));
                OnPropertyChanged(nameof(CombinedEmoji));
            }
        }
    }

    /// <summary>
    /// Color indicator based on status.
    /// </summary>
    public string StatusColor => Status switch
    {
        "Available" => "#4CAF50",  // Green
        "Working" => "#2196F3",    // Blue
        "Resting" => "#FFC107",    // Amber
        _ => "#9E9E9E"             // Gray
    };

    public bool IsAvailable => Status == "Available";
    public bool IsWorking => Status == "Working";
    public bool IsResting => Status == "Resting";

    public DateTime? RestUntil
    {
        get => _worker.RestUntil;
        set
        {
            if (_worker.RestUntil != value)
            {
                _worker.RestUntil = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(RestTimeRemaining));
            }
        }
    }

    /// <summary>
    /// Display string for remaining rest time.
    /// </summary>
    public string RestTimeRemaining
    {
        get
        {
            if (RestUntil == null || !IsResting)
                return string.Empty;

            var remaining = RestUntil.Value - DateTime.UtcNow;
            if (remaining.TotalSeconds <= 0)
                return "Ready";

            if (remaining.TotalHours >= 1)
                return $"{(int)remaining.TotalHours}h {remaining.Minutes}m";

            return $"{remaining.Minutes}m {remaining.Seconds}s";
        }
    }

    public int? AssignedTaskId
    {
        get => _worker.AssignedTaskId;
        set
        {
            if (_worker.AssignedTaskId != value)
            {
                _worker.AssignedTaskId = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasAssignedTask));
                OnPropertyChanged(nameof(AssignedTaskTitle));
                OnPropertyChanged(nameof(AssignedTaskCategory));
                OnPropertyChanged(nameof(AssignedTaskPriority));
                OnPropertyChanged(nameof(AssignedTaskDeadline));
                OnPropertyChanged(nameof(AssignedTaskDisplay));
            }
        }
    }

    public bool HasAssignedTask => AssignedTaskId.HasValue;

    /// <summary>
    /// Title of the currently assigned task (if any).
    /// </summary>
    public string? AssignedTaskTitle => _worker.AssignedTask?.Title;

    /// <summary>
    /// Category of the currently assigned task (if any).
    /// </summary>
    public string? AssignedTaskCategory => _worker.AssignedTask?.Category.ToString();

    /// <summary>
    /// Priority of the currently assigned task (if any).
    /// </summary>
    public string? AssignedTaskPriority => _worker.AssignedTask?.Priority.ToString();

    /// <summary>
    /// Deadline of the currently assigned task (if any).
    /// </summary>
    public string? AssignedTaskDeadline => _worker.AssignedTask?.Deadline?.ToString("g") ?? "No deadline";

    /// <summary>
    /// Display string for currently assigned task.
    /// </summary>
    public string AssignedTaskDisplay => HasAssignedTask && _worker.AssignedTask != null
        ? $"📋 {_worker.AssignedTask.Title}"
        : "No task assigned";

    public int TasksCompleted
    {
        get => _worker.TasksCompleted;
        set
        {
            if (_worker.TasksCompleted != value)
            {
                _worker.TasksCompleted = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CompletionRate));
            }
        }
    }

    public int TasksAssigned
    {
        get => _worker.TasksAssigned;
        set
        {
            if (_worker.TasksAssigned != value)
            {
                _worker.TasksAssigned = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CompletionRate));
            }
        }
    }

    /// <summary>
    /// Task completion rate as a percentage.
    /// </summary>
    public double CompletionRate
    {
        get
        {
            if (TasksAssigned == 0)
                return 0.0;

            return (double)TasksCompleted / TasksAssigned * 100.0;
        }
    }

    /// <summary>
    /// Display string for task statistics.
    /// </summary>
    public string TaskStats => $"{TasksCompleted}/{TasksAssigned} ({CompletionRate:F1}%)";

    public string? TeamName
    {
        get => _worker.TeamName;
        set
        {
            if (_worker.TeamName != value)
            {
                _worker.TeamName = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasTeam));
                OnPropertyChanged(nameof(AvatarEmoji));
                OnPropertyChanged(nameof(CombinedEmoji));
            }
        }
    }

    public bool IsLeader
    {
        get => _worker.IsLeader;
        set
        {
            if (_worker.IsLeader != value)
            {
                _worker.IsLeader = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(RoleDisplay));
            }
        }
    }

    public int? LeaderId
    {
        get => _worker.LeaderId;
        set
        {
            if (_worker.LeaderId != value)
            {
                _worker.LeaderId = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// True if worker belongs to a team.
    /// </summary>
    public bool HasTeam => !string.IsNullOrEmpty(TeamName);

    /// <summary>
    /// Display string for role (Leader or Member).
    /// </summary>
    public string RoleDisplay => IsLeader ? "Team Leader ⭐" : "Team Member";

    // ===== Avatar Properties =====

    /// <summary>
    /// Unique avatar color for this worker (hex color code).
    /// </summary>
    public string AvatarColor => AvatarHelper.GetAvatarColor(WorkerId);

    /// <summary>
    /// Avatar initials (e.g., "A1" for AI_001, "A12" for AI_012).
    /// </summary>
    public string AvatarInitials => AvatarHelper.GetInitials(WorkerId);

    /// <summary>
    /// Team-based emoji (e.g., 💻 for Backend, ⚡ for Support).
    /// </summary>
    public string AvatarEmoji => AvatarHelper.GetTeamEmoji(TeamName);

    /// <summary>
    /// Status-based expression emoji (e.g., 😊 Available, 🤔 Working, 😴 Resting).
    /// </summary>
    public string StatusExpression => AvatarHelper.GetStatusExpression(Status, EnergyLevel);

    /// <summary>
    /// Combined emoji display (team emoji + status expression).
    /// </summary>
    public string CombinedEmoji => AvatarHelper.GetCombinedEmoji(TeamName, Status, EnergyLevel);

    /// <summary>
    /// Get the underlying AiWorker model.
    /// </summary>
    public AiWorker GetModel() => _worker;

    /// <summary>
    /// Decrease energy level by specified amount (when working).
    /// </summary>
    public void ConsumeEnergy(int amount)
    {
        EnergyLevel -= amount;
    }

    /// <summary>
    /// Restore energy level (during rest).
    /// </summary>
    public void RestoreEnergy(int amount)
    {
        EnergyLevel += amount;
    }

    /// <summary>
    /// Start rest period for specified duration.
    /// </summary>
    public void StartRest(TimeSpan duration)
    {
        Status = "Resting";
        RestUntil = DateTime.UtcNow.Add(duration);
    }

    /// <summary>
    /// End rest period and restore to available status.
    /// </summary>
    public void EndRest()
    {
        Status = "Available";
        RestUntil = null;
        EnergyLevel = 100; // Full energy after rest
    }

    /// <summary>
    /// Refresh the rest time remaining display (called by timer for real-time countdown).
    /// </summary>
    public void RefreshRestTimeDisplay()
    {
        OnPropertyChanged(nameof(RestTimeRemaining));
    }
}
