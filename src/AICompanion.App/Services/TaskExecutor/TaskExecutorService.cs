using AICompanion.App.Configuration;
using AICompanion.App.Data;
using AICompanion.App.Models;
using AICompanion.App.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;

namespace AICompanion.App.Services.TaskExecutor;

/// <summary>
/// Main orchestration service for task execution.
/// Handles interpretation → routing → execution → completion with retry logic.
/// </summary>
public class TaskExecutorService : ITaskExecutorService
{
    private readonly ITaskInterpreter _interpreter;
    private readonly IEnumerable<ITaskExecutor> _executors;
    private readonly IProgressReporter _reporter;
    private readonly IAiWorkerService _workerService;
    private readonly ITaskService _taskService;
    private readonly IDbContextFactory<AppDbContext> _contextFactory;
    private readonly IOptions<TaskExecutorOptions> _options;
    private readonly ILogger<TaskExecutorService> _logger;

    public TaskExecutorService(
        ITaskInterpreter interpreter,
        IEnumerable<ITaskExecutor> executors,
        IProgressReporter reporter,
        IAiWorkerService workerService,
        ITaskService taskService,
        IDbContextFactory<AppDbContext> contextFactory,
        IOptions<TaskExecutorOptions> options,
        ILogger<TaskExecutorService> logger)
    {
        _interpreter = interpreter;
        _executors = executors;
        _reporter = reporter;
        _workerService = workerService;
        _taskService = taskService;
        _contextFactory = contextFactory;
        _options = options;
        _logger = logger;
    }

    public async Task<TaskExecutionResult> ExecuteTaskAsync(
        TaskItem task,
        AiWorker worker,
        CancellationToken ct = default)
    {
        var stopwatch = Stopwatch.StartNew();
        TaskExecution? execution = null;

        // Create a new DbContext instance for this thread
        await using var context = await _contextFactory.CreateDbContextAsync(ct);

        try
        {
            _logger.LogInformation("Starting task execution: Task={TaskId}, Worker={WorkerId}", task.Id, worker.Id);

            _reporter.ReportProgress(worker.Id, $"🚀 Starting task: {task.Title}", 0);

            // Load project context if task is assigned to a project
            Project? project = null;
            if (task.ProjectId.HasValue)
            {
                project = await context.Projects.FindAsync(new object[] { task.ProjectId.Value }, ct);
                if (project != null)
                {
                    _logger.LogInformation("Task linked to project: {ProjectName}", project.Name);
                    _reporter.ReportProgress(worker.Id, $"📁 Project: {project.Name}", 5);
                }
            }

            // Stage 1: Interpret (with project context)
            var interpretation = await _interpreter.InterpretAsync(
                task.Description ?? task.Title, project, ct);

            _logger.LogInformation("Task interpreted as {Type}, Complexity: {Complexity}",
                interpretation.Type, interpretation.EstimatedComplexity);

            // Create execution record
            execution = new TaskExecution
            {
                TaskId = task.Id,
                WorkerId = worker.Id,
                InterpretedType = interpretation.Type.ToString(),
                InterpretedParameters = JsonSerializer.Serialize(interpretation.Parameters),
                Status = "Running",
                StartedAt = DateTime.UtcNow,
                EnergyConsumed = CalculateEnergyConsumption(interpretation.EstimatedComplexity)
            };

            context.TaskExecutions.Add(execution);
            await context.SaveChangesAsync(ct);

            // Stage 2: Route to appropriate executor
            var executor = _executors.FirstOrDefault(e => e.SupportedType == interpretation.Type);

            if (executor == null)
            {
                _logger.LogWarning("No executor found for task type {Type}, using fallback", interpretation.Type);
                // TODO: Implement fallback executor (AI response only)
                throw new InvalidOperationException($"No executor registered for task type: {interpretation.Type}");
            }

            _reporter.ReportProgress(worker.Id, $"⏳ Executing {interpretation.Type} task...", 10);

            // Stage 3: Execute with retry logic
            // Create worker-specific reporter that automatically includes worker ID
            var workerReporter = new WorkerProgressReporter(_reporter, worker.Id);
            var result = await ExecuteWithRetryAsync(executor, interpretation, workerReporter, _options.Value.MaxRetries, ct);

            // Stage 4: Complete
            stopwatch.Stop();

            execution.Status = result.Success ? "Completed" : "Failed";
            execution.CompletedAt = DateTime.UtcNow;
            execution.DurationMs = (int)stopwatch.ElapsedMilliseconds;
            execution.OutputPath = result.OutputPath;
            execution.ErrorMessage = result.ErrorMessage;
            execution.RetryCount = result.RetryCount;

            await context.SaveChangesAsync(ct);

            // Consume worker energy
            await _workerService.ConsumeEnergyAsync(worker.Id, execution.EnergyConsumed);

            _logger.LogInformation("Task execution completed: Success={Success}, Duration={Duration}ms",
                result.Success, execution.DurationMs);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Task execution failed with exception");

            if (execution != null)
            {
                execution.Status = "Failed";
                execution.ErrorMessage = ex.Message;
                execution.CompletedAt = DateTime.UtcNow;
                execution.DurationMs = (int)stopwatch.ElapsedMilliseconds;
                await context.SaveChangesAsync(ct);
            }

            _reporter.ReportError(worker.Id, $"Task failed: {ex.Message}");

            return new TaskExecutionResult
            {
                Success = false,
                ErrorMessage = ex.Message,
                DurationMs = (int)stopwatch.ElapsedMilliseconds
            };
        }
    }

    private async Task<TaskExecutionResult> ExecuteWithRetryAsync(
        ITaskExecutor executor,
        TaskInterpretation interpretation,
        IProgressReporter reporter,
        int maxRetries,
        CancellationToken ct)
    {
        var retryCount = 0;

        while (retryCount <= maxRetries)
        {
            try
            {
                var result = await executor.ExecuteAsync(interpretation, reporter, ct);
                result.RetryCount = retryCount;
                return result;
            }
            catch (HttpRequestException ex) when (ex.Message.Contains("Rate limit") && retryCount < maxRetries)
            {
                retryCount++;
                var delay = _options.Value.RetryDelayMs * (int)Math.Pow(2, retryCount - 1); // Exponential backoff

                _logger.LogWarning("Rate limit hit, retry {Retry}/{Max} after {Delay}ms",
                    retryCount, maxRetries, delay);

                reporter.ReportProgress(0, $"⏸️ Rate limited, retrying in {delay / 1000}s...", -1);

                await Task.Delay(delay, ct);
            }
            catch (Exception ex) when (retryCount < maxRetries)
            {
                retryCount++;
                var delay = _options.Value.RetryDelayMs * retryCount;

                _logger.LogWarning(ex, "Execution failed, retry {Retry}/{Max}", retryCount, maxRetries);

                reporter.ReportProgress(0, $"⚠️ Retrying ({retryCount}/{maxRetries})...", -1);

                await Task.Delay(delay, ct);
            }
        }

        // All retries exhausted
        return new TaskExecutionResult
        {
            Success = false,
            ErrorMessage = $"Task failed after {maxRetries} retries",
            RetryCount = retryCount
        };
    }

    private int CalculateEnergyConsumption(int complexity)
    {
        // Low complexity (1-3): 5% energy
        // Medium complexity (4-7): 10% energy
        // High complexity (8-10): 15% energy
        return complexity switch
        {
            <= 3 => 5,
            <= 7 => 10,
            _ => 15
        };
    }
}

/// <summary>
/// Interface for TaskExecutorService.
/// </summary>
public interface ITaskExecutorService
{
    Task<TaskExecutionResult> ExecuteTaskAsync(TaskItem task, AiWorker worker, CancellationToken ct = default);
}
