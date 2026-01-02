namespace AICompanion.App.Services.Interfaces;

/// <summary>
/// Service interface for Windows toast notifications.
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Show simple toast notification.
    /// </summary>
    /// <param name="title">Notification title.</param>
    /// <param name="message">Notification body text.</param>
    void ShowToast(string title, string message);

    /// <summary>
    /// Show reminder notification with action button.
    /// </summary>
    /// <param name="title">Notification title.</param>
    /// <param name="message">Notification body text.</param>
    /// <param name="actionId">Action identifier for callback.</param>
    void ShowReminder(string title, string message, string actionId);

    /// <summary>
    /// Show error notification.
    /// </summary>
    /// <param name="title">Error title.</param>
    /// <param name="message">Error details.</param>
    void ShowError(string title, string message);

    /// <summary>
    /// Clear all pending notifications.
    /// </summary>
    void ClearAll();
}
