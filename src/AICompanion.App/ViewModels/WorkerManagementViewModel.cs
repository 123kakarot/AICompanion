using System.Collections.ObjectModel;
using System.Windows.Threading;
using AICompanion.App.Core;
using AICompanion.App.Data;
using AICompanion.App.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.ViewModels;

/// <summary>
/// ViewModel for AI Worker management and monitoring
/// </summary>
public partial class WorkerManagementViewModel : ViewModelBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<WorkerManagementViewModel> _logger;
    private readonly DispatcherTimer _refreshTimer;

    [ObservableProperty]
    private ObservableCollection<WorkerCardViewModel> _workers = new();

    [ObservableProperty]
    private WorkerCardViewModel? _selectedWorker;

    [ObservableProperty]
    private int _totalWorkers = 0;

    [ObservableProperty]
    private int _availableWorkers = 0;

    [ObservableProperty]
    private int _workingWorkers = 0;

    [ObservableProperty]
    private int _restingWorkers = 0;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private bool _showAvailableOnly = false;

    public WorkerManagementViewModel(
        AppDbContext context,
        ILogger<WorkerManagementViewModel> logger)
    {
        _context = context;
        _logger = logger;

        // Auto-refresh every 3 seconds
        _refreshTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(3)
        };
        _refreshTimer.Tick += async (s, e) => await RefreshWorkersAsync();
        _refreshTimer.Start();

        // Initial load
        _ = RefreshWorkersAsync();
    }

    /// <summary>
    /// Refresh workers from database
    /// </summary>
    [RelayCommand]
    private async Task RefreshWorkersAsync()
    {
        try
        {
            var workers = await _context.AiWorkers
                .Where(w => !w.IsDeleted)
                .Include(w => w.AssignedTask)
                .ToListAsync();

            Workers.Clear();

            foreach (var worker in workers)
            {
                var viewModel = new WorkerCardViewModel
                {
                    WorkerId = worker.WorkerId,
                    Name = worker.Name,
                    ModelName = worker.ModelName,
                    AvatarPath = worker.AvatarPath,
                    EnergyLevel = worker.EnergyLevel,
                    Status = worker.Status,
                    Skills = worker.Skills,
                    Team = worker.Team ?? "Unassigned",
                    TasksCompleted = worker.TasksCompleted,
                    TasksAssigned = worker.TasksAssigned,
                    IsLeader = worker.IsLeader,
                    AssignedTaskTitle = worker.AssignedTask?.Title ?? "None"
                };

                Workers.Add(viewModel);
            }

            // Update statistics
            TotalWorkers = Workers.Count;
            AvailableWorkers = Workers.Count(w => w.Status == "Available");
            WorkingWorkers = Workers.Count(w => w.Status == "Working");
            RestingWorkers = Workers.Count(w => w.Status == "Resting");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to refresh workers");
        }
    }

    /// <summary>
    /// Add new worker
    /// </summary>
    [RelayCommand]
    private async Task AddWorkerAsync()
    {
        try
        {
            var newWorker = new AiWorker
            {
                WorkerId = $"AI_{TotalWorkers + 1:000}",
                Name = $"AI Worker {TotalWorkers + 1}",
                ModelName = "Claude Sonnet 4.5",
                AvatarPath = "/Resources/robot-avatar.png",
                EnergyLevel = 100,
                Status = "Available",
                Skills = "C#, .NET, Testing",
                TeamName = "Development",
                IsLeader = false
            };

            _context.AiWorkers.Add(newWorker);
            await _context.SaveChangesAsync();

            await RefreshWorkersAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add worker");
        }
    }

    /// <summary>
    /// Edit worker
    /// </summary>
    [RelayCommand]
    private void EditWorker(WorkerCardViewModel worker)
    {
        SelectedWorker = worker;
        _logger.LogInformation("Editing worker: {WorkerId}", worker.WorkerId);
    }

    /// <summary>
    /// Rest worker
    /// </summary>
    [RelayCommand]
    private async Task RestWorkerAsync(WorkerCardViewModel workerVm)
    {
        try
        {
            var worker = await _context.AiWorkers
                .FirstOrDefaultAsync(w => w.WorkerId == workerVm.WorkerId);

            if (worker != null)
            {
                worker.Status = "Resting";
                worker.RestUntil = DateTime.UtcNow.AddMinutes(30);
                await _context.SaveChangesAsync();

                await RefreshWorkersAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to rest worker");
        }
    }

    /// <summary>
    /// Activate worker
    /// </summary>
    [RelayCommand]
    private async Task ActivateWorkerAsync(WorkerCardViewModel workerVm)
    {
        try
        {
            var worker = await _context.AiWorkers
                .FirstOrDefaultAsync(w => w.WorkerId == workerVm.WorkerId);

            if (worker != null)
            {
                worker.Status = "Available";
                worker.RestUntil = null;
                worker.EnergyLevel = 100;
                await _context.SaveChangesAsync();

                await RefreshWorkersAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to activate worker");
        }
    }
}

/// <summary>
/// View model for individual worker card
/// </summary>
public partial class WorkerCardViewModel : ObservableObject
{
    [ObservableProperty]
    private string _workerId = string.Empty;

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _modelName = string.Empty;

    [ObservableProperty]
    private string _avatarPath = string.Empty;

    [ObservableProperty]
    private int _energyLevel = 100;

    [ObservableProperty]
    private string _status = "Available";

    [ObservableProperty]
    private string _skills = string.Empty;

    [ObservableProperty]
    private string _team = string.Empty;

    [ObservableProperty]
    private int _tasksCompleted = 0;

    [ObservableProperty]
    private int _tasksAssigned = 0;

    [ObservableProperty]
    private bool _isLeader = false;

    [ObservableProperty]
    private string _assignedTaskTitle = "None";

    public string StatusColor => Status switch
    {
        "Available" => "#38ef7d",
        "Working" => "#667eea",
        "Resting" => "#f093fb",
        _ => "#808080"
    };

    public string EnergyColor => EnergyLevel switch
    {
        >= 70 => "#38ef7d",
        >= 40 => "#f093fb",
        _ => "#eb3349"
    };

    public string SuccessRate =>
        TasksAssigned > 0
            ? $"{(TasksCompleted * 100.0 / TasksAssigned):F0}%"
            : "N/A";
}
