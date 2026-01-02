using System.Collections.ObjectModel;
using AICompanion.App.Core;
using AICompanion.App.Models;
using AICompanion.App.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.ViewModels;

/// <summary>
/// ViewModel for detailed real-time monitoring of a single AI worker.
/// </summary>
public class WorkerDetailedMonitorViewModel : ViewModelBase
{
    private readonly IAiWorkerService _workerService;
    private readonly ILogger<WorkerDetailedMonitorViewModel> _logger;
    private readonly int _workerId;
    private System.Timers.Timer? _updateTimer;
    private readonly DateTime _startTime;

    public WorkerDetailedMonitorViewModel(
        int workerId,
        IAiWorkerService workerService,
        ILogger<WorkerDetailedMonitorViewModel> logger)
    {
        _workerId = workerId;
        _workerService = workerService;
        _logger = logger;
        _startTime = DateTime.Now;

        OutputLines = new ObservableCollection<WorkerOutputLine>();

        _ = InitializeAsync();
    }

    /// <summary>
    /// The AI worker being monitored.
    /// </summary>
    private AiWorkerViewModel? _worker;
    public AiWorkerViewModel? Worker
    {
        get => _worker;
        set
        {
            if (_worker != value)
            {
                _worker = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(WindowTitle));
                OnPropertyChanged(nameof(CurrentTaskInfo));
            }
        }
    }

    /// <summary>
    /// Collection of output lines displayed in the terminal.
    /// </summary>
    public ObservableCollection<WorkerOutputLine> OutputLines { get; }

    /// <summary>
    /// Window title showing worker name.
    /// </summary>
    public string WindowTitle => Worker != null
        ? $"Live Monitor - {Worker.DisplayName}"
        : "Worker Monitor";

    /// <summary>
    /// Current task information.
    /// </summary>
    public string CurrentTaskInfo => Worker?.AssignedTaskTitle ?? "No active task";

    /// <summary>
    /// Total activity count today.
    /// </summary>
    private int _activityCount;
    public int ActivityCount
    {
        get => _activityCount;
        set
        {
            if (_activityCount != value)
            {
                _activityCount = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Monitor uptime display.
    /// </summary>
    public string Uptime
    {
        get
        {
            var elapsed = DateTime.Now - _startTime;
            if (elapsed.TotalHours >= 1)
                return $"{(int)elapsed.TotalHours}h {elapsed.Minutes}m";
            return $"{elapsed.Minutes}m {elapsed.Seconds}s";
        }
    }

    /// <summary>
    /// Initialize the monitor.
    /// </summary>
    private async Task InitializeAsync()
    {
        try
        {
            // Load worker data
            var workers = await _workerService.GetAllWorkersAsync();
            var worker = workers.FirstOrDefault(w => w.Id == _workerId);

            if (worker != null)
            {
                Worker = new AiWorkerViewModel(worker);

                AddOutputLine("System", $"🚀 Monitoring started for {Worker.WorkerId}");
                AddOutputLine("System", $"Status: {Worker.Status} | Energy: {Worker.EnergyLevel}%");

                if (Worker.HasAssignedTask)
                {
                    AddOutputLine("Task", $"Current task: {Worker.AssignedTaskTitle}");
                }
                else
                {
                    AddOutputLine("Info", "Worker is idle, waiting for task assignment...");
                }
            }

            // Start real-time update timer (every 2 seconds for detailed view)
            _updateTimer = new System.Timers.Timer(2000);
            _updateTimer.Elapsed += async (sender, e) => await UpdateWorkerStateAsync();
            _updateTimer.AutoReset = true;
            _updateTimer.Start();

            _logger.LogInformation("Detailed monitor initialized for worker {WorkerId}", _workerId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initializing detailed monitor for worker {WorkerId}", _workerId);
            AddOutputLine("Error", $"Failed to initialize monitor: {ex.Message}");
        }
    }

    /// <summary>
    /// Update worker state and simulate real-time activity.
    /// </summary>
    private async Task UpdateWorkerStateAsync()
    {
        try
        {
            // Reload worker data
            var workers = await _workerService.GetAllWorkersAsync();
            var latestWorker = workers.FirstOrDefault(w => w.Id == _workerId);

            if (latestWorker == null || Worker == null)
                return;

            // Check for status changes
            if (latestWorker.Status != Worker.Status)
            {
                var oldStatus = Worker.Status;
                Worker.Status = latestWorker.Status;
                AddOutputLine("System", $"Status changed: {oldStatus} → {latestWorker.Status}");
            }

            // Check for energy changes
            if (latestWorker.EnergyLevel != Worker.EnergyLevel)
            {
                var oldEnergy = Worker.EnergyLevel;
                Worker.EnergyLevel = latestWorker.EnergyLevel;

                if (latestWorker.EnergyLevel < 20)
                {
                    AddOutputLine("Warning", $"⚡ Energy critical: {latestWorker.EnergyLevel}% (was {oldEnergy}%)");
                }
                else if (Math.Abs(latestWorker.EnergyLevel - oldEnergy) >= 5)
                {
                    AddOutputLine("Info", $"⚡ Energy: {oldEnergy}% → {latestWorker.EnergyLevel}%");
                }
            }

            // Check for task changes
            if (latestWorker.AssignedTaskId != Worker.AssignedTaskId)
            {
                if (latestWorker.AssignedTaskId.HasValue && Worker.AssignedTaskId == null)
                {
                    // New task assigned
                    Worker.AssignedTaskId = latestWorker.AssignedTaskId;
                    AddOutputLine("Task", $"📋 New task assigned: {latestWorker.AssignedTask?.Title ?? "Unknown"}");
                    AddOutputLine("Info", "Initializing task execution environment...");
                    ActivityCount++;
                }
                else if (!latestWorker.AssignedTaskId.HasValue && Worker.AssignedTaskId.HasValue)
                {
                    // Task completed
                    AddOutputLine("Success", $"✅ Task completed successfully!");
                    AddOutputLine("Info", $"Task performance: {Worker.CompletionRate:F1}% completion rate");
                    Worker.AssignedTaskId = latestWorker.AssignedTaskId;
                    ActivityCount++;
                }
            }

            // Simulate real-time work activity for active workers
            if (latestWorker.Status == "Working" && Random.Shared.Next(0, 2) == 0)
            {
                SimulateWorkActivity();
            }

            // Update uptime display
            OnPropertyChanged(nameof(Uptime));
            OnPropertyChanged(nameof(CurrentTaskInfo));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating worker state");
            AddOutputLine("Error", $"State update failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Simulate realistic work activity output.
    /// </summary>
    private void SimulateWorkActivity()
    {
        var activities = new[]
        {
            // Thinking/Analysis
            ("Thinking", "Analyzing task requirements and constraints..."),
            ("Thinking", "Evaluating solution approaches and trade-offs..."),
            ("Thinking", "Considering edge cases and error scenarios..."),

            // Code Activities
            ("Code", "Writing function: async Task ProcessDataAsync()"),
            ("Code", "Implementing business logic for validation..."),
            ("Code", "Refactoring code for better maintainability..."),
            ("Code", "Adding unit tests for new functionality..."),

            // Database
            ("Database", "Executing query: SELECT * FROM Users WHERE..."),
            ("Database", "Optimizing database indexes for performance..."),
            ("Database", "Running migration: AddNewColumn_20250101..."),

            // API Calls
            ("API", "Calling external API: GET /api/v1/data"),
            ("API", "Processing API response (200 OK, 1.2s)"),
            ("API", "Refreshing authentication token..."),

            // System
            ("System", "Loading configuration from appsettings.json..."),
            ("System", "Initializing dependency injection container..."),
            ("System", "Validating environment variables..."),

            // Progress
            ("Info", "Task progress: 25% complete"),
            ("Info", "Task progress: 50% complete"),
            ("Info", "Task progress: 75% complete"),
            ("Info", "Running final validation checks..."),

            // Success
            ("Success", "✓ All tests passed (12/12)"),
            ("Success", "✓ Build completed successfully (0 errors)"),
            ("Success", "✓ Code review checks passed"),
        };

        var (type, message) = activities[Random.Shared.Next(activities.Length)];
        AddOutputLine(type, message);
        ActivityCount++;
    }

    /// <summary>
    /// Add a new output line to the terminal.
    /// </summary>
    public void AddOutputLine(string type, string content)
    {
        System.Windows.Application.Current?.Dispatcher.Invoke(() =>
        {
            OutputLines.Add(new WorkerOutputLine
            {
                Timestamp = DateTime.Now.ToString("HH:mm:ss.fff"),
                Type = type,
                Content = content,
                CreatedAt = DateTime.Now
            });

            // Keep only last 500 lines
            while (OutputLines.Count > 500)
            {
                OutputLines.RemoveAt(0);
            }
        });
    }

    /// <summary>
    /// Log a message to the output terminal.
    /// </summary>
    public void LogMessage(string type, string message)
    {
        AddOutputLine(type, message);
    }

    /// <summary>
    /// Log code being written by the AI.
    /// </summary>
    public void LogCode(string code)
    {
        var lines = code.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        foreach (var line in lines)
        {
            AddOutputLine("Code", line.TrimEnd());
        }
    }

    /// <summary>
    /// Log an API call.
    /// </summary>
    public void LogApiCall(string method, string url, int statusCode, double durationMs)
    {
        AddOutputLine("API", $"{method} {url}");
        AddOutputLine("API", $"  ↳ Response: {statusCode} ({durationMs:F1}ms)");
    }

    /// <summary>
    /// Log a database query.
    /// </summary>
    public void LogDatabaseQuery(string query, double durationMs)
    {
        AddOutputLine("Database", query);
        AddOutputLine("Database", $"  ↳ Execution time: {durationMs:F1}ms");
    }

    /// <summary>
    /// Cleanup resources.
    /// </summary>
    public void Dispose()
    {
        _updateTimer?.Stop();
        _updateTimer?.Dispose();
    }
}
