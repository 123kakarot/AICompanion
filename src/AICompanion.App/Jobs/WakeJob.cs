using AICompanion.App.Models.Enums;
using AICompanion.App.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Quartz;

namespace AICompanion.App.Jobs;

/// <summary>
/// Job that wakes the companion on schedule.
/// </summary>
[DisallowConcurrentExecution]
public class WakeJob : IJob
{
    private readonly ICompanionStateService _stateService;
    private readonly INotificationService _notificationService;
    private readonly ILogger<WakeJob> _logger;

    public WakeJob(
        ICompanionStateService stateService,
        INotificationService notificationService,
        ILogger<WakeJob> logger)
    {
        _stateService = stateService;
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        try
        {
            _logger.LogInformation("WakeJob executing - companion waking up");

            await _stateService.SetStatusAsync(CompanionStatus.Awake);
            await _stateService.RecordWakeTimeAsync(DateTime.UtcNow);

            _notificationService.ShowToast("Good Morning!", "Your AI companion is now awake and ready to help.");

            _logger.LogInformation("WakeJob completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "WakeJob failed");
            throw new JobExecutionException(ex, refireImmediately: false);
        }
    }
}
