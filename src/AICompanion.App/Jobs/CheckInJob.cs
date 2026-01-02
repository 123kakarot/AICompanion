using AICompanion.App.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Quartz;

namespace AICompanion.App.Jobs;

/// <summary>
/// Job that performs proactive check-ins with the user.
/// Only executes when companion is active and not in quiet hours.
/// </summary>
[DisallowConcurrentExecution]
public class CheckInJob : IJob
{
    private readonly ICompanionStateService _stateService;
    private readonly INotificationService _notificationService;
    private readonly ILogger<CheckInJob> _logger;

    public CheckInJob(
        ICompanionStateService stateService,
        INotificationService notificationService,
        ILogger<CheckInJob> logger)
    {
        _stateService = stateService;
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        try
        {
            // Skip if not active or in quiet hours
            if (!_stateService.IsActive)
            {
                _logger.LogDebug("CheckInJob skipped: companion not active");
                return;
            }

            if (_stateService.IsQuietHours)
            {
                _logger.LogDebug("CheckInJob skipped: quiet hours");
                return;
            }

            // Check anti-spam throttle
            if (!await _stateService.CanSendMessageAsync())
            {
                _logger.LogDebug("CheckInJob skipped: anti-spam throttle");
                return;
            }

            _logger.LogInformation("CheckInJob executing - performing proactive check-in");

            // Show notification for check-in
            // Note: Full check-in logic will be implemented in Phase 6 (AI Companion Brain)
            _notificationService.ShowReminder(
                "Check-in Time",
                "How are things going? Let me know if you need any help!",
                "checkin");

            _logger.LogInformation("CheckInJob completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CheckInJob failed");
            // Don't rethrow - check-in failures shouldn't crash the scheduler
        }
    }
}
