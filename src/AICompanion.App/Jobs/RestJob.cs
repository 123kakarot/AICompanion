using AICompanion.App.Models.Enums;
using AICompanion.App.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Quartz;

namespace AICompanion.App.Jobs;

/// <summary>
/// Job that puts the companion to rest on schedule.
/// </summary>
[DisallowConcurrentExecution]
public class RestJob : IJob
{
    private readonly ICompanionStateService _stateService;
    private readonly INotificationService _notificationService;
    private readonly ILogger<RestJob> _logger;

    public RestJob(
        ICompanionStateService stateService,
        INotificationService notificationService,
        ILogger<RestJob> logger)
    {
        _stateService = stateService;
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        try
        {
            _logger.LogInformation("RestJob executing - companion going to rest");

            await _stateService.SetStatusAsync(CompanionStatus.Resting);
            await _stateService.RecordRestTimeAsync(DateTime.UtcNow);

            _notificationService.ShowToast("Good Night!", "Your AI companion is now resting. See you tomorrow!");

            _logger.LogInformation("RestJob completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "RestJob failed");
            throw new JobExecutionException(ex, refireImmediately: false);
        }
    }
}
