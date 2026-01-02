using AICompanion.App.Data;
using AICompanion.App.Models;
using AICompanion.App.Services.Interfaces;
using AICompanion.App.Services.TaskExecutor;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Services;

/// <summary>
/// Service for managing AI workers, their status, energy levels, and task assignments.
/// </summary>
public class AiWorkerService : IAiWorkerService
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<AiWorkerService> _logger;

    public AiWorkerService(
        IDbContextFactory<AppDbContext> contextFactory,
        IServiceProvider serviceProvider,
        ILogger<AiWorkerService> logger)
    {
        _contextFactory = contextFactory;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task<IEnumerable<AiWorker>> GetAllWorkersAsync()
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.AiWorkers
                .Include(w => w.AssignedTask)
                .Include(w => w.Leader)
                .Include(w => w.TeamMembers)
                .OrderBy(w => w.TeamName)
                .ThenByDescending(w => w.IsLeader)
                .ThenBy(w => w.WorkerId)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all AI workers");
            throw;
        }
    }

    public async Task<AiWorker?> GetWorkerByIdAsync(int id)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.AiWorkers
                .Include(w => w.AssignedTask)
                .FirstOrDefaultAsync(w => w.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving AI worker with ID {WorkerId}", id);
            throw;
        }
    }

    public async Task<AiWorker?> GetWorkerByWorkerIdAsync(string workerId)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.AiWorkers
                .Include(w => w.AssignedTask)
                .FirstOrDefaultAsync(w => w.WorkerId == workerId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving AI worker with WorkerId {WorkerId}", workerId);
            throw;
        }
    }

    public async Task<IEnumerable<AiWorker>> GetAvailableWorkersAsync()
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.AiWorkers
                .Where(w => w.Status == "Available" && w.EnergyLevel > 20)
                .OrderByDescending(w => w.EnergyLevel)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving available AI workers");
            throw;
        }
    }

    public async Task<IEnumerable<AiWorker>> GetWorkersWithEnergyAsync(int minEnergyLevel)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.AiWorkers
                .Where(w => w.EnergyLevel >= minEnergyLevel)
                .OrderByDescending(w => w.EnergyLevel)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving AI workers with energy >= {MinEnergy}", minEnergyLevel);
            throw;
        }
    }

    public async Task<AiWorker> CreateWorkerAsync(AiWorker worker)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            context.AiWorkers.Add(worker);
            await context.SaveChangesAsync();
            _logger.LogInformation("Created AI worker {WorkerId}", worker.WorkerId);
            return worker;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating AI worker {WorkerId}", worker.WorkerId);
            throw;
        }
    }

    public async Task<AiWorker> UpdateWorkerAsync(AiWorker worker)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            context.AiWorkers.Update(worker);
            await context.SaveChangesAsync();
            _logger.LogInformation("Updated AI worker {WorkerId}", worker.WorkerId);
            return worker;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating AI worker {WorkerId}", worker.WorkerId);
            throw;
        }
    }

    public async Task<bool> DeleteWorkerAsync(int id)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var worker = await context.AiWorkers
                .FirstOrDefaultAsync(w => w.Id == id);
            if (worker == null)
                return false;

            worker.DeletedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();
            _logger.LogInformation("Deleted AI worker {WorkerId}", worker.WorkerId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting AI worker with ID {WorkerId}", id);
            throw;
        }
    }

    public async Task<bool> AssignTaskAsync(int workerId, int taskId)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var worker = await context.AiWorkers
                .FirstOrDefaultAsync(w => w.Id == workerId);
            if (worker == null || worker.Status != "Available")
                return false;

            // Get the task and update its assigned worker
            var task = await context.Tasks.FindAsync(taskId);
            if (task != null)
            {
                task.AssignedWorkerId = workerId;
            }

            worker.AssignedTaskId = taskId;
            worker.Status = "Working";
            worker.TasksAssigned++;

            await context.SaveChangesAsync();
            _logger.LogInformation("Assigned task {TaskId} to worker {WorkerId}", taskId, worker.WorkerId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error assigning task {TaskId} to worker {WorkerId}", taskId, workerId);
            throw;
        }
    }

    public async Task<bool> UnassignTaskAsync(int workerId)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var worker = await context.AiWorkers
                .FirstOrDefaultAsync(w => w.Id == workerId);
            if (worker == null)
                return false;

            // Clear the task's assigned worker
            if (worker.AssignedTaskId.HasValue)
            {
                var task = await context.Tasks.FindAsync(worker.AssignedTaskId.Value);
                if (task != null)
                {
                    task.AssignedWorkerId = null;
                }
            }

            worker.AssignedTaskId = null;
            worker.Status = "Available";

            await context.SaveChangesAsync();
            _logger.LogInformation("Unassigned task from worker {WorkerId}", worker.WorkerId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error unassigning task from worker {WorkerId}", workerId);
            throw;
        }
    }

    public async Task<bool> CompleteTaskAsync(int workerId, int taskId)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var worker = await context.AiWorkers
                .FirstOrDefaultAsync(w => w.Id == workerId);
            if (worker == null || worker.AssignedTaskId != taskId)
                return false;

            // Mark task as completed
            var task = await context.Tasks.FindAsync(taskId);
            if (task != null)
            {
                task.Status = Models.Enums.TaskItemStatus.Completed;
                task.CompletedAt = DateTime.UtcNow;
                task.AssignedWorkerId = null;
                task.QueuePosition = null;
            }

            worker.TasksCompleted++;
            worker.AssignedTaskId = null;
            worker.Status = "Available";

            // Restore some energy after completing a task
            worker.EnergyLevel = Math.Min(100, worker.EnergyLevel + 10);

            await context.SaveChangesAsync();
            _logger.LogInformation("Worker {WorkerId} completed task {TaskId}", worker.WorkerId, taskId);

            // Auto-process next task in queue
            _ = Task.Run(async () =>
            {
                try
                {
                    await ProcessNextTaskInQueueAsync(workerId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error auto-processing next task after completion for worker {WorkerId}", workerId);
                }
            });

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error completing task {TaskId} for worker {WorkerId}", taskId, workerId);
            throw;
        }
    }

    public async Task<bool> UpdateEnergyAsync(int workerId, int energyLevel)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var worker = await context.AiWorkers
                .FirstOrDefaultAsync(w => w.Id == workerId);
            if (worker == null)
                return false;

            worker.EnergyLevel = Math.Clamp(energyLevel, 0, 100);
            await context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating energy for worker {WorkerId}", workerId);
            throw;
        }
    }

    public async Task<bool> ConsumeEnergyAsync(int workerId, int amount)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var worker = await context.AiWorkers
                .FirstOrDefaultAsync(w => w.Id == workerId);
            if (worker == null)
                return false;

            worker.EnergyLevel = Math.Max(0, worker.EnergyLevel - amount);

            // Auto-rest if energy is too low
            if (worker.EnergyLevel < 20 && worker.Status == "Working")
            {
                worker.Status = "Resting";
                worker.RestUntil = DateTime.UtcNow.AddMinutes(30); // 30 min rest
                _logger.LogWarning("Worker {WorkerId} energy too low, starting auto-rest", worker.WorkerId);
            }

            await context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error consuming energy for worker {WorkerId}", workerId);
            throw;
        }
    }

    public async Task<bool> RestoreEnergyAsync(int workerId, int amount)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var worker = await context.AiWorkers
                .FirstOrDefaultAsync(w => w.Id == workerId);
            if (worker == null)
                return false;

            worker.EnergyLevel = Math.Min(100, worker.EnergyLevel + amount);
            await context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error restoring energy for worker {WorkerId}", workerId);
            throw;
        }
    }

    public async Task<bool> UpdateStatusAsync(int workerId, string status)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var worker = await context.AiWorkers
                .FirstOrDefaultAsync(w => w.Id == workerId);
            if (worker == null)
                return false;

            worker.Status = status;
            await context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating status for worker {WorkerId}", workerId);
            throw;
        }
    }

    public async Task<bool> StartRestAsync(int workerId, TimeSpan duration)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var worker = await context.AiWorkers
                .FirstOrDefaultAsync(w => w.Id == workerId);
            if (worker == null)
                return false;

            worker.Status = "Resting";
            worker.RestUntil = DateTime.UtcNow.Add(duration);
            worker.AssignedTaskId = null; // Unassign any task during rest

            await context.SaveChangesAsync();
            _logger.LogInformation("Worker {WorkerId} started rest for {Duration}", worker.WorkerId, duration);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting rest for worker {WorkerId}", workerId);
            throw;
        }
    }

    public async Task<bool> EndRestAsync(int workerId)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var worker = await context.AiWorkers
                .FirstOrDefaultAsync(w => w.Id == workerId);
            if (worker == null)
                return false;

            worker.Status = "Available";
            worker.RestUntil = null;
            worker.EnergyLevel = 100; // Full energy after rest

            await context.SaveChangesAsync();
            _logger.LogInformation("Worker {WorkerId} ended rest period", worker.WorkerId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error ending rest for worker {WorkerId}", workerId);
            throw;
        }
    }

    public async Task<IEnumerable<AiWorker>> ProcessRestingWorkersAsync()
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var now = DateTime.UtcNow;
            var restingWorkers = await context.AiWorkers
                .Where(w => w.Status == "Resting" && w.RestUntil <= now)
                .ToListAsync();

            foreach (var worker in restingWorkers)
            {
                worker.Status = "Available";
                worker.RestUntil = null;
                worker.EnergyLevel = 100;
            }

            if (restingWorkers.Any())
            {
                await context.SaveChangesAsync();
                _logger.LogInformation("Processed {Count} resting workers", restingWorkers.Count);
            }

            return restingWorkers;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing resting workers");
            throw;
        }
    }

    public async Task SeedDefaultWorkersAsync()
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Check if workers already exist
            var existingCount = await context.AiWorkers.CountAsync();
            if (existingCount > 0)
            {
                _logger.LogInformation("AI workers already exist, skipping seed");
                return;
            }

            // Create 12 AI workers with teams and leadership hierarchy
            var workers = new List<AiWorker>();

            // Team 1: Backend Development (Sonnet models) - AI_001 is leader
            var backendLeader = CreateWorker("AI_001", "Claude Sonnet 4", "/Assets/Avatars/sonnet-1.png", 100, "Backend Development", true, null);
            workers.Add(backendLeader);
            workers.Add(CreateWorker("AI_002", "Claude Sonnet 4", "/Assets/Avatars/sonnet-2.png", 100, "Backend Development", false, null)); // LeaderId set later
            workers.Add(CreateWorker("AI_003", "Claude Sonnet 3.5", "/Assets/Avatars/sonnet-3.png", 90, "Backend Development", false, null));
            workers.Add(CreateWorker("AI_004", "Claude Sonnet 3.5", "/Assets/Avatars/sonnet-4.png", 85, "Backend Development", false, null));

            // Team 2: Full-Stack Development (Opus models) - AI_005 is leader
            var fullstackLeader = CreateWorker("AI_005", "Claude Opus 4", "/Assets/Avatars/opus-1.png", 100, "Full-Stack Development", true, null);
            workers.Add(fullstackLeader);
            workers.Add(CreateWorker("AI_006", "Claude Opus 4", "/Assets/Avatars/opus-2.png", 95, "Full-Stack Development", false, null));
            workers.Add(CreateWorker("AI_007", "Claude Opus 3", "/Assets/Avatars/opus-3.png", 80, "Full-Stack Development", false, null));
            workers.Add(CreateWorker("AI_008", "Claude Opus 3", "/Assets/Avatars/opus-4.png", 75, "Full-Stack Development", false, null));

            // Team 3: Fast Tasks & Support (Haiku models) - AI_009 is leader
            var supportLeader = CreateWorker("AI_009", "Claude Haiku 3.5", "/Assets/Avatars/haiku-1.png", 100, "Fast Tasks & Support", true, null);
            workers.Add(supportLeader);
            workers.Add(CreateWorker("AI_010", "Claude Haiku 3.5", "/Assets/Avatars/haiku-2.png", 90, "Fast Tasks & Support", false, null));
            workers.Add(CreateWorker("AI_011", "Claude Haiku 3", "/Assets/Avatars/haiku-3.png", 85, "Fast Tasks & Support", false, null));
            workers.Add(CreateWorker("AI_012", "Claude Haiku 3", "/Assets/Avatars/haiku-4.png", 80, "Fast Tasks & Support", false, null));

            // Add all workers first
            await context.AiWorkers.AddRangeAsync(workers);
            await context.SaveChangesAsync();

            // Now update LeaderId for team members (need IDs from database)
            var backendLeaderId = backendLeader.Id;
            var fullstackLeaderId = fullstackLeader.Id;
            var supportLeaderId = supportLeader.Id;

            // Update team members with leader IDs
            foreach (var worker in workers.Where(w => !w.IsLeader))
            {
                if (worker.TeamName == "Backend Development")
                    worker.LeaderId = backendLeaderId;
                else if (worker.TeamName == "Full-Stack Development")
                    worker.LeaderId = fullstackLeaderId;
                else if (worker.TeamName == "Fast Tasks & Support")
                    worker.LeaderId = supportLeaderId;
            }

            await context.SaveChangesAsync();
            _logger.LogInformation("Seeded {Count} AI workers with 3 teams and leaders", workers.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error seeding default AI workers");
            throw;
        }
    }

    private AiWorker CreateWorker(string workerId, string modelName, string avatarPath, int energy,
        string? teamName = null, bool isLeader = false, int? leaderId = null)
    {
        return new AiWorker
        {
            WorkerId = workerId,
            ModelName = modelName,
            AvatarPath = avatarPath,
            EnergyLevel = energy,
            Status = "Available",
            TasksAssigned = 0,
            TasksCompleted = 0,
            TeamName = teamName,
            IsLeader = isLeader,
            LeaderId = leaderId,
            CreatedAt = DateTime.UtcNow
        };
    }

    public async Task<IEnumerable<AiWorker>> GetWorkersByModelAsync(string modelName)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.AiWorkers
                .Where(w => w.ModelName.Contains(modelName))
                .OrderBy(w => w.WorkerId)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving workers by model {ModelName}", modelName);
            throw;
        }
    }

    public async Task<WorkerStatistics> GetWorkerStatisticsAsync(int workerId)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var worker = await context.AiWorkers
                .FirstOrDefaultAsync(w => w.Id == workerId);
            if (worker == null)
            {
                throw new InvalidOperationException($"Worker with ID {workerId} not found");
            }

            return new WorkerStatistics
            {
                TotalTasksAssigned = worker.TasksAssigned,
                TotalTasksCompleted = worker.TasksCompleted,
                CompletionRate = worker.TasksAssigned > 0
                    ? (double)worker.TasksCompleted / worker.TasksAssigned * 100.0
                    : 0.0,
                CurrentEnergyLevel = worker.EnergyLevel,
                CurrentStatus = worker.Status
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving statistics for worker {WorkerId}", workerId);
            throw;
        }
    }

    // ==================== Multi-Task Queue Management ====================

    public async Task<bool> EnqueueTaskAsync(int workerId, int taskId)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var worker = await context.AiWorkers.FirstOrDefaultAsync(w => w.Id == workerId);
            if (worker == null)
                return false;

            var task = await context.Tasks.FindAsync(taskId);
            if (task == null)
                return false;

            task.AssignedWorkerId = workerId;
            task.AssignedAt = DateTime.UtcNow;
            task.Status = Models.Enums.TaskItemStatus.Pending;

            // Set queue position
            var maxPosition = await context.Tasks
                .Where(t => t.AssignedWorkerId == workerId &&
                           (t.Status == Models.Enums.TaskItemStatus.Pending ||
                            t.Status == Models.Enums.TaskItemStatus.InProgress))
                .MaxAsync(t => (int?)t.QueuePosition) ?? 0;
            task.QueuePosition = maxPosition + 1;

            await context.SaveChangesAsync();
            _logger.LogInformation("Enqueued task {TaskId} to worker {WorkerId} at position {Position}",
                taskId, workerId, task.QueuePosition);

            // Auto-start: If worker has no current task, start this one immediately
            var currentTask = await context.Tasks
                .FirstOrDefaultAsync(t => t.AssignedWorkerId == workerId &&
                                         t.Status == Models.Enums.TaskItemStatus.InProgress);

            if (currentTask == null)
            {
                _logger.LogInformation("Worker {WorkerId} is idle, auto-starting task {TaskId}", workerId, taskId);
                // Trigger async execution without waiting
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await ProcessNextTaskInQueueAsync(workerId);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error auto-starting task {TaskId} for worker {WorkerId}", taskId, workerId);
                    }
                });
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error enqueuing task {TaskId} to worker {WorkerId}", taskId, workerId);
            throw;
        }
    }

    public async Task<IEnumerable<TaskItem>> GetWorkerTaskQueueAsync(int workerId)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Tasks
                .Where(t => t.AssignedWorkerId == workerId &&
                           (t.Status == Models.Enums.TaskItemStatus.Pending ||
                            t.Status == Models.Enums.TaskItemStatus.InProgress))
                .OrderBy(t => t.QueuePosition)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving task queue for worker {WorkerId}", workerId);
            throw;
        }
    }

    public async Task<TaskItem?> GetCurrentTaskAsync(int workerId)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Tasks
                .FirstOrDefaultAsync(t => t.AssignedWorkerId == workerId &&
                                         t.Status == Models.Enums.TaskItemStatus.InProgress);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving current task for worker {WorkerId}", workerId);
            throw;
        }
    }

    public async Task<bool> CancelTaskAsync(int taskId, string reason, bool cancelExecution = false)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var task = await context.Tasks.FindAsync(taskId);
            if (task == null)
                return false;

            task.Status = Models.Enums.TaskItemStatus.Cancelled;
            task.StatusMessage = $"Cancelled: {reason}";
            task.CompletedAt = DateTime.UtcNow;

            await context.SaveChangesAsync();
            _logger.LogInformation("Cancelled task {TaskId}: {Reason}", taskId, reason);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling task {TaskId}", taskId);
            throw;
        }
    }

    public async Task<bool> ProcessNextTaskInQueueAsync(int workerId)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            // Get next pending task in queue
            var nextTask = await context.Tasks
                .Where(t => t.AssignedWorkerId == workerId &&
                           t.Status == Models.Enums.TaskItemStatus.Pending)
                .OrderBy(t => t.QueuePosition)
                .FirstOrDefaultAsync();

            if (nextTask == null)
            {
                _logger.LogInformation("No queued tasks for worker {WorkerId}", workerId);

                // Mark worker as available
                var worker = await context.AiWorkers.FirstOrDefaultAsync(w => w.Id == workerId);
                if (worker != null)
                {
                    worker.Status = "Available";
                    worker.AssignedTaskId = null;
                    await context.SaveChangesAsync();
                }

                return false;
            }

            // Get worker
            var workerEntity = await context.AiWorkers
                .FirstOrDefaultAsync(w => w.Id == workerId);

            if (workerEntity == null)
            {
                _logger.LogError("Worker {WorkerId} not found", workerId);
                return false;
            }

            // Update task and worker status
            nextTask.Status = Models.Enums.TaskItemStatus.InProgress;
            nextTask.StartedAt = DateTime.UtcNow;
            workerEntity.Status = "Working";
            workerEntity.AssignedTaskId = nextTask.Id;

            await context.SaveChangesAsync();
            _logger.LogInformation("Started task {TaskId} for worker {WorkerId}", nextTask.Id, workerId);

            // Trigger async task execution in background
            _ = Task.Run(async () =>
            {
                try
                {
                    await StartTaskExecutionAsync(nextTask.Id, workerEntity.Id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error executing task {TaskId} for worker {WorkerId}", nextTask.Id, workerId);
                }
            });

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing next task for worker {WorkerId}", workerId);
            throw;
        }
    }

    /// <summary>
    /// Helper method to trigger actual task execution via TaskExecutorService.
    /// Runs in background and auto-processes next task when complete.
    /// </summary>
    private async Task StartTaskExecutionAsync(int taskId, int workerId)
    {
        try
        {
            // Get fresh instances from context
            await using var context = await _contextFactory.CreateDbContextAsync();
            var task = await context.Tasks.FindAsync(taskId);
            var worker = await context.AiWorkers.FindAsync(workerId);

            if (task == null || worker == null)
            {
                _logger.LogError("Task {TaskId} or Worker {WorkerId} not found", taskId, workerId);
                return;
            }

            // Get task executor service from DI
            using var scope = _serviceProvider.CreateScope();
            var taskExecutorService = scope.ServiceProvider.GetService<ITaskExecutorService>();

            if (taskExecutorService == null)
            {
                _logger.LogWarning("ITaskExecutorService not registered, cannot execute task {TaskId}", taskId);

                // Mark task as failed
                task.Status = Models.Enums.TaskItemStatus.OnHold;
                task.StatusMessage = "Task executor service not available";
                await context.SaveChangesAsync();
                return;
            }

            _logger.LogInformation("Executing task {TaskId} with worker {WorkerId}", taskId, worker.WorkerId);

            // Execute task
            var result = await taskExecutorService.ExecuteTaskAsync(task, worker);

            // Update task status based on result
            if (result.Success)
            {
                task.Status = Models.Enums.TaskItemStatus.Completed;
                task.CompletedAt = DateTime.UtcNow;
                task.OutputPath = result.OutputPath;
                worker.TasksCompleted++;

                _logger.LogInformation("Task {TaskId} completed successfully", taskId);
            }
            else
            {
                task.Status = Models.Enums.TaskItemStatus.OnHold;
                task.StatusMessage = $"Failed: {result.ErrorMessage}";

                _logger.LogError("Task {TaskId} execution failed: {Error}", taskId, result.ErrorMessage);
            }

            // Clear worker assignment
            worker.AssignedTaskId = null;
            worker.Status = "Available";

            await context.SaveChangesAsync();

            // Auto-process next task in queue
            _logger.LogInformation("Task {TaskId} finished, processing next task for worker {WorkerId}", taskId, workerId);
            await ProcessNextTaskInQueueAsync(workerId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Critical error in StartTaskExecutionAsync for Task={TaskId}, Worker={WorkerId}", taskId, workerId);
        }
    }

    public async Task<int> GetQueuedTaskCountAsync(int workerId)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Tasks
                .CountAsync(t => t.AssignedWorkerId == workerId &&
                               (t.Status == Models.Enums.TaskItemStatus.Pending ||
                                t.Status == Models.Enums.TaskItemStatus.InProgress));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting queued task count for worker {WorkerId}", workerId);
            throw;
        }
    }

    // ==================== Task Pause & Transfer ====================

    public async Task<bool> PauseTaskAsync(int taskId)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var task = await context.Tasks.FindAsync(taskId);
            if (task == null)
                return false;

            task.Status = Models.Enums.TaskItemStatus.OnHold;
            await context.SaveChangesAsync();
            _logger.LogInformation("Paused task {TaskId}", taskId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error pausing task {TaskId}", taskId);
            throw;
        }
    }

    public async Task<bool> ResumeTaskAsync(int taskId)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var task = await context.Tasks.FindAsync(taskId);
            if (task == null)
                return false;

            task.Status = Models.Enums.TaskItemStatus.Pending;
            await context.SaveChangesAsync();
            _logger.LogInformation("Resumed task {TaskId}", taskId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resuming task {TaskId}", taskId);
            throw;
        }
    }

    public async Task<bool> MoveTaskInQueueAsync(int taskId, int newPosition)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var task = await context.Tasks.FindAsync(taskId);
            if (task == null || !task.AssignedWorkerId.HasValue)
                return false;

            var oldPosition = task.QueuePosition;
            task.QueuePosition = newPosition;

            // Reorder other tasks
            var otherTasks = await context.Tasks
                .Where(t => t.AssignedWorkerId == task.AssignedWorkerId &&
                           t.Id != taskId &&
                           (t.Status == Models.Enums.TaskItemStatus.Pending ||
                            t.Status == Models.Enums.TaskItemStatus.InProgress))
                .ToListAsync();

            foreach (var other in otherTasks)
            {
                if (newPosition < oldPosition)
                {
                    if (other.QueuePosition >= newPosition && other.QueuePosition < oldPosition)
                        other.QueuePosition++;
                }
                else
                {
                    if (other.QueuePosition > oldPosition && other.QueuePosition <= newPosition)
                        other.QueuePosition--;
                }
            }

            await context.SaveChangesAsync();
            _logger.LogInformation("Moved task {TaskId} from position {OldPos} to {NewPos}",
                taskId, oldPosition, newPosition);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error moving task {TaskId} in queue", taskId);
            throw;
        }
    }

    public async Task<bool> TransferTaskToWorkerAsync(int taskId, int targetWorkerId)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var task = await context.Tasks.FindAsync(taskId);
            if (task == null)
                return false;

            var targetWorker = await context.AiWorkers.FirstOrDefaultAsync(w => w.Id == targetWorkerId);
            if (targetWorker == null)
                return false;

            task.AssignedWorkerId = targetWorkerId;
            task.Status = Models.Enums.TaskItemStatus.Pending;

            // Set queue position in target worker's queue
            var maxPosition = await context.Tasks
                .Where(t => t.AssignedWorkerId == targetWorkerId &&
                           (t.Status == Models.Enums.TaskItemStatus.Pending ||
                            t.Status == Models.Enums.TaskItemStatus.InProgress))
                .MaxAsync(t => (int?)t.QueuePosition) ?? 0;
            task.QueuePosition = maxPosition + 1;

            await context.SaveChangesAsync();
            _logger.LogInformation("Transferred task {TaskId} to worker {WorkerId}", taskId, targetWorkerId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error transferring task {TaskId} to worker {WorkerId}", taskId, targetWorkerId);
            throw;
        }
    }
}
