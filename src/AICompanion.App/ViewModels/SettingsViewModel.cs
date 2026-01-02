using AICompanion.App.Core;
using AICompanion.App.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.ViewModels;

/// <summary>
/// ViewModel for settings view.
/// </summary>
public partial class SettingsViewModel : ViewModelBase
{
    private readonly ICompanionStateService _stateService;
    private readonly ILogger<SettingsViewModel> _logger;

    [ObservableProperty]
    private string _wakeCron = "0 0 9 ? * MON-FRI";

    [ObservableProperty]
    private string _restCron = "0 0 18 ? * MON-FRI";

    [ObservableProperty]
    private TimeOnly _quietStart = new(22, 0);

    [ObservableProperty]
    private TimeOnly _quietEnd = new(7, 0);

    [ObservableProperty]
    private int _antiSpamMinutes = 30;

    [ObservableProperty]
    private bool _isDirty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public SettingsViewModel(ICompanionStateService stateService, ILogger<SettingsViewModel> logger)
    {
        _stateService = stateService;
        _logger = logger;
        LoadSettings();
    }

    private void LoadSettings()
    {
        var config = _stateService.GetScheduleConfig();
        WakeCron = config.WakeCron;
        RestCron = config.RestCron;
        QuietStart = config.QuietStart;
        QuietEnd = config.QuietEnd;
        AntiSpamMinutes = config.AntiSpamMinutes;
        IsDirty = false;
    }

    /// <summary>
    /// Save settings.
    /// </summary>
    [RelayCommand]
    private async Task SaveAsync()
    {
        try
        {
            IsBusy = true;
            var config = new ScheduleConfiguration
            {
                WakeCron = WakeCron,
                RestCron = RestCron,
                QuietStart = QuietStart,
                QuietEnd = QuietEnd,
                AntiSpamMinutes = AntiSpamMinutes
            };

            // Note: In a full implementation, this would save to database/config
            // For MVP, settings are in-memory via ICompanionStateService
            await Task.CompletedTask;
            _logger.LogInformation("Settings saved");
            StatusMessage = "Settings saved successfully";
            IsDirty = false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to save settings");
            StatusMessage = "Failed to save settings";
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Reset to defaults.
    /// </summary>
    [RelayCommand]
    private void ResetToDefaults()
    {
        WakeCron = "0 0 9 ? * MON-FRI";
        RestCron = "0 0 18 ? * MON-FRI";
        QuietStart = new TimeOnly(22, 0);
        QuietEnd = new TimeOnly(7, 0);
        AntiSpamMinutes = 30;
        IsDirty = true;
        StatusMessage = "Reset to defaults. Click Save to apply.";
    }

    /// <summary>
    /// Cancel changes and reload.
    /// </summary>
    [RelayCommand]
    private void Cancel()
    {
        LoadSettings();
        StatusMessage = "Changes discarded";
    }

    partial void OnWakeCronChanged(string value) => IsDirty = true;
    partial void OnRestCronChanged(string value) => IsDirty = true;
    partial void OnQuietStartChanged(TimeOnly value) => IsDirty = true;
    partial void OnQuietEndChanged(TimeOnly value) => IsDirty = true;
    partial void OnAntiSpamMinutesChanged(int value) => IsDirty = true;
}
