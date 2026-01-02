using AICompanion.App.Models;

namespace AICompanion.App.Services.Interfaces;

/// <summary>
/// Service for managing AI workers, their status, energy levels, and task assignments.
/// </summary>
public interface IAiWorkerService
{
    /// <summary>
    /// Get all AI workers from the database.
    /// </summary>
    Task<IEnumerable<AiWorker>> GetAllWorkersAsync();

    /// <summary>
    /// Get an AI worker by ID.
    /// </summary>
    Task<AiWorker?> GetWorkerByIdAsync(int id);

    /// <summary>
    /// Get an AI worker by worker ID (e.g., AI_001).
    /// </summary>
    Task<AiWorker?> GetWorkerByWorkerIdAsync(string workerId);

    /// <summary>
    /// Get all available AI workers (not working or resting).
    /// </summary>
    Task<IEnumerable<AiWorker>> GetAvailableWorkersAsync();

    /// <summary>
    /// Get workers with energy level above specified threshold.
    /// </summary>
    Task<IEnumerable<AiWorker>> GetWorkersWithEnergyAsync(int minEnergyLevel);

    /// <summary>
    /// Create a new AI worker.
    /// </summary>
    Task<AiWorker> CreateWorkerAsync(AiWorker worker);

    /// <summary>
    /// Update an existing AI worker.
    /// </summary>
    Task<AiWorker> UpdateWorkerAsync(AiWorker worker);

    /// <summary>
    /// Delete an AI worker (soft delete).
    /// </summary>
    Task<bool> DeleteWorkerAsync(int id);

    /// <summary>
    /// Assign a task to a specific AI worker.
    /// </summary>
    Task<bool> AssignTaskAsync(int workerId, int taskId);

    /// <summary>
    /// Unassign the current task from an AI worker.
    /// </summary>
    Task<bool> UnassignTaskAsync(int workerId);

    /// <summary>
    /// Mark a task as completed by the AI worker.
    /// </summary>
    Task<bool> CompleteTaskAsync(int workerId, int taskId);

    /// <summary>
    /// Update worker's energy level.
    /// </summary>
    Task<bool> UpdateEnergyAsync(int workerId, int energyLevel);

    /// <summary>
    /// Decrease worker's energy by specified amount (when working).
    /// </summary>
    Task<bool> ConsumeEnergyAsync(int workerId, int amount);

    /// <summary>
    /// Restore worker's energy by specified amount (during rest).
    /// </summary>
    Task<bool> RestoreEnergyAsync(int workerId, int amount);

    /// <summary>
    /// Update worker's status (Available, Working, Resting).
    /// </summary>
    Task<bool> UpdateStatusAsync(int workerId, string status);

    /// <summary>
    /// Start rest period for a worker.
    /// </summary>
    Task<bool> StartRestAsync(int workerId, TimeSpan duration);

    /// <summary>
    /// End rest period and restore worker to available status.
    /// </summary>
    Task<bool> EndRestAsync(int workerId);

    /// <summary>
    /// Check and update resting workers (end rest if time elapsed).
    /// </summary>
    Task<IEnumerable<AiWorker>> ProcessRestingWorkersAsync();

    /// <summary>
    /// Initialize default AI workers if database is empty.
    /// </summary>
    Task SeedDefaultWorkersAsync();

    /// <summary>
    /// Get workers by model name.
    /// </summary>
    Task<IEnumerable<AiWorker>> GetWorkersByModelAsync(string modelName);

    /// <summary>
    /// Get worker statistics (total tasks, completion rate, etc.).
    /// </summary>
    Task<WorkerStatistics> GetWorkerStatisticsAsync(int workerId);

    // ==================== Multi-Task Queue Management ====================

    /// <summary>
    /// Enqueue a task to worker's queue (appends to end).
    /// If worker has no current task, starts execution immediately.
    /// </summary>
    Task<bool> EnqueueTaskAsync(int workerId, int taskId);

    /// <summary>
    /// Get all queued tasks for a worker (ordered by QueuePosition).
    /// Includes both pending and in-progress tasks.
    /// </summary>
    Task<IEnumerable<TaskItem>> GetWorkerTaskQueueAsync(int workerId);

    /// <summary>
    /// Get current task being executed by worker (status: InProgress).
    /// </summary>
    Task<TaskItem?> GetCurrentTaskAsync(int workerId);

    /// <summary>
    /// Cancel a task and remove from queue.
    /// </summary>
    /// <param name="taskId">Task to cancel</param>
    /// <param name="reason">Cancellation reason</param>
    /// <param name="cancelExecution">If true, stop execution if task is running</param>
    Task<bool> CancelTaskAsync(int taskId, string reason, bool cancelExecution = false);

    /// <summary>
    /// Process worker's next queued task after current task completes.
    /// Called automatically after task completion.
    /// </summary>
    Task<bool> ProcessNextTaskInQueueAsync(int workerId);

    /// <summary>
    /// Get total queued task count for worker (excludes completed/cancelled).
    /// </summary>
    Task<int> GetQueuedTaskCountAsync(int workerId);

    // ==================== Task Pause & Transfer ====================

    /// <summary>
    /// Pause a task (set status to OnHold).
    /// </summary>
    Task<bool> PauseTaskAsync(int taskId);

    /// <summary>
    /// Resume a paused task (set status back to Pending).
    /// </summary>
    Task<bool> ResumeTaskAsync(int taskId);

    /// <summary>
    /// Move task to a different position in the current worker's queue.
    /// </summary>
    /// <param name="taskId">Task to move</param>
    /// <param name="newPosition">New queue position (1-based)</param>
    Task<bool> MoveTaskInQueueAsync(int taskId, int newPosition);

    /// <summary>
    /// Transfer task from one worker to another.
    /// Removes from current worker's queue and adds to target worker's queue.
    /// </summary>
    /// <param name="taskId">Task to transfer</param>
    /// <param name="targetWorkerId">Target worker ID</param>
    Task<bool> TransferTaskToWorkerAsync(int taskId, int targetWorkerId);
}

/// <summary>
/// Statistics for an AI worker.
/// </summary>
public class WorkerStatistics
{
    public int TotalTasksAssigned { get; set; }
    public int TotalTasksCompleted { get; set; }
    public double CompletionRate { get; set; }
    public int CurrentEnergyLevel { get; set; }
    public string CurrentStatus { get; set; } = string.Empty;
    public TimeSpan? TotalWorkTime { get; set; }
    public TimeSpan? TotalRestTime { get; set; }
}
