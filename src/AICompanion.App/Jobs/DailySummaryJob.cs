using AICompanion.App.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Quartz;

namespace AICompanion.App.Jobs;

/// <summary>
/// Job that generates a daily summary at the end of the work day.
/// </summary>
[DisallowConcurrentExecution]
public class DailySummaryJob : IJob
{
    private readonly ICompanionStateService _stateService;
    private readonly INotificationService _notificationService;
    private readonly ILogger<DailySummaryJob> _logger;

    public DailySummaryJob(
        ICompanionStateService stateService,
        INotificationService notificationService,
        ILogger<DailySummaryJob> logger)
    {
        _stateService = stateService;
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        try
        {
            // Skip if in quiet hours
            if (_stateService.IsQuietHours)
            {
                _logger.LogDebug("DailySummaryJob skipped: quiet hours");
                return;
            }

            _logger.LogInformation("DailySummaryJob executing - generating daily summary");

            // Note: Full summary generation will be implemented in Phase 6 (AI Companion Brain)
            // For now, show a simple reminder notification
            _notificationService.ShowReminder(
                "Daily Summary",
                "Here's your daily wrap-up. Click to view completed tasks and tomorrow's priorities.",
                "daily-summary");

            await Task.CompletedTask; // Placeholder for future async operations

            _logger.LogInformation("DailySummaryJob completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "DailySummaryJob failed");
            // Don't rethrow - summary failures shouldn't crash the scheduler
        }
    }
}
