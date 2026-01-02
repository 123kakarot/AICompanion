using System.Collections.Concurrent;
using AICompanion.App.Data;
using AICompanion.App.Models;
using AICompanion.App.Models.Enums;
using AICompanion.App.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Services;

/// <summary>
/// Manages companion state, schedules, quiet hours, and message throttling.
/// </summary>
public class CompanionStateService : ICompanionStateService
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;
    private readonly ILogger<CompanionStateService> _logger;
    private readonly IConfiguration _configuration;

    private CompanionState? _state;
    private ScheduleConfiguration _scheduleConfig = new();
    private readonly ConcurrentDictionary<string, DateTime> _lastMessageTimes = new();

    public event Action<CompanionStatus>? StatusChanged;

    public CompanionStatus CurrentStatus => _state?.Status ?? CompanionStatus.Resting;

    public bool IsActive => CurrentStatus == CompanionStatus.Awake || CurrentStatus == CompanionStatus.Busy;

    public bool IsQuietHours
    {
        get
        {
            var now = TimeOnly.FromDateTime(DateTime.Now);
            var quietStart = _scheduleConfig.QuietStart;
            var quietEnd = _scheduleConfig.QuietEnd;

            // Handle overnight quiet hours (e.g., 10 PM to 7 AM)
            if (quietStart > quietEnd)
            {
                return now >= quietStart || now <= quietEnd;
            }

            return now >= quietStart && now <= quietEnd;
        }
    }

    public CompanionStateService(
        IDbContextFactory<AppDbContext> contextFactory,
        IConfiguration configuration,
        ILogger<CompanionStateService> logger)
    {
        _contextFactory = contextFactory;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task InitializeAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        // Load or create companion state
        _state = await context.CompanionStates
            .Include(c => c.Schedules.Where(s => s.IsActive))
            .FirstOrDefaultAsync();

        if (_state == null)
        {
            _state = new CompanionState
            {
                Name = _configuration["Companion:Name"] ?? "AICompanion",
                Status = CompanionStatus.Resting
            };
            context.CompanionStates.Add(_state);
            await context.SaveChangesAsync();
            _logger.LogInformation("Created new companion state: {Name}", _state.Name);
        }

        // Load schedule configuration from appsettings
        LoadScheduleConfigFromSettings();

        _logger.LogInformation(
            "Companion initialized: {Name}, Status: {Status}, QuietHours: {QuietStart}-{QuietEnd}",
            _state.Name, _state.Status, _scheduleConfig.QuietStart, _scheduleConfig.QuietEnd);
    }

    public async Task SetStatusAsync(CompanionStatus status)
    {
        if (_state == null)
        {
            await InitializeAsync();
        }

        await using var context = await _contextFactory.CreateDbContextAsync();

        var previousStatus = _state!.Status;
        _state.Status = status;

        if (status == CompanionStatus.Awake)
        {
            _state.LastWakeTime = DateTime.UtcNow;
        }
        else if (status == CompanionStatus.Resting)
        {
            _state.LastRestTime = DateTime.UtcNow;
        }

        context.CompanionStates.Update(_state);
        await context.SaveChangesAsync();
        _logger.LogInformation("Companion status changed: {Previous} -> {New}", previousStatus, status);

        // Raise event for UI updates
        StatusChanged?.Invoke(status);
    }

    public async Task RecordWakeTimeAsync(DateTime wakeTime)
    {
        if (_state == null)
        {
            await InitializeAsync();
        }

        await using var context = await _contextFactory.CreateDbContextAsync();
        _state!.LastWakeTime = wakeTime;
        context.CompanionStates.Update(_state);
        await context.SaveChangesAsync();
        _logger.LogDebug("Wake time recorded: {Time}", wakeTime);
    }

    public async Task RecordRestTimeAsync(DateTime restTime)
    {
        if (_state == null)
        {
            await InitializeAsync();
        }

        await using var context = await _contextFactory.CreateDbContextAsync();
        _state!.LastRestTime = restTime;
        context.CompanionStates.Update(_state);
        await context.SaveChangesAsync();
        _logger.LogDebug("Rest time recorded: {Time}", restTime);
    }

    public Task<bool> CanSendMessageAsync(string? userId = null)
    {
        // Check quiet hours
        if (IsQuietHours)
        {
            _logger.LogDebug("Message blocked: quiet hours");
            return Task.FromResult(false);
        }

        // Check companion status
        if (!IsActive)
        {
            _logger.LogDebug("Message blocked: companion not active");
            return Task.FromResult(false);
        }

        // Check anti-spam for specific user
        if (!string.IsNullOrEmpty(userId))
        {
            if (_lastMessageTimes.TryGetValue(userId, out var lastTime))
            {
                var elapsed = DateTime.UtcNow - lastTime;
                if (elapsed.TotalMinutes < _scheduleConfig.AntiSpamMinutes)
                {
                    _logger.LogDebug(
                        "Message blocked: anti-spam throttle for user {UserId}, {Minutes}min remaining",
                        userId, _scheduleConfig.AntiSpamMinutes - (int)elapsed.TotalMinutes);
                    return Task.FromResult(false);
                }
            }
        }

        return Task.FromResult(true);
    }

    public Task RecordMessageSentAsync(string userId)
    {
        _lastMessageTimes[userId] = DateTime.UtcNow;
        _logger.LogDebug("Message sent recorded for user: {UserId}", userId);
        return Task.CompletedTask;
    }

    public ScheduleConfiguration GetScheduleConfig()
    {
        return _scheduleConfig;
    }

    public async Task UpdateScheduleConfigAsync(ScheduleConfiguration config)
    {
        _scheduleConfig = config;

        // Update schedules in database
        if (_state != null)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            // Reload state with schedules
            var state = await context.CompanionStates
                .Include(c => c.Schedules)
                .FirstOrDefaultAsync(c => c.Id == _state.Id);

            if (state != null)
            {
                // Update or create wake schedule
                var wakeSchedule = state.Schedules.FirstOrDefault(s => s.Type == ScheduleType.WakeUp);
                if (wakeSchedule != null)
                {
                    wakeSchedule.CronExpression = config.WakeCron;
                }
                else
                {
                    state.Schedules.Add(new Schedule
                    {
                        Type = ScheduleType.WakeUp,
                        CronExpression = config.WakeCron,
                        Description = "Daily wake schedule",
                        IsActive = true,
                        CompanionId = state.Id
                    });
                }

                // Update or create rest schedule
                var restSchedule = state.Schedules.FirstOrDefault(s => s.Type == ScheduleType.Rest);
                if (restSchedule != null)
                {
                    restSchedule.CronExpression = config.RestCron;
                }
                else
                {
                    state.Schedules.Add(new Schedule
                    {
                        Type = ScheduleType.Rest,
                        CronExpression = config.RestCron,
                        Description = "Daily rest schedule",
                        IsActive = true,
                        CompanionId = state.Id
                    });
                }

                await context.SaveChangesAsync();
            }
        }

        _logger.LogInformation("Schedule configuration updated");
    }

    private void LoadScheduleConfigFromSettings()
    {
        var section = _configuration.GetSection("Companion");

        if (TimeOnly.TryParse(section["DefaultWakeTime"], out var wakeTime))
        {
            _scheduleConfig.WakeCron = $"0 {wakeTime.Minute} {wakeTime.Hour} ? * MON-FRI";
        }

        if (TimeOnly.TryParse(section["DefaultRestTime"], out var restTime))
        {
            _scheduleConfig.RestCron = $"0 {restTime.Minute} {restTime.Hour} ? * MON-FRI";
        }

        if (TimeOnly.TryParse(section["QuietStart"], out var quietStart))
        {
            _scheduleConfig.QuietStart = quietStart;
        }

        if (TimeOnly.TryParse(section["QuietEnd"], out var quietEnd))
        {
            _scheduleConfig.QuietEnd = quietEnd;
        }

        if (int.TryParse(section["AntiSpamMinutes"], out var antiSpam))
        {
            _scheduleConfig.AntiSpamMinutes = antiSpam;
        }
    }
}
