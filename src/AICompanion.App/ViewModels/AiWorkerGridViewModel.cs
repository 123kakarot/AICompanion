using System.Collections.ObjectModel;
using System.Windows.Input;
using AICompanion.App.Core;
using AICompanion.App.Models;
using AICompanion.App.Models.Dtos;
using AICompanion.App.Services.Interfaces;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.ViewModels;

/// <summary>
/// ViewModel for managing the AI worker grid display.
/// </summary>
public partial class AiWorkerGridViewModel : ViewModelBase
{
    private readonly IAiWorkerService _workerService;
    private readonly ITaskService _taskService;
    private readonly IAiConversationEngine _conversationEngine;
    private readonly ILogger<AiWorkerGridViewModel> _logger;
    private AiWorkerViewModel? _selectedWorker;
    private System.Timers.Timer? _energyUpdateTimer;
    private System.Timers.Timer? _restCheckTimer;
    private System.Timers.Timer? _uiUpdateTimer;

    public AiWorkerGridViewModel(
        IAiWorkerService workerService,
        ITaskService taskService,
        IAiConversationEngine conversationEngine,
        ILogger<AiWorkerGridViewModel> logger)
    {
        _workerService = workerService;
        _taskService = taskService;
        _conversationEngine = conversationEngine;
        _logger = logger;

        Workers = new ObservableCollection<AiWorkerViewModel>();
        AvailableTasks = new ObservableCollection<TaskItemViewModel>();

        // Commands
        RefreshCommand = new AsyncRelayCommand(RefreshWorkersAsync);
        SelectWorkerCommand = new RelayCommand<AiWorkerViewModel>(SelectWorker);
        StartRestCommand = new AsyncRelayCommand<AiWorkerViewModel>(StartRestAsync);
        ForceRestoreEnergyCommand = new AsyncRelayCommand<AiWorkerViewModel>(ForceRestoreEnergyAsync);
        AssignTaskCommand = new AsyncRelayCommand<TaskItemViewModel>(AssignTaskToSelectedWorkerAsync);
        RefreshTasksCommand = new AsyncRelayCommand(LoadAvailableTasksAsync);
        StartAiConversationCommand = new AsyncRelayCommand(StartAiConversationAsync);
        ViewConversationHistoryCommand = new RelayCommand(ViewConversationHistory);
        StartTeamDiscussionCommand = new AsyncRelayCommand(StartTeamDiscussionAsync);
        CancelTaskCommand = new AsyncRelayCommand<TaskItemViewModel>(CancelTaskAsync);
        PauseTaskCommand = new AsyncRelayCommand<TaskItemViewModel>(PauseTaskAsync);
        MoveTaskDownCommand = new AsyncRelayCommand<TaskItemViewModel>(MoveTaskDownAsync);
        TransferTaskCommand = new AsyncRelayCommand<TaskItemViewModel>(TransferTaskAsync);
        StopCurrentTaskCommand = new AsyncRelayCommand(StopCurrentTaskAsync);
        DeselectWorkerCommand = new RelayCommand(DeselectWorker);

        // Start timers for energy updates and rest checks
        StartTimers();
    }

    /// <summary>
    /// Collection of all AI workers.
    /// </summary>
    public ObservableCollection<AiWorkerViewModel> Workers { get; }

    /// <summary>
    /// Collection of available tasks that can be assigned.
    /// </summary>
    public ObservableCollection<TaskItemViewModel> AvailableTasks { get; }

    /// <summary>
    /// Collection of tasks in the selected worker's queue.
    /// </summary>
    public ObservableCollection<TaskItemViewModel> SelectedWorkerTaskQueue { get; } = new();

    /// <summary>
    /// Currently executing task for the selected worker.
    /// </summary>
    private TaskItemViewModel? _currentTask;
    public TaskItemViewModel? CurrentTask
    {
        get => _currentTask;
        set
        {
            if (_currentTask != value)
            {
                _currentTask = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Number of queued tasks for the selected worker.
    /// </summary>
    private int _queuedTaskCount;
    public int QueuedTaskCount
    {
        get => _queuedTaskCount;
        set
        {
            if (_queuedTaskCount != value)
            {
                _queuedTaskCount = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Currently selected AI worker.
    /// </summary>
    public AiWorkerViewModel? SelectedWorker
    {
        get => _selectedWorker;
        set
        {
            if (_selectedWorker != value)
            {
                _selectedWorker = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasSelectedWorker));

                // Load tasks when worker is selected
                if (value != null)
                {
                    _ = LoadAvailableTasksAsync();
                    _ = LoadWorkerTaskQueueAsync();
                }
            }
        }
    }

    /// <summary>
    /// True if a worker is selected.
    /// </summary>
    public bool HasSelectedWorker => SelectedWorker != null;

    /// <summary>
    /// Command to refresh worker list from database.
    /// </summary>
    public ICommand RefreshCommand { get; }

    /// <summary>
    /// Command to select a worker.
    /// </summary>
    public ICommand SelectWorkerCommand { get; }

    /// <summary>
    /// Command to manually start rest for a worker.
    /// </summary>
    public ICommand StartRestCommand { get; }

    /// <summary>
    /// Command to force restore full energy for a worker.
    /// </summary>
    public ICommand ForceRestoreEnergyCommand { get; }

    /// <summary>
    /// Command to assign a task to the selected worker.
    /// </summary>
    public ICommand AssignTaskCommand { get; }

    /// <summary>
    /// Command to refresh available tasks list.
    /// </summary>
    public ICommand RefreshTasksCommand { get; }

    /// <summary>
    /// Command to start an AI-to-AI conversation demo.
    /// </summary>
    public ICommand StartAiConversationCommand { get; }

    /// <summary>
    /// Command to view conversation history.
    /// </summary>
    public ICommand ViewConversationHistoryCommand { get; }

    /// <summary>
    /// Command to start a team discussion with multiple AI workers.
    /// </summary>
    public ICommand StartTeamDiscussionCommand { get; }

    /// <summary>
    /// Command to cancel a queued task.
    /// </summary>
    public ICommand CancelTaskCommand { get; }

    /// <summary>
    /// Command to pause a task.
    /// </summary>
    public ICommand PauseTaskCommand { get; }

    /// <summary>
    /// Command to move a task down in the queue (to next position).
    /// </summary>
    public ICommand MoveTaskDownCommand { get; }

    /// <summary>
    /// Command to transfer a task to another worker.
    /// </summary>
    public ICommand TransferTaskCommand { get; }

    /// <summary>
    /// Command to stop the currently executing task.
    /// </summary>
    public ICommand StopCurrentTaskCommand { get; }

    /// <summary>
    /// Command to deselect the current worker and hide detail panel.
    /// </summary>
    public ICommand DeselectWorkerCommand { get; }

    /// <summary>
    /// Load all workers from database.
    /// </summary>
    public async Task LoadWorkersAsync()
    {
        try
        {
            var workers = await _workerService.GetAllWorkersAsync();

            Workers.Clear();
            foreach (var worker in workers)
            {
                Workers.Add(new AiWorkerViewModel(worker));
            }

            _logger.LogInformation("Loaded {Count} AI workers", Workers.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading AI workers");
        }
    }

    /// <summary>
    /// Refresh worker list from database.
    /// </summary>
    private async Task RefreshWorkersAsync()
    {
        await LoadWorkersAsync();
    }

    /// <summary>
    /// Select a worker.
    /// </summary>
    private void SelectWorker(AiWorkerViewModel? worker)
    {
        SelectedWorker = worker;
        _logger.LogInformation("Selected worker: {WorkerId}", worker?.WorkerId ?? "None");
    }

    /// <summary>
    /// Start rest period for a worker.
    /// </summary>
    private async Task StartRestAsync(AiWorkerViewModel? worker)
    {
        if (worker == null)
            return;

        try
        {
            var success = await _workerService.StartRestAsync(worker.Id, TimeSpan.FromMinutes(30));
            if (success)
            {
                worker.StartRest(TimeSpan.FromMinutes(30));
                _logger.LogInformation("Started rest for worker {WorkerId}", worker.WorkerId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting rest for worker {WorkerId}", worker.WorkerId);
        }
    }

    /// <summary>
    /// Force restore full energy for a worker (for testing/admin).
    /// </summary>
    private async Task ForceRestoreEnergyAsync(AiWorkerViewModel? worker)
    {
        if (worker == null)
            return;

        try
        {
            var success = await _workerService.UpdateEnergyAsync(worker.Id, 100);
            if (success)
            {
                worker.EnergyLevel = 100;
                _logger.LogInformation("Force restored energy for worker {WorkerId}", worker.WorkerId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error restoring energy for worker {WorkerId}", worker.WorkerId);
        }
    }

    /// <summary>
    /// Get available workers with sufficient energy.
    /// </summary>
    public IEnumerable<AiWorkerViewModel> GetAvailableWorkers()
    {
        return Workers.Where(w => w.IsAvailable && w.EnergyLevel > 20);
    }

    /// <summary>
    /// Get workers by model name.
    /// </summary>
    public IEnumerable<AiWorkerViewModel> GetWorkersByModel(string modelName)
    {
        return Workers.Where(w => w.ModelName.Contains(modelName, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Load available tasks from database.
    /// </summary>
    private async Task LoadAvailableTasksAsync()
    {
        try
        {
            // Get all non-deleted tasks
            var filter = new TaskFilter(Status: null, IncludeDeleted: false);
            var tasks = await _taskService.GetTasksAsync(filter);

            AvailableTasks.Clear();
            foreach (var task in tasks)
            {
                // Show tasks that can be assigned (exclude only Completed and Cancelled)
                if (task.Status != Models.Enums.TaskItemStatus.Completed &&
                    task.Status != Models.Enums.TaskItemStatus.Cancelled)
                {
                    AvailableTasks.Add(new TaskItemViewModel(task));
                }
            }

            _logger.LogInformation("Loaded {Count} available tasks", AvailableTasks.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading available tasks");
        }
    }

    /// <summary>
    /// Load task queue for the selected worker.
    /// </summary>
    private async Task LoadWorkerTaskQueueAsync()
    {
        if (SelectedWorker == null)
            return;

        try
        {
            // Get all queued tasks for the worker
            var queuedTasks = await _workerService.GetWorkerTaskQueueAsync(SelectedWorker.Id);

            // Get current executing task
            var currentTask = await _workerService.GetCurrentTaskAsync(SelectedWorker.Id);

            // Update CurrentTask
            CurrentTask = currentTask != null ? new TaskItemViewModel(currentTask) : null;

            // Update queue (excluding current task)
            SelectedWorkerTaskQueue.Clear();
            foreach (var task in queuedTasks.Where(t => t.Status == Models.Enums.TaskItemStatus.Pending))
            {
                SelectedWorkerTaskQueue.Add(new TaskItemViewModel(task));
            }

            // Update count
            QueuedTaskCount = SelectedWorkerTaskQueue.Count;

            _logger.LogInformation("Loaded {Count} queued tasks for worker {WorkerId}",
                QueuedTaskCount, SelectedWorker.WorkerId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading worker task queue");
        }
    }

    /// <summary>
    /// Cancel a queued task.
    /// </summary>
    private async Task CancelTaskAsync(TaskItemViewModel? taskVm)
    {
        if (taskVm == null || SelectedWorker == null)
            return;

        try
        {
            var result = System.Windows.MessageBox.Show(
                $"Cancel task '{taskVm.Title}'?\n\nThis will remove it from the queue.",
                "Confirm Cancellation",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Question);

            if (result == System.Windows.MessageBoxResult.Yes)
            {
                var success = await _workerService.CancelTaskAsync(
                    taskId: taskVm.Id,
                    reason: "Cancelled by user",
                    cancelExecution: false);

                if (success)
                {
                    _logger.LogInformation("Cancelled task {TaskId}", taskVm.Id);

                    // Reload queue to show updated positions
                    await LoadWorkerTaskQueueAsync();
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling task {TaskId}", taskVm.Id);
            System.Windows.MessageBox.Show(
                $"Error cancelling task: {ex.Message}",
                "Error",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Pause a task.
    /// </summary>
    private async Task PauseTaskAsync(TaskItemViewModel? taskVm)
    {
        if (taskVm == null || SelectedWorker == null)
            return;

        try
        {
            var success = await _workerService.PauseTaskAsync(taskVm.Id);
            if (success)
            {
                _logger.LogInformation("Paused task {TaskId}", taskVm.Id);
                await LoadWorkerTaskQueueAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error pausing task {TaskId}", taskVm.Id);
            System.Windows.MessageBox.Show(
                $"Error pausing task: {ex.Message}",
                "Error",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Move a task down in the queue (to next position).
    /// </summary>
    private async Task MoveTaskDownAsync(TaskItemViewModel? taskVm)
    {
        if (taskVm == null || SelectedWorker == null || !taskVm.QueuePosition.HasValue)
            return;

        try
        {
            var newPosition = taskVm.QueuePosition.Value + 1;
            var success = await _workerService.MoveTaskInQueueAsync(taskVm.Id, newPosition);
            if (success)
            {
                _logger.LogInformation("Moved task {TaskId} to position {Position}", taskVm.Id, newPosition);
                await LoadWorkerTaskQueueAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error moving task {TaskId}", taskVm.Id);
            System.Windows.MessageBox.Show(
                $"Error moving task: {ex.Message}",
                "Error",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Transfer a task to another worker.
    /// </summary>
    private async Task TransferTaskAsync(TaskItemViewModel? taskVm)
    {
        if (taskVm == null)
            return;

        try
        {
            // Get all available workers except the current one
            var workers = await _workerService.GetAllWorkersAsync();
            var availableWorkers = workers
                .Where(w => w.Id != SelectedWorker?.Id)
                .Select(w => new { w.Id, w.WorkerId, w.Name, w.TeamName })
                .ToList();

            if (!availableWorkers.Any())
            {
                System.Windows.MessageBox.Show(
                    "No other workers available for transfer.",
                    "Transfer Task",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Information);
                return;
            }

            // Create a simple selection dialog
            var dialog = new System.Windows.Window
            {
                Title = "Transfer Task",
                Width = 400,
                Height = 300,
                WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner,
                Owner = System.Windows.Application.Current.MainWindow,
                Content = new System.Windows.Controls.StackPanel
                {
                    Margin = new System.Windows.Thickness(20),
                    Children =
                    {
                        new System.Windows.Controls.TextBlock
                        {
                            Text = $"Transfer '{taskVm.Title}' to:",
                            FontWeight = System.Windows.FontWeights.Bold,
                            Margin = new System.Windows.Thickness(0, 0, 0, 10)
                        },
                        new System.Windows.Controls.ListBox
                        {
                            Name = "WorkerList",
                            ItemsSource = availableWorkers,
                            DisplayMemberPath = "WorkerId",
                            Height = 150,
                            Margin = new System.Windows.Thickness(0, 0, 0, 10)
                        },
                        new System.Windows.Controls.StackPanel
                        {
                            Orientation = System.Windows.Controls.Orientation.Horizontal,
                            HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
                            Children =
                            {
                                new System.Windows.Controls.Button
                                {
                                    Content = "Cancel",
                                    Width = 80,
                                    Margin = new System.Windows.Thickness(0, 0, 10, 0),
                                    IsCancel = true
                                },
                                new System.Windows.Controls.Button
                                {
                                    Content = "Transfer",
                                    Width = 80,
                                    IsDefault = true
                                }
                            }
                        }
                    }
                }
            };

            var transferButton = ((System.Windows.Controls.StackPanel)((System.Windows.Controls.StackPanel)dialog.Content).Children[2]).Children[1] as System.Windows.Controls.Button;
            var workerList = ((System.Windows.Controls.StackPanel)dialog.Content).Children[1] as System.Windows.Controls.ListBox;

            if (transferButton != null && workerList != null)
            {
                transferButton.Click += async (s, e) =>
                {
                    if (workerList.SelectedItem != null)
                    {
                        var selectedWorker = workerList.SelectedItem;
                        var targetWorkerId = (int)selectedWorker.GetType().GetProperty("Id")!.GetValue(selectedWorker)!;

                        var success = await _workerService.TransferTaskToWorkerAsync(taskVm.Id, targetWorkerId);
                        if (success)
                        {
                            _logger.LogInformation("Transferred task {TaskId} to worker {WorkerId}", taskVm.Id, targetWorkerId);
                            await LoadWorkerTaskQueueAsync();
                            dialog.DialogResult = true;
                            dialog.Close();
                        }
                    }
                };
            }

            dialog.ShowDialog();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error transferring task {TaskId}", taskVm.Id);
            System.Windows.MessageBox.Show(
                $"Error transferring task: {ex.Message}",
                "Error",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Stop the currently executing task.
    /// </summary>
    private async Task StopCurrentTaskAsync()
    {
        if (CurrentTask == null || SelectedWorker == null)
            return;

        try
        {
            var result = System.Windows.MessageBox.Show(
                $"Stop currently executing task '{CurrentTask.Title}'?\n\nThis will cancel the task and allow the next queued task to start.",
                "Stop Task",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Warning);

            if (result == System.Windows.MessageBoxResult.Yes)
            {
                var success = await _workerService.CancelTaskAsync(
                    taskId: CurrentTask.Id,
                    reason: "Stopped by user",
                    cancelExecution: true);

                if (success)
                {
                    _logger.LogInformation("Stopped currently executing task {TaskId}", CurrentTask.Id);

                    // Reload current task and queue
                    await LoadWorkerTaskQueueAsync();
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error stopping current task {TaskId}", CurrentTask.Id);
            System.Windows.MessageBox.Show(
                $"Error stopping task: {ex.Message}",
                "Error",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Deselect the current worker and hide the detail panel.
    /// </summary>
    private void DeselectWorker()
    {
        SelectedWorker = null;
        CurrentTask = null;
        SelectedWorkerTaskQueue.Clear();
        AvailableTasks.Clear();
        QueuedTaskCount = 0;
        _logger.LogInformation("Worker deselected");
    }

    /// <summary>
    /// Assign a task to the selected worker (enqueue to task queue).
    /// </summary>
    private async Task AssignTaskToSelectedWorkerAsync(TaskItemViewModel? taskVm)
    {
        if (SelectedWorker == null || taskVm == null)
            return;

        try
        {
            // Use EnqueueTaskAsync instead of AssignTaskAsync to support multi-task queue
            var success = await _workerService.EnqueueTaskAsync(SelectedWorker.Id, taskVm.Id);
            if (success)
            {
                SelectedWorker.TasksAssigned++;

                // Remove assigned task from available list
                AvailableTasks.Remove(taskVm);

                // Reload worker's task queue to show the newly added task
                await LoadWorkerTaskQueueAsync();

                _logger.LogInformation("Enqueued task {TaskId} to worker {WorkerId}", taskVm.Id, SelectedWorker.WorkerId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error enqueueing task to worker {WorkerId}", SelectedWorker.WorkerId);
        }
    }

    /// <summary>
    /// Assign a task to the selected worker (overload for task ID - enqueue to queue).
    /// </summary>
    public async Task<bool> AssignTaskToSelectedWorkerAsync(int taskId)
    {
        if (SelectedWorker == null)
            return false;

        try
        {
            // Use EnqueueTaskAsync instead of AssignTaskAsync to support multi-task queue
            var success = await _workerService.EnqueueTaskAsync(SelectedWorker.Id, taskId);
            if (success)
            {
                SelectedWorker.TasksAssigned++;

                // Reload worker's task queue to show the newly added task
                await LoadWorkerTaskQueueAsync();

                _logger.LogInformation("Enqueued task {TaskId} to worker {WorkerId}", taskId, SelectedWorker.WorkerId);
            }
            return success;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error enqueueing task to worker {WorkerId}", SelectedWorker.WorkerId);
            return false;
        }
    }

    /// <summary>
    /// Mark task as completed for a worker.
    /// </summary>
    public async Task<bool> CompleteTaskForWorkerAsync(int workerId, int taskId)
    {
        try
        {
            var success = await _workerService.CompleteTaskAsync(workerId, taskId);
            if (success)
            {
                var workerVm = Workers.FirstOrDefault(w => w.Id == workerId);
                if (workerVm != null)
                {
                    workerVm.TasksCompleted++;
                    workerVm.AssignedTaskId = null;
                    workerVm.Status = "Available";
                    workerVm.RestoreEnergy(10); // Restore some energy
                    _logger.LogInformation("Worker {WorkerId} completed task {TaskId}", workerVm.WorkerId, taskId);
                }
            }
            return success;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error completing task for worker {WorkerId}", workerId);
            return false;
        }
    }

    /// <summary>
    /// Start background timers for energy simulation and rest checks.
    /// </summary>
    private void StartTimers()
    {
        // Energy update timer - simulate energy consumption every 10 seconds
        _energyUpdateTimer = new System.Timers.Timer(10000); // 10 seconds
        _energyUpdateTimer.Elapsed += async (sender, e) => await UpdateWorkingWorkersEnergyAsync();
        _energyUpdateTimer.AutoReset = true;
        _energyUpdateTimer.Start();

        // Rest check timer - check resting workers every 5 seconds
        _restCheckTimer = new System.Timers.Timer(5000); // 5 seconds
        _restCheckTimer.Elapsed += async (sender, e) => await CheckRestingWorkersAsync();
        _restCheckTimer.AutoReset = true;
        _restCheckTimer.Start();

        // UI update timer - update countdown every 1 second for real-time display
        _uiUpdateTimer = new System.Timers.Timer(1000); // 1 second
        _uiUpdateTimer.Elapsed += (sender, e) => UpdateRestCountdowns();
        _uiUpdateTimer.AutoReset = true;
        _uiUpdateTimer.Start();

        _logger.LogInformation("Started AI worker timers");
    }

    /// <summary>
    /// Update energy for working workers.
    /// </summary>
    private async Task UpdateWorkingWorkersEnergyAsync()
    {
        try
        {
            var workingWorkers = Workers.Where(w => w.IsWorking).ToList();
            foreach (var worker in workingWorkers)
            {
                // Consume 1% energy every 10 seconds when working
                await _workerService.ConsumeEnergyAsync(worker.Id, 1);
                worker.ConsumeEnergy(1);

                // Auto-rest if energy too low
                if (worker.EnergyLevel < 20 && worker.Status == "Working")
                {
                    await _workerService.StartRestAsync(worker.Id, TimeSpan.FromMinutes(30));
                    worker.StartRest(TimeSpan.FromMinutes(30));
                    _logger.LogWarning("Worker {WorkerId} auto-resting due to low energy", worker.WorkerId);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating worker energy");
        }
    }

    /// <summary>
    /// Check and end rest for workers whose rest period has completed.
    /// </summary>
    private async Task CheckRestingWorkersAsync()
    {
        try
        {
            var completedRests = await _workerService.ProcessRestingWorkersAsync();
            foreach (var worker in completedRests)
            {
                var workerVm = Workers.FirstOrDefault(w => w.Id == worker.Id);
                if (workerVm != null)
                {
                    workerVm.EndRest();
                    _logger.LogInformation("Worker {WorkerId} rest completed", workerVm.WorkerId);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking resting workers");
        }
    }

    /// <summary>
    /// Update rest countdowns for all resting workers (runs every second).
    /// </summary>
    private void UpdateRestCountdowns()
    {
        try
        {
            var restingWorkers = Workers.Where(w => w.IsResting).ToList();
            foreach (var worker in restingWorkers)
            {
                // Trigger property change to update UI countdown in real-time
                worker.RefreshRestTimeDisplay();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating rest countdowns");
        }
    }

    /// <summary>
    /// Stop all timers.
    /// </summary>
    public void StopTimers()
    {
        _energyUpdateTimer?.Stop();
        _energyUpdateTimer?.Dispose();
        _restCheckTimer?.Stop();
        _restCheckTimer?.Dispose();
        _uiUpdateTimer?.Stop();
        _uiUpdateTimer?.Dispose();
        _logger.LogInformation("Stopped AI worker timers");
    }

    /// <summary>
    /// Initialize grid with seed data if empty.
    /// </summary>
    public async Task InitializeAsync()
    {
        try
        {
            // Seed default workers if database is empty
            await _workerService.SeedDefaultWorkersAsync();

            // Load workers into grid
            await LoadWorkersAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initializing AI worker grid");
        }
    }

    /// <summary>
    /// Start a demo AI-to-AI conversation.
    /// </summary>
    private async Task StartAiConversationAsync()
    {
        try
        {
            // Get two AI workers from different teams for an interesting conversation
            var workers = Workers.Where(w => w.IsAvailable).ToList();

            if (workers.Count < 2)
            {
                System.Windows.MessageBox.Show(
                    "Need at least 2 available AI workers to start a conversation.",
                    "Not Enough Workers",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Information);
                return;
            }

            // Select workers: prefer one from Backend team and one from Full-Stack team
            var worker1 = workers.FirstOrDefault(w => w.TeamName == "Backend Development")
                ?? workers[0];

            var worker2 = workers.FirstOrDefault(w => w.TeamName == "Full-Stack Development" && w.Id != worker1.Id)
                ?? workers.FirstOrDefault(w => w.Id != worker1.Id)
                ?? workers[1];

            _logger.LogInformation("Starting AI conversation: {Worker1} -> {Worker2}",
                worker1.WorkerId, worker2.WorkerId);

            // Start conversation with auto-continue (6 total turns)
            var conversation = await _conversationEngine.StartConversationAsync(
                initiatorWorkerId: worker1.Id,
                recipientWorkerId: worker2.Id,
                topic: "Optimizing database queries for high-traffic applications",
                initialMessage: "Hey! I've been working on optimizing our database queries for the new high-traffic feature. Do you have any experience with query optimization strategies?",
                taskId: null,
                maxTurns: 6  // AI workers will chat for 6 turns automatically
            );

            _logger.LogInformation("Conversation created with ID: {ConversationId}", conversation.Id);

            // Open conversation window
            var window = new Views.AiConversationWindow(conversation.Id);
            window.Show();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting AI conversation");
            System.Windows.MessageBox.Show(
                $"Error starting conversation: {ex.Message}",
                "Error",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// View conversation history between AI workers.
    /// </summary>
    private void ViewConversationHistory()
    {
        try
        {
            _logger.LogInformation("Opening conversation history window");

            var window = new Views.ConversationHistoryWindow();
            window.Show();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error opening conversation history");
            System.Windows.MessageBox.Show(
                $"Error opening conversation history: {ex.Message}",
                "Error",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Start a team discussion with multiple AI workers from the same team.
    /// </summary>
    private async Task StartTeamDiscussionAsync()
    {
        try
        {
            _logger.LogInformation("Starting team discussion");

            // Get available workers grouped by team
            var availableWorkers = Workers
                .Where(w => w.Status == "Available" && !string.IsNullOrEmpty(w.TeamName))
                .ToList();

            if (availableWorkers.Count < 2)
            {
                System.Windows.MessageBox.Show(
                    "Need at least 2 available AI workers in the same team to start a team discussion.",
                    "Not Enough Workers",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Warning);
                return;
            }

            // Group by team and show available teams
            var teams = availableWorkers
                .GroupBy(w => w.TeamName)
                .Where(g => g.Count() >= 2 && !string.IsNullOrEmpty(g.Key))
                .Select(g => g.Key!)
                .ToList();

            if (!teams.Any())
            {
                System.Windows.MessageBox.Show(
                    "Need at least 2 available AI workers in the same team to start a team discussion.",
                    "Not Enough Team Members",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Warning);
                return;
            }

            // For simplicity, use the first team with 2+ members
            var selectedTeam = teams.First();
            var teamMembers = availableWorkers
                .Where(w => w.TeamName == selectedTeam)
                .ToList();

            // Select first available worker as initiator
            var initiator = teamMembers.First();

            // Start team discussion
            var topic = "Team Collaboration on Project Architecture";
            var initialMessage = $"Hello team! I'd like to discuss our approach to the current project. What are your thoughts on our architecture decisions?";

            _logger.LogInformation("Starting team discussion for team {TeamName} with initiator {WorkerId}",
                selectedTeam, initiator.WorkerId);

            var conversation = await _conversationEngine.StartTeamDiscussionAsync(
                initiatorWorkerId: initiator.Id,
                teamName: selectedTeam,
                topic: topic,
                initialMessage: initialMessage,
                taskId: null);

            _logger.LogInformation("Team discussion created with ID: {ConversationId}", conversation.Id);

            // Open conversation window
            var window = new Views.AiConversationWindow(conversation.Id);
            window.Show();

            System.Windows.MessageBox.Show(
                $"Started team discussion for {selectedTeam}!\n\nParticipants: {string.Join(", ", teamMembers.Select(w => w.WorkerId))}\n\nThe conversation window will show AI workers chatting in real-time.",
                "Team Discussion Started",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting team discussion");
            System.Windows.MessageBox.Show(
                $"Error starting team discussion: {ex.Message}",
                "Error",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Error);
        }
    }
}
