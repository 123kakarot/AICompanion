using System.Collections.ObjectModel;
using System.Windows.Input;
using AICompanion.App.Core;
using AICompanion.App.Models;
using AICompanion.App.Services.Interfaces;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.ViewModels;

/// <summary>
/// ViewModel for the Enhanced Live Monitor showing real-time AI worker activity.
/// </summary>
public partial class EnhancedLiveMonitorViewModel : ViewModelBase
{
    private readonly IAiWorkerService _workerService;
    private readonly IAiConversationEngine _conversationEngine;
    private readonly ILogger<EnhancedLiveMonitorViewModel> _logger;
    private System.Timers.Timer? _activityUpdateTimer;
    private bool _isMonitoring = false;

    public EnhancedLiveMonitorViewModel(
        IAiWorkerService workerService,
        IAiConversationEngine conversationEngine,
        ILogger<EnhancedLiveMonitorViewModel> logger)
    {
        _workerService = workerService;
        _conversationEngine = conversationEngine;
        _logger = logger;

        // Initialize collections for 12 workers
        Worker1Activities = new ObservableCollection<WorkerActivityLog>();
        Worker2Activities = new ObservableCollection<WorkerActivityLog>();
        Worker3Activities = new ObservableCollection<WorkerActivityLog>();
        Worker4Activities = new ObservableCollection<WorkerActivityLog>();
        Worker5Activities = new ObservableCollection<WorkerActivityLog>();
        Worker6Activities = new ObservableCollection<WorkerActivityLog>();
        Worker7Activities = new ObservableCollection<WorkerActivityLog>();
        Worker8Activities = new ObservableCollection<WorkerActivityLog>();
        Worker9Activities = new ObservableCollection<WorkerActivityLog>();
        Worker10Activities = new ObservableCollection<WorkerActivityLog>();
        Worker11Activities = new ObservableCollection<WorkerActivityLog>();
        Worker12Activities = new ObservableCollection<WorkerActivityLog>();

        MonitoredWorkers = new ObservableCollection<AiWorkerViewModel>();

        // Commands
        StartMonitoringCommand = new AsyncRelayCommand(StartMonitoringAsync);
        StopMonitoringCommand = new RelayCommand(StopMonitoring);
        RefreshWorkersCommand = new AsyncRelayCommand(LoadMonitoredWorkersAsync);
    }

    /// <summary>
    /// Activity logs for Worker 1.
    /// </summary>
    public ObservableCollection<WorkerActivityLog> Worker1Activities { get; }

    /// <summary>
    /// Activity logs for Worker 2.
    /// </summary>
    public ObservableCollection<WorkerActivityLog> Worker2Activities { get; }

    /// <summary>
    /// Activity logs for Worker 3.
    /// </summary>
    public ObservableCollection<WorkerActivityLog> Worker3Activities { get; }

    /// <summary>
    /// Activity logs for Worker 4.
    /// </summary>
    public ObservableCollection<WorkerActivityLog> Worker4Activities { get; }

    /// <summary>
    /// Activity logs for Worker 5.
    /// </summary>
    public ObservableCollection<WorkerActivityLog> Worker5Activities { get; }

    /// <summary>
    /// Activity logs for Worker 6.
    /// </summary>
    public ObservableCollection<WorkerActivityLog> Worker6Activities { get; }

    /// <summary>
    /// Activity logs for Worker 7.
    /// </summary>
    public ObservableCollection<WorkerActivityLog> Worker7Activities { get; }

    /// <summary>
    /// Activity logs for Worker 8.
    /// </summary>
    public ObservableCollection<WorkerActivityLog> Worker8Activities { get; }

    /// <summary>
    /// Activity logs for Worker 9.
    /// </summary>
    public ObservableCollection<WorkerActivityLog> Worker9Activities { get; }

    /// <summary>
    /// Activity logs for Worker 10.
    /// </summary>
    public ObservableCollection<WorkerActivityLog> Worker10Activities { get; }

    /// <summary>
    /// Activity logs for Worker 11.
    /// </summary>
    public ObservableCollection<WorkerActivityLog> Worker11Activities { get; }

    /// <summary>
    /// Activity logs for Worker 12.
    /// </summary>
    public ObservableCollection<WorkerActivityLog> Worker12Activities { get; }

    /// <summary>
    /// Collection of workers currently being monitored.
    /// </summary>
    public ObservableCollection<AiWorkerViewModel> MonitoredWorkers { get; }

    /// <summary>
    /// Worker slot 1 ViewModel.
    /// </summary>
    private AiWorkerViewModel? _worker1;
    public AiWorkerViewModel? Worker1
    {
        get => _worker1;
        set
        {
            if (_worker1 != value)
            {
                _worker1 = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Worker1Name));
                OnPropertyChanged(nameof(Worker1Status));
            }
        }
    }

    /// <summary>
    /// Worker slot 2 ViewModel.
    /// </summary>
    private AiWorkerViewModel? _worker2;
    public AiWorkerViewModel? Worker2
    {
        get => _worker2;
        set
        {
            if (_worker2 != value)
            {
                _worker2 = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Worker2Name));
                OnPropertyChanged(nameof(Worker2Status));
            }
        }
    }

    /// <summary>
    /// Worker slot 3 ViewModel.
    /// </summary>
    private AiWorkerViewModel? _worker3;
    public AiWorkerViewModel? Worker3
    {
        get => _worker3;
        set
        {
            if (_worker3 != value)
            {
                _worker3 = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Worker3Name));
                OnPropertyChanged(nameof(Worker3Status));
            }
        }
    }

    /// <summary>
    /// Worker slot 4 ViewModel.
    /// </summary>
    private AiWorkerViewModel? _worker4;
    public AiWorkerViewModel? Worker4
    {
        get => _worker4;
        set
        {
            if (_worker4 != value)
            {
                _worker4 = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Worker4Name));
                OnPropertyChanged(nameof(Worker4Status));
            }
        }
    }

    /// <summary>
    /// Worker slot 5 ViewModel.
    /// </summary>
    private AiWorkerViewModel? _worker5;
    public AiWorkerViewModel? Worker5
    {
        get => _worker5;
        set
        {
            if (_worker5 != value)
            {
                _worker5 = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Worker5Name));
                OnPropertyChanged(nameof(Worker5Status));
            }
        }
    }

    /// <summary>
    /// Worker slot 6 ViewModel.
    /// </summary>
    private AiWorkerViewModel? _worker6;
    public AiWorkerViewModel? Worker6
    {
        get => _worker6;
        set
        {
            if (_worker6 != value)
            {
                _worker6 = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Worker6Name));
                OnPropertyChanged(nameof(Worker6Status));
            }
        }
    }

    /// <summary>
    /// Worker slot 7 ViewModel.
    /// </summary>
    private AiWorkerViewModel? _worker7;
    public AiWorkerViewModel? Worker7
    {
        get => _worker7;
        set
        {
            if (_worker7 != value)
            {
                _worker7 = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Worker7Name));
                OnPropertyChanged(nameof(Worker7Status));
            }
        }
    }

    /// <summary>
    /// Worker slot 8 ViewModel.
    /// </summary>
    private AiWorkerViewModel? _worker8;
    public AiWorkerViewModel? Worker8
    {
        get => _worker8;
        set
        {
            if (_worker8 != value)
            {
                _worker8 = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Worker8Name));
                OnPropertyChanged(nameof(Worker8Status));
            }
        }
    }

    /// <summary>
    /// Worker slot 9 ViewModel.
    /// </summary>
    private AiWorkerViewModel? _worker9;
    public AiWorkerViewModel? Worker9
    {
        get => _worker9;
        set
        {
            if (_worker9 != value)
            {
                _worker9 = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Worker9Name));
                OnPropertyChanged(nameof(Worker9Status));
            }
        }
    }

    /// <summary>
    /// Worker slot 10 ViewModel.
    /// </summary>
    private AiWorkerViewModel? _worker10;
    public AiWorkerViewModel? Worker10
    {
        get => _worker10;
        set
        {
            if (_worker10 != value)
            {
                _worker10 = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Worker10Name));
                OnPropertyChanged(nameof(Worker10Status));
            }
        }
    }

    /// <summary>
    /// Worker slot 11 ViewModel.
    /// </summary>
    private AiWorkerViewModel? _worker11;
    public AiWorkerViewModel? Worker11
    {
        get => _worker11;
        set
        {
            if (_worker11 != value)
            {
                _worker11 = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Worker11Name));
                OnPropertyChanged(nameof(Worker11Status));
            }
        }
    }

    /// <summary>
    /// Worker slot 12 ViewModel.
    /// </summary>
    private AiWorkerViewModel? _worker12;
    public AiWorkerViewModel? Worker12
    {
        get => _worker12;
        set
        {
            if (_worker12 != value)
            {
                _worker12 = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Worker12Name));
                OnPropertyChanged(nameof(Worker12Status));
            }
        }
    }

    public string Worker1Name => Worker1?.DisplayName ?? "Worker 1";
    public string Worker1Status => Worker1?.Status ?? "Idle";

    public string Worker2Name => Worker2?.DisplayName ?? "Worker 2";
    public string Worker2Status => Worker2?.Status ?? "Idle";

    public string Worker3Name => Worker3?.DisplayName ?? "Worker 3";
    public string Worker3Status => Worker3?.Status ?? "Idle";

    public string Worker4Name => Worker4?.DisplayName ?? "Worker 4";
    public string Worker4Status => Worker4?.Status ?? "Idle";

    public string Worker5Name => Worker5?.DisplayName ?? "Worker 5";
    public string Worker5Status => Worker5?.Status ?? "Idle";

    public string Worker6Name => Worker6?.DisplayName ?? "Worker 6";
    public string Worker6Status => Worker6?.Status ?? "Idle";

    public string Worker7Name => Worker7?.DisplayName ?? "Worker 7";
    public string Worker7Status => Worker7?.Status ?? "Idle";

    public string Worker8Name => Worker8?.DisplayName ?? "Worker 8";
    public string Worker8Status => Worker8?.Status ?? "Idle";

    public string Worker9Name => Worker9?.DisplayName ?? "Worker 9";
    public string Worker9Status => Worker9?.Status ?? "Idle";

    public string Worker10Name => Worker10?.DisplayName ?? "Worker 10";
    public string Worker10Status => Worker10?.Status ?? "Idle";

    public string Worker11Name => Worker11?.DisplayName ?? "Worker 11";
    public string Worker11Status => Worker11?.Status ?? "Idle";

    public string Worker12Name => Worker12?.DisplayName ?? "Worker 12";
    public string Worker12Status => Worker12?.Status ?? "Idle";

    /// <summary>
    /// Command to start monitoring.
    /// </summary>
    public ICommand StartMonitoringCommand { get; }

    /// <summary>
    /// Command to stop monitoring.
    /// </summary>
    public ICommand StopMonitoringCommand { get; }

    /// <summary>
    /// Command to refresh monitored workers.
    /// </summary>
    public ICommand RefreshWorkersCommand { get; }

    /// <summary>
    /// Initialize the live monitor by loading workers.
    /// </summary>
    public async Task InitializeAsync()
    {
        try
        {
            await LoadMonitoredWorkersAsync();
            await StartMonitoringAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initializing Live Monitor");
        }
    }

    /// <summary>
    /// Load the first 12 workers into monitoring slots.
    /// </summary>
    private async Task LoadMonitoredWorkersAsync()
    {
        try
        {
            var workers = await _workerService.GetAllWorkersAsync();
            var workerVms = workers.Select(w => new AiWorkerViewModel(w)).ToList();

            MonitoredWorkers.Clear();
            foreach (var worker in workerVms.Take(12))
            {
                MonitoredWorkers.Add(worker);
            }

            // Assign to slots
            Worker1 = MonitoredWorkers.ElementAtOrDefault(0);
            Worker2 = MonitoredWorkers.ElementAtOrDefault(1);
            Worker3 = MonitoredWorkers.ElementAtOrDefault(2);
            Worker4 = MonitoredWorkers.ElementAtOrDefault(3);
            Worker5 = MonitoredWorkers.ElementAtOrDefault(4);
            Worker6 = MonitoredWorkers.ElementAtOrDefault(5);
            Worker7 = MonitoredWorkers.ElementAtOrDefault(6);
            Worker8 = MonitoredWorkers.ElementAtOrDefault(7);
            Worker9 = MonitoredWorkers.ElementAtOrDefault(8);
            Worker10 = MonitoredWorkers.ElementAtOrDefault(9);
            Worker11 = MonitoredWorkers.ElementAtOrDefault(10);
            Worker12 = MonitoredWorkers.ElementAtOrDefault(11);

            // Add initial activity logs
            if (Worker1 != null)
                AddActivity(1, new WorkerActivityLog
                {
                    WorkerId = Worker1.Id,
                    ActivityType = "StatusChanged",
                    Description = $"Monitoring started for {Worker1.WorkerId}",
                    Timestamp = DateTime.Now
                });

            if (Worker2 != null)
                AddActivity(2, new WorkerActivityLog
                {
                    WorkerId = Worker2.Id,
                    ActivityType = "StatusChanged",
                    Description = $"Monitoring started for {Worker2.WorkerId}",
                    Timestamp = DateTime.Now
                });

            if (Worker3 != null)
                AddActivity(3, new WorkerActivityLog
                {
                    WorkerId = Worker3.Id,
                    ActivityType = "StatusChanged",
                    Description = $"Monitoring started for {Worker3.WorkerId}",
                    Timestamp = DateTime.Now
                });

            if (Worker4 != null)
                AddActivity(4, new WorkerActivityLog
                {
                    WorkerId = Worker4.Id,
                    ActivityType = "StatusChanged",
                    Description = $"Monitoring started for {Worker4.WorkerId}",
                    Timestamp = DateTime.Now
                });

            if (Worker5 != null)
                AddActivity(5, new WorkerActivityLog
                {
                    WorkerId = Worker5.Id,
                    ActivityType = "StatusChanged",
                    Description = $"Monitoring started for {Worker5.WorkerId}",
                    Timestamp = DateTime.Now
                });

            if (Worker6 != null)
                AddActivity(6, new WorkerActivityLog
                {
                    WorkerId = Worker6.Id,
                    ActivityType = "StatusChanged",
                    Description = $"Monitoring started for {Worker6.WorkerId}",
                    Timestamp = DateTime.Now
                });

            if (Worker7 != null)
                AddActivity(7, new WorkerActivityLog
                {
                    WorkerId = Worker7.Id,
                    ActivityType = "StatusChanged",
                    Description = $"Monitoring started for {Worker7.WorkerId}",
                    Timestamp = DateTime.Now
                });

            if (Worker8 != null)
                AddActivity(8, new WorkerActivityLog
                {
                    WorkerId = Worker8.Id,
                    ActivityType = "StatusChanged",
                    Description = $"Monitoring started for {Worker8.WorkerId}",
                    Timestamp = DateTime.Now
                });

            if (Worker9 != null)
                AddActivity(9, new WorkerActivityLog
                {
                    WorkerId = Worker9.Id,
                    ActivityType = "StatusChanged",
                    Description = $"Monitoring started for {Worker9.WorkerId}",
                    Timestamp = DateTime.Now
                });

            if (Worker10 != null)
                AddActivity(10, new WorkerActivityLog
                {
                    WorkerId = Worker10.Id,
                    ActivityType = "StatusChanged",
                    Description = $"Monitoring started for {Worker10.WorkerId}",
                    Timestamp = DateTime.Now
                });

            if (Worker11 != null)
                AddActivity(11, new WorkerActivityLog
                {
                    WorkerId = Worker11.Id,
                    ActivityType = "StatusChanged",
                    Description = $"Monitoring started for {Worker11.WorkerId}",
                    Timestamp = DateTime.Now
                });

            if (Worker12 != null)
                AddActivity(12, new WorkerActivityLog
                {
                    WorkerId = Worker12.Id,
                    ActivityType = "StatusChanged",
                    Description = $"Monitoring started for {Worker12.WorkerId}",
                    Timestamp = DateTime.Now
                });

            _logger.LogInformation("Loaded {Count} workers for monitoring", MonitoredWorkers.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading monitored workers");
        }
    }

    /// <summary>
    /// Start real-time monitoring of worker activities.
    /// </summary>
    private async Task StartMonitoringAsync()
    {
        if (_isMonitoring)
            return;

        _isMonitoring = true;

        // Start activity update timer (every 3 seconds)
        _activityUpdateTimer = new System.Timers.Timer(3000);
        _activityUpdateTimer.Elapsed += async (sender, e) => await UpdateWorkerActivitiesAsync();
        _activityUpdateTimer.AutoReset = true;
        _activityUpdateTimer.Start();

        _logger.LogInformation("Live monitoring started");

        // Initial activity check
        await UpdateWorkerActivitiesAsync();
    }

    /// <summary>
    /// Stop monitoring.
    /// </summary>
    private void StopMonitoring()
    {
        _isMonitoring = false;
        _activityUpdateTimer?.Stop();
        _logger.LogInformation("Live monitoring stopped");
    }

    /// <summary>
    /// Update worker activities by checking current states.
    /// </summary>
    private async Task UpdateWorkerActivitiesAsync()
    {
        try
        {
            // Reload worker data to get latest state
            var workers = await _workerService.GetAllWorkersAsync();

            // Update each monitored worker
            await UpdateWorkerSlot(1, Worker1, workers);
            await UpdateWorkerSlot(2, Worker2, workers);
            await UpdateWorkerSlot(3, Worker3, workers);
            await UpdateWorkerSlot(4, Worker4, workers);
            await UpdateWorkerSlot(5, Worker5, workers);
            await UpdateWorkerSlot(6, Worker6, workers);
            await UpdateWorkerSlot(7, Worker7, workers);
            await UpdateWorkerSlot(8, Worker8, workers);
            await UpdateWorkerSlot(9, Worker9, workers);
            await UpdateWorkerSlot(10, Worker10, workers);
            await UpdateWorkerSlot(11, Worker11, workers);
            await UpdateWorkerSlot(12, Worker12, workers);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating worker activities");
        }
    }

    /// <summary>
    /// Update a specific worker slot with latest data.
    /// </summary>
    private Task UpdateWorkerSlot(int slotNumber, AiWorkerViewModel? workerVm, IEnumerable<AiWorker> allWorkers)
    {
        if (workerVm == null)
            return Task.CompletedTask;

        var latestWorker = allWorkers.FirstOrDefault(w => w.Id == workerVm.Id);
        if (latestWorker == null)
            return Task.CompletedTask;

        // Check for status changes
        if (latestWorker.Status != workerVm.Status)
        {
            var oldStatus = workerVm.Status;
            workerVm.Status = latestWorker.Status;

            AddActivity(slotNumber, new WorkerActivityLog
            {
                WorkerId = workerVm.Id,
                ActivityType = "StatusChanged",
                Description = $"Status: {oldStatus} → {latestWorker.Status}",
                Timestamp = DateTime.Now
            });
        }

        // Check for energy changes
        if (latestWorker.EnergyLevel != workerVm.EnergyLevel)
        {
            var oldEnergy = workerVm.EnergyLevel;
            workerVm.EnergyLevel = latestWorker.EnergyLevel;

            if (latestWorker.EnergyLevel < 20)
            {
                AddActivity(slotNumber, new WorkerActivityLog
                {
                    WorkerId = workerVm.Id,
                    ActivityType = "EnergyLow",
                    Description = $"⚡ Energy: {oldEnergy}% → {latestWorker.EnergyLevel}% (Low!)",
                    Timestamp = DateTime.Now
                });
            }
        }

        // Check for task assignment changes
        if (latestWorker.AssignedTaskId != workerVm.AssignedTaskId)
        {
            if (latestWorker.AssignedTaskId.HasValue && workerVm.AssignedTaskId == null)
            {
                // New task assigned
                AddActivity(slotNumber, new WorkerActivityLog
                {
                    WorkerId = workerVm.Id,
                    ActivityType = "TaskAssigned",
                    Description = $"Task assigned: {latestWorker.AssignedTask?.Title ?? "Unknown Task"}",
                    Timestamp = DateTime.Now
                });
            }
            else if (!latestWorker.AssignedTaskId.HasValue && workerVm.AssignedTaskId.HasValue)
            {
                // Task completed
                AddActivity(slotNumber, new WorkerActivityLog
                {
                    WorkerId = workerVm.Id,
                    ActivityType = "TaskCompleted",
                    Description = "Task completed successfully!",
                    Timestamp = DateTime.Now
                });
            }

            workerVm.AssignedTaskId = latestWorker.AssignedTaskId;
        }

        // Check for rest period
        if (latestWorker.Status == "Resting" && !string.IsNullOrEmpty(workerVm.RestTimeRemaining))
        {
            if (workerVm.RestUntil != latestWorker.RestUntil)
            {
                AddActivity(slotNumber, new WorkerActivityLog
                {
                    WorkerId = workerVm.Id,
                    ActivityType = "RestStarted",
                    Description = $"Taking a rest break ({workerVm.RestTimeRemaining} remaining)",
                    Timestamp = DateTime.Now
                });

                workerVm.RestUntil = latestWorker.RestUntil;
            }
        }

        // Simulate conversation activity (if worker is in a conversation)
        if (latestWorker.Status == "Working" && latestWorker.AssignedTask != null)
        {
            // Periodically show simulated activity for working workers
            if (Random.Shared.Next(0, 3) == 0) // 33% chance per update
            {
                var activities = new[]
                {
                    "Processing task requirements...",
                    "Analyzing codebase patterns...",
                    "Generating solution approach...",
                    "Reviewing implementation options...",
                    "Optimizing performance strategy...",
                    "Writing documentation...",
                    "Running automated tests..."
                };

                AddActivity(slotNumber, new WorkerActivityLog
                {
                    WorkerId = workerVm.Id,
                    ActivityType = "MessageSent",
                    Description = activities[Random.Shared.Next(activities.Length)],
                    Timestamp = DateTime.Now
                });
            }
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// Add an activity log to the specified worker slot.
    /// </summary>
    private void AddActivity(int slotNumber, WorkerActivityLog activity)
    {
        System.Windows.Application.Current?.Dispatcher.Invoke(() =>
        {
            var collection = slotNumber switch
            {
                1 => Worker1Activities,
                2 => Worker2Activities,
                3 => Worker3Activities,
                4 => Worker4Activities,
                5 => Worker5Activities,
                6 => Worker6Activities,
                7 => Worker7Activities,
                8 => Worker8Activities,
                9 => Worker9Activities,
                10 => Worker10Activities,
                11 => Worker11Activities,
                12 => Worker12Activities,
                _ => null
            };

            if (collection != null)
            {
                collection.Add(activity);

                // Keep only last 50 activities per worker
                while (collection.Count > 50)
                {
                    collection.RemoveAt(0);
                }
            }
        });
    }

    /// <summary>
    /// Log a conversation message to the appropriate worker's activity stream.
    /// </summary>
    public void LogConversationMessage(int workerId, string message, bool isSent)
    {
        var slotNumber = GetWorkerSlotNumber(workerId);
        if (slotNumber == 0)
            return;

        AddActivity(slotNumber, new WorkerActivityLog
        {
            WorkerId = workerId,
            ActivityType = isSent ? "MessageSent" : "MessageReceived",
            Description = message.Length > 100 ? message.Substring(0, 100) + "..." : message,
            Timestamp = DateTime.Now,
            Details = message
        });
    }

    /// <summary>
    /// Get the slot number for a worker ID (1-4, or 0 if not monitored).
    /// </summary>
    private int GetWorkerSlotNumber(int workerId)
    {
        if (Worker1?.Id == workerId) return 1;
        if (Worker2?.Id == workerId) return 2;
        if (Worker3?.Id == workerId) return 3;
        if (Worker4?.Id == workerId) return 4;
        if (Worker5?.Id == workerId) return 5;
        if (Worker6?.Id == workerId) return 6;
        if (Worker7?.Id == workerId) return 7;
        if (Worker8?.Id == workerId) return 8;
        if (Worker9?.Id == workerId) return 9;
        if (Worker10?.Id == workerId) return 10;
        if (Worker11?.Id == workerId) return 11;
        if (Worker12?.Id == workerId) return 12;
        return 0;
    }

    /// <summary>
    /// Cleanup resources.
    /// </summary>
    public void Dispose()
    {
        StopMonitoring();
        _activityUpdateTimer?.Dispose();
    }
}
