using AICompanion.App.Models.Enums;

namespace AICompanion.App.Services.Interfaces;

/// <summary>
/// Service interface for managing companion state, schedules, and messaging throttling.
/// </summary>
public interface ICompanionStateService
{
    /// <summary>
    /// Event raised when companion status changes.
    /// </summary>
    event Action<CompanionStatus>? StatusChanged;

    /// <summary>
    /// Current companion status.
    /// </summary>
    CompanionStatus CurrentStatus { get; }

    /// <summary>
    /// Whether the companion is currently active (Awake or Busy).
    /// </summary>
    bool IsActive { get; }

    /// <summary>
    /// Whether the current time is within quiet hours.
    /// </summary>
    bool IsQuietHours { get; }

    /// <summary>
    /// Set companion status.
    /// </summary>
    Task SetStatusAsync(CompanionStatus status);

    /// <summary>
    /// Record wake time for the companion.
    /// </summary>
    Task RecordWakeTimeAsync(DateTime wakeTime);

    /// <summary>
    /// Record rest time for the companion.
    /// </summary>
    Task RecordRestTimeAsync(DateTime restTime);

    /// <summary>
    /// Check if a message can be sent (anti-spam throttling).
    /// </summary>
    /// <param name="userId">Zalo user ID to check throttle for.</param>
    /// <returns>True if message can be sent, false if throttled.</returns>
    Task<bool> CanSendMessageAsync(string? userId = null);

    /// <summary>
    /// Record that a message was sent (for anti-spam tracking).
    /// </summary>
    /// <param name="userId">Zalo user ID that received the message.</param>
    Task RecordMessageSentAsync(string userId);

    /// <summary>
    /// Get schedule configuration.
    /// </summary>
    ScheduleConfiguration GetScheduleConfig();

    /// <summary>
    /// Update schedule configuration.
    /// </summary>
    Task UpdateScheduleConfigAsync(ScheduleConfiguration config);

    /// <summary>
    /// Initialize the companion state from database.
    /// </summary>
    Task InitializeAsync();
}

/// <summary>
/// Schedule configuration for companion wake/rest cycles.
/// </summary>
public class ScheduleConfiguration
{
    /// <summary>Cron expression for wake schedule (default: 9 AM weekdays).</summary>
    public string WakeCron { get; set; } = "0 0 9 ? * MON-FRI";

    /// <summary>Cron expression for rest schedule (default: 6 PM weekdays).</summary>
    public string RestCron { get; set; } = "0 0 18 ? * MON-FRI";

    /// <summary>Quiet hours start time (default: 10 PM).</summary>
    public TimeOnly QuietStart { get; set; } = new(22, 0);

    /// <summary>Quiet hours end time (default: 7 AM).</summary>
    public TimeOnly QuietEnd { get; set; } = new(7, 0);

    /// <summary>Minimum minutes between messages to same user (anti-spam).</summary>
    public int AntiSpamMinutes { get; set; } = 30;

    /// <summary>Hours between proactive check-ins.</summary>
    public int CheckInIntervalHours { get; set; } = 2;

    /// <summary>Daily summary time (default: 8 PM).</summary>
    public TimeOnly DailySummaryTime { get; set; } = new(20, 0);
}
