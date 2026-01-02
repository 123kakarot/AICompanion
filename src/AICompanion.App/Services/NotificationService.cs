using AICompanion.App.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Toolkit.Uwp.Notifications;

namespace AICompanion.App.Services;

/// <summary>
/// Windows toast notification service using UWP notifications.
/// </summary>
public class NotificationService : INotificationService
{
    private readonly ILogger<NotificationService> _logger;
    private const string AppName = "AICompanion";

    public NotificationService(ILogger<NotificationService> logger)
    {
        _logger = logger;
    }

    public void ShowToast(string title, string message)
    {
        try
        {
            new ToastContentBuilder()
                .AddText(title)
                .AddText(message)
                .AddAttributionText(AppName)
                .Show();

            _logger.LogDebug("Toast notification shown: {Title}", title);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to show toast notification");
        }
    }

    public void ShowReminder(string title, string message, string actionId)
    {
        try
        {
            new ToastContentBuilder()
                .AddText(title)
                .AddText(message)
                .AddAttributionText(AppName)
                .AddButton(new ToastButton()
                    .SetContent("Open")
                    .AddArgument("action", actionId))
                .AddButton(new ToastButton()
                    .SetContent("Dismiss")
                    .SetDismissActivation())
                .Show();

            _logger.LogDebug("Reminder notification shown: {Title}, Action: {ActionId}", title, actionId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to show reminder notification");
        }
    }

    public void ShowError(string title, string message)
    {
        try
        {
            new ToastContentBuilder()
                .AddText($"[Error] {title}")
                .AddText(message)
                .AddAttributionText(AppName)
                .SetToastScenario(ToastScenario.Alarm)
                .Show();

            _logger.LogDebug("Error notification shown: {Title}", title);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to show error notification");
        }
    }

    public void ClearAll()
    {
        try
        {
            ToastNotificationManagerCompat.History.Clear();
            _logger.LogDebug("All notifications cleared");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to clear notifications");
        }
    }
}
