using System;

namespace AICompanion.App.Services.Interfaces;

/// <summary>
/// Service for managing application theme (Light/Dark mode).
/// </summary>
public interface IThemeService
{
    /// <summary>
    /// Gets the current theme name.
    /// </summary>
    string CurrentTheme { get; }

    /// <summary>
    /// Event raised when theme changes.
    /// </summary>
    event EventHandler<string>? ThemeChanged;

    /// <summary>
    /// Sets the application theme.
    /// </summary>
    /// <param name="themeName">"Light" or "Dark"</param>
    void SetTheme(string themeName);

    /// <summary>
    /// Toggles between Light and Dark themes.
    /// </summary>
    void ToggleTheme();

    /// <summary>
    /// Loads the theme preference from user settings.
    /// </summary>
    Task LoadThemePreferenceAsync();

    /// <summary>
    /// Saves the current theme preference to user settings.
    /// </summary>
    Task SaveThemePreferenceAsync();
}
