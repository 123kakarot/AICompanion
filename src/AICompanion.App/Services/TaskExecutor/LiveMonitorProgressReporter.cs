using AICompanion.App.Data;
using AICompanion.App.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Services.TaskExecutor;

/// <summary>
/// Reports task execution progress to Live Monitor in real-time.
/// Integrates with EnhancedLiveMonitorViewModel for UI updates.
/// </summary>
public class LiveMonitorProgressReporter : IProgressReporter
{
    private readonly EnhancedLiveMonitorViewModel? _viewModel;
    private readonly IDbContextFactory<AppDbContext> _contextFactory;
    private readonly ILogger<LiveMonitorProgressReporter> _logger;

    public LiveMonitorProgressReporter(
        IDbContextFactory<AppDbContext> contextFactory,
        ILogger<LiveMonitorProgressReporter> logger)
    {
        _contextFactory = contextFactory;
        _logger = logger;

        // Try to get viewModel instance from App.Services if available
        // This is a workaround for now - in production, use proper DI
        try
        {
            _viewModel = App.Services.GetService(typeof(EnhancedLiveMonitorViewModel)) as EnhancedLiveMonitorViewModel;
        }
        catch
        {
            _logger.LogWarning("EnhancedLiveMonitorViewModel not available, progress will only be logged");
        }
    }

    public void ReportProgress(int workerId, string message, int percentComplete = -1)
    {
        _logger.LogInformation("[Worker {WorkerId}] {Message} ({Percent}%)",
            workerId, message, percentComplete);

        // Update task in database using a new DbContext instance
        Task.Run(async () =>
        {
            try
            {
                await using var context = await _contextFactory.CreateDbContextAsync();

                var task = await context.Tasks
                    .FirstOrDefaultAsync(t => t.AssignedWorkerId == workerId &&
                                        t.Status == Models.Enums.TaskItemStatus.InProgress &&
                                        !t.DeletedAt.HasValue);

                if (task != null)
                {
                    if (percentComplete >= 0 && percentComplete <= 100)
                    {
                        task.ProgressPercentage = percentComplete;
                    }

                    task.StatusMessage = message;

                    // Estimate completion time if we have progress
                    if (percentComplete > 0 && percentComplete < 100 && task.StartedAt.HasValue)
                    {
                        var elapsed = DateTime.UtcNow - task.StartedAt.Value;
                        var estimatedTotal = elapsed.TotalSeconds * 100.0 / percentComplete;
                        var remaining = estimatedTotal - elapsed.TotalSeconds;
                        task.EstimatedCompletionTime = DateTime.UtcNow.AddSeconds(remaining);
                    }

                    await context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to update task progress in database for worker {WorkerId}", workerId);
            }
        });

        if (_viewModel != null)
        {
            // Report to Live Monitor UI
            _viewModel.LogConversationMessage(workerId, message, isSent: false);
        }
    }

    public void ReportError(int workerId, string error)
    {
        _logger.LogError("[Worker {WorkerId}] ERROR: {Error}", workerId, error);

        if (_viewModel != null)
        {
            _viewModel.LogConversationMessage(workerId, $"❌ {error}", isSent: false);
        }
    }

    public void ReportCompletion(int workerId, string summary, string? outputPath = null)
    {
        var message = string.IsNullOrEmpty(outputPath)
            ? summary
            : $"{summary}\n📁 Output: {outputPath}";

        _logger.LogInformation("[Worker {WorkerId}] COMPLETED: {Summary}", workerId, summary);

        // Update task in database with completion info using a new DbContext instance
        Task.Run(async () =>
        {
            try
            {
                await using var context = await _contextFactory.CreateDbContextAsync();

                var task = await context.Tasks
                    .FirstOrDefaultAsync(t => t.AssignedWorkerId == workerId &&
                                        t.Status == Models.Enums.TaskItemStatus.InProgress &&
                                        !t.DeletedAt.HasValue);

                if (task != null)
                {
                    task.ProgressPercentage = 100;
                    task.StatusMessage = "Complete";
                    task.OutputPath = outputPath;
                    task.EstimatedCompletionTime = null; // Clear estimate
                    await context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to update task completion in database for worker {WorkerId}", workerId);
            }
        });

        if (_viewModel != null)
        {
            _viewModel.LogConversationMessage(workerId, message, isSent: false);
        }
    }
}
