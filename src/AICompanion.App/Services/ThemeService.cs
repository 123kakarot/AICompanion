using System;
using System.IO;
using System.Windows;
using AICompanion.App.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Services;

/// <summary>
/// Service for managing application theme (Light/Dark mode).
/// </summary>
public class ThemeService : IThemeService
{
    private readonly ILogger<ThemeService> _logger;
    private string _currentTheme = "Light";
    private const string ThemePreferenceFile = "theme.pref";

    public event EventHandler<string>? ThemeChanged;

    public string CurrentTheme => _currentTheme;

    public ThemeService(ILogger<ThemeService> logger)
    {
        _logger = logger;
    }

    public void SetTheme(string themeName)
    {
        if (themeName != "Light" && themeName != "Dark")
        {
            _logger.LogWarning("Invalid theme name: {ThemeName}. Using Light theme.", themeName);
            themeName = "Light";
        }

        if (_currentTheme == themeName)
        {
            _logger.LogDebug("Theme already set to {ThemeName}", themeName);
            return;
        }

        try
        {
            // Get the application resource dictionaries
            var appResources = Application.Current.Resources;

            // Find and remove old theme dictionary
            ResourceDictionary? oldTheme = null;
            foreach (var dict in appResources.MergedDictionaries)
            {
                var source = dict.Source?.ToString() ?? "";
                if (source.Contains("LightTheme.xaml") || source.Contains("DarkTheme.xaml"))
                {
                    oldTheme = dict;
                    break;
                }
            }

            if (oldTheme != null)
            {
                appResources.MergedDictionaries.Remove(oldTheme);
            }

            // Add new theme dictionary
            var themeUri = new Uri($"/AICompanion;component/Resources/Themes/{themeName}Theme.xaml", UriKind.Relative);
            var newTheme = new ResourceDictionary { Source = themeUri };
            appResources.MergedDictionaries.Insert(0, newTheme);

            _currentTheme = themeName;
            _logger.LogInformation("Theme changed to {ThemeName}", themeName);

            // Raise event
            ThemeChanged?.Invoke(this, themeName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting theme to {ThemeName}", themeName);
        }
    }

    public void ToggleTheme()
    {
        var newTheme = _currentTheme == "Light" ? "Dark" : "Light";
        SetTheme(newTheme);
    }

    public async Task LoadThemePreferenceAsync()
    {
        try
        {
            var appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "AICompanion"
            );

            var preferencePath = Path.Combine(appDataPath, ThemePreferenceFile);

            if (File.Exists(preferencePath))
            {
                var theme = await File.ReadAllTextAsync(preferencePath);
                SetTheme(theme.Trim());
                _logger.LogInformation("Loaded theme preference: {Theme}", theme);
            }
            else
            {
                _logger.LogDebug("No theme preference file found, using default");
                SetTheme("Light");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading theme preference");
            SetTheme("Light");
        }
    }

    public async Task SaveThemePreferenceAsync()
    {
        try
        {
            var appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "AICompanion"
            );

            Directory.CreateDirectory(appDataPath);

            var preferencePath = Path.Combine(appDataPath, ThemePreferenceFile);
            await File.WriteAllTextAsync(preferencePath, _currentTheme);

            _logger.LogInformation("Saved theme preference: {Theme}", _currentTheme);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving theme preference");
        }
    }
}
