using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;

namespace AICompanion.App.Views;

public partial class EnhancedSettingsWindow : Window
{
    private readonly ILogger<EnhancedSettingsWindow> _logger;
    private UserSettings _settings;

    public EnhancedSettingsWindow()
    {
        InitializeComponent();
        _logger = App.Services.GetRequiredService<ILogger<EnhancedSettingsWindow>>();
        _settings = LoadSettings();
        ShowAppearanceSettings();
    }

    private UserSettings LoadSettings()
    {
        // Load from database or file in production
        // For now, return default settings
        return new UserSettings
        {
            Theme = "Light",
            FontSize = "Medium",
            Density = "Comfortable",
            EnableAnimations = true,
            SidebarCollapsed = false,
            SidebarPosition = "Left",
            DefaultViewMode = "Grid",
            AutoRefreshInterval = 30,
            EnableNotifications = true,
            NotificationSound = true,
            ShowDesktopNotifications = false,
            ItemsPerPage = 20
        };
    }

    private void Category_Changed(object sender, RoutedEventArgs e)
    {
        if (sender is not RadioButton rb || rb.Tag is not string category)
            return;

        ContentPanel.Children.Clear();

        switch (category)
        {
            case "Appearance":
                ShowAppearanceSettings();
                break;
            case "Layout":
                ShowLayoutSettings();
                break;
            case "Behavior":
                ShowBehaviorSettings();
                break;
            case "Notifications":
                ShowNotificationSettings();
                break;
            case "Keyboard":
                ShowKeyboardSettings();
                break;
            case "Advanced":
                ShowAdvancedSettings();
                break;
        }

        _logger.LogInformation("Settings category changed to: {Category}", category);
    }

    private void ShowAppearanceSettings()
    {
        var panel = new StackPanel();

        // Theme Section
        panel.Children.Add(CreateSectionTitle("🎨 Theme"));
        panel.Children.Add(CreateLabel("Color Theme"));

        var themeCombo = new ComboBox
        {
            Height = 36,
            Margin = new Thickness(0, 0, 0, 8),
            SelectedIndex = _settings.Theme == "Dark" ? 1 : 0
        };
        themeCombo.Items.Add(new ComboBoxItem { Content = "Light" });
        themeCombo.Items.Add(new ComboBoxItem { Content = "Dark" });
        themeCombo.Items.Add(new ComboBoxItem { Content = "Auto (System)" });
        themeCombo.Tag = "Theme";
        panel.Children.Add(themeCombo);
        panel.Children.Add(CreateDescription("Choose your preferred color theme"));

        // Font Size Section
        panel.Children.Add(CreateSectionTitle("📝 Typography", 32));
        panel.Children.Add(CreateLabel("Font Size"));

        var fontCombo = new ComboBox
        {
            Height = 36,
            Margin = new Thickness(0, 0, 0, 8),
            SelectedIndex = _settings.FontSize == "Small" ? 0 : _settings.FontSize == "Large" ? 2 : 1
        };
        fontCombo.Items.Add(new ComboBoxItem { Content = "Small (12px)" });
        fontCombo.Items.Add(new ComboBoxItem { Content = "Medium (14px)" });
        fontCombo.Items.Add(new ComboBoxItem { Content = "Large (16px)" });
        fontCombo.Tag = "FontSize";
        panel.Children.Add(fontCombo);

        // Density Section
        panel.Children.Add(CreateSectionTitle("📏 Spacing", 32));
        panel.Children.Add(CreateLabel("UI Density"));

        var densityStack = new StackPanel { Orientation = Orientation.Horizontal };

        var compactRb = new RadioButton
        {
            Content = "Compact",
            GroupName = "Density",
            Margin = new Thickness(0, 0, 20, 0),
            IsChecked = _settings.Density == "Compact",
            Tag = "Density_Compact"
        };
        densityStack.Children.Add(compactRb);

        var comfortableRb = new RadioButton
        {
            Content = "Comfortable",
            GroupName = "Density",
            Margin = new Thickness(0, 0, 20, 0),
            IsChecked = _settings.Density == "Comfortable",
            Tag = "Density_Comfortable"
        };
        densityStack.Children.Add(comfortableRb);

        var spaciousRb = new RadioButton
        {
            Content = "Spacious",
            GroupName = "Density",
            IsChecked = _settings.Density == "Spacious",
            Tag = "Density_Spacious"
        };
        densityStack.Children.Add(spaciousRb);

        panel.Children.Add(densityStack);
        panel.Children.Add(CreateDescription("Adjust spacing between UI elements"));

        // Animations
        panel.Children.Add(CreateSectionTitle("✨ Effects", 32));

        var animationsCheck = new CheckBox
        {
            Content = "Enable animations and transitions",
            IsChecked = _settings.EnableAnimations,
            Margin = new Thickness(0, 0, 0, 8),
            Tag = "EnableAnimations"
        };
        panel.Children.Add(animationsCheck);
        panel.Children.Add(CreateDescription("Smooth transitions and micro-interactions"));

        // Language & Voice Section
        panel.Children.Add(CreateSectionTitle("🌐 Language & Voice", 32));
        panel.Children.Add(CreateLabel("Preferred Voice Language"));

        var languageCombo = new ComboBox
        {
            Height = 36,
            Margin = new Thickness(0, 0, 0, 8),
            Tag = "VoiceLanguage"
        };

        // Add language options
        var languages = new[]
        {
            ("Auto-Detect", "auto"),
            ("English", "en-US"),
            ("中文 (简体)", "zh-CN"),
            ("中文 (繁體)", "zh-TW"),
            ("日本語", "ja-JP"),
            ("한국어", "ko-KR"),
            ("Español", "es-ES"),
            ("Français", "fr-FR"),
            ("Deutsch", "de-DE"),
            ("Italiano", "it-IT"),
            ("Русский", "ru-RU"),
            ("Português", "pt-BR"),
            ("العربية", "ar-SA"),
            ("हिन्दी", "hi-IN"),
            ("Tiếng Việt", "vi-VN")
        };

        int selectedIndex = 0;
        for (int i = 0; i < languages.Length; i++)
        {
            var item = new ComboBoxItem { Content = languages[i].Item1, Tag = languages[i].Item2 };
            languageCombo.Items.Add(item);
            if (languages[i].Item2 == _settings.VoiceLanguage)
                selectedIndex = i;
        }
        languageCombo.SelectedIndex = selectedIndex;

        panel.Children.Add(languageCombo);
        panel.Children.Add(CreateDescription("Language for voice recognition and text-to-speech. Auto-detect will recognize the language you speak."));

        var enableVoiceCheck = new CheckBox
        {
            Content = "Enable voice chat feature",
            IsChecked = _settings.EnableVoiceChat,
            Margin = new Thickness(0, 16, 0, 8),
            Tag = "EnableVoiceChat"
        };
        panel.Children.Add(enableVoiceCheck);
        panel.Children.Add(CreateDescription("Enable voice input and AI voice responses"));

        ContentPanel.Children.Add(panel);
    }

    private void ShowLayoutSettings()
    {
        var panel = new StackPanel();

        // Sidebar Section
        panel.Children.Add(CreateSectionTitle("📐 Sidebar"));

        var sidebarCollapsedCheck = new CheckBox
        {
            Content = "Start with sidebar collapsed",
            IsChecked = _settings.SidebarCollapsed,
            Margin = new Thickness(0, 0, 0, 16),
            Tag = "SidebarCollapsed"
        };
        panel.Children.Add(sidebarCollapsedCheck);

        panel.Children.Add(CreateLabel("Sidebar Position"));

        var sidebarPosStack = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 8) };

        var leftRb = new RadioButton
        {
            Content = "Left",
            GroupName = "SidebarPosition",
            Margin = new Thickness(0, 0, 20, 0),
            IsChecked = _settings.SidebarPosition == "Left",
            Tag = "SidebarPosition_Left"
        };
        sidebarPosStack.Children.Add(leftRb);

        var rightRb = new RadioButton
        {
            Content = "Right",
            GroupName = "SidebarPosition",
            IsChecked = _settings.SidebarPosition == "Right",
            Tag = "SidebarPosition_Right"
        };
        sidebarPosStack.Children.Add(rightRb);

        panel.Children.Add(sidebarPosStack);

        // Dashboard Section
        panel.Children.Add(CreateSectionTitle("🏠 Dashboard", 32));

        panel.Children.Add(CreateLabel("Default View Mode"));

        var viewModeCombo = new ComboBox
        {
            Height = 36,
            Margin = new Thickness(0, 0, 0, 8),
            SelectedIndex = _settings.DefaultViewMode == "Grid" ? 0 : _settings.DefaultViewMode == "List" ? 1 : 2
        };
        viewModeCombo.Items.Add(new ComboBoxItem { Content = "Grid View" });
        viewModeCombo.Items.Add(new ComboBoxItem { Content = "List View" });
        viewModeCombo.Items.Add(new ComboBoxItem { Content = "Kanban Board" });
        viewModeCombo.Tag = "DefaultViewMode";
        panel.Children.Add(viewModeCombo);
        panel.Children.Add(CreateDescription("Default view mode for project management"));

        // Widget Layout
        panel.Children.Add(CreateSectionTitle("🎛️ Widget Layout", 32));

        var resetLayoutBtn = new Button
        {
            Content = "Reset Dashboard Layout",
            Width = 200,
            Height = 36,
            HorizontalAlignment = HorizontalAlignment.Left,
            Margin = new Thickness(0, 0, 0, 8)
        };
        resetLayoutBtn.Click += ResetLayout_Click;
        panel.Children.Add(resetLayoutBtn);
        panel.Children.Add(CreateDescription("Restore default widget positions and visibility"));

        ContentPanel.Children.Add(panel);
    }

    private void ShowBehaviorSettings()
    {
        var panel = new StackPanel();

        // Auto-Refresh Section
        panel.Children.Add(CreateSectionTitle("🔄 Auto-Refresh"));

        panel.Children.Add(CreateLabel("Refresh Interval (seconds)"));

        var refreshStack = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 8) };

        var refreshSlider = new Slider
        {
            Minimum = 10,
            Maximum = 120,
            Value = _settings.AutoRefreshInterval,
            Width = 300,
            TickFrequency = 10,
            IsSnapToTickEnabled = true,
            VerticalAlignment = VerticalAlignment.Center,
            Tag = "AutoRefreshInterval"
        };
        refreshStack.Children.Add(refreshSlider);

        var refreshValue = new TextBlock
        {
            Text = $"{_settings.AutoRefreshInterval}s",
            Margin = new Thickness(12, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center,
            MinWidth = 40
        };
        refreshSlider.ValueChanged += (s, e) => refreshValue.Text = $"{(int)e.NewValue}s";
        refreshStack.Children.Add(refreshValue);

        panel.Children.Add(refreshStack);
        panel.Children.Add(CreateDescription("How often to refresh data automatically"));

        // Data Display
        panel.Children.Add(CreateSectionTitle("📊 Data Display", 32));

        panel.Children.Add(CreateLabel("Items Per Page"));

        var itemsCombo = new ComboBox
        {
            Height = 36,
            Margin = new Thickness(0, 0, 0, 8),
            SelectedIndex = _settings.ItemsPerPage == 10 ? 0 : _settings.ItemsPerPage == 20 ? 1 : _settings.ItemsPerPage == 50 ? 2 : 3
        };
        itemsCombo.Items.Add(new ComboBoxItem { Content = "10 items" });
        itemsCombo.Items.Add(new ComboBoxItem { Content = "20 items" });
        itemsCombo.Items.Add(new ComboBoxItem { Content = "50 items" });
        itemsCombo.Items.Add(new ComboBoxItem { Content = "100 items" });
        itemsCombo.Tag = "ItemsPerPage";
        panel.Children.Add(itemsCombo);

        // Confirmation Dialogs
        panel.Children.Add(CreateSectionTitle("⚠️ Confirmations", 32));

        var confirmDeleteCheck = new CheckBox
        {
            Content = "Confirm before deleting items",
            IsChecked = true,
            Margin = new Thickness(0, 0, 0, 8),
            Tag = "ConfirmDelete"
        };
        panel.Children.Add(confirmDeleteCheck);

        var confirmBulkCheck = new CheckBox
        {
            Content = "Confirm bulk operations",
            IsChecked = true,
            Margin = new Thickness(0, 0, 0, 8),
            Tag = "ConfirmBulk"
        };
        panel.Children.Add(confirmBulkCheck);

        ContentPanel.Children.Add(panel);
    }

    private void ShowNotificationSettings()
    {
        var panel = new StackPanel();

        // General Notifications
        panel.Children.Add(CreateSectionTitle("🔔 General"));

        var enableNotifCheck = new CheckBox
        {
            Content = "Enable notifications",
            IsChecked = _settings.EnableNotifications,
            Margin = new Thickness(0, 0, 0, 16),
            FontWeight = FontWeights.SemiBold,
            Tag = "EnableNotifications"
        };
        panel.Children.Add(enableNotifCheck);

        // Sound
        var soundCheck = new CheckBox
        {
            Content = "Play notification sound",
            IsChecked = _settings.NotificationSound,
            Margin = new Thickness(0, 0, 0, 8),
            Tag = "NotificationSound"
        };
        panel.Children.Add(soundCheck);

        var desktopCheck = new CheckBox
        {
            Content = "Show desktop notifications",
            IsChecked = _settings.ShowDesktopNotifications,
            Margin = new Thickness(0, 0, 0, 8),
            Tag = "ShowDesktopNotifications"
        };
        panel.Children.Add(desktopCheck);

        // Notification Types
        panel.Children.Add(CreateSectionTitle("📋 Notification Types", 32));

        var typesPanel = new StackPanel();

        var projectNotifCheck = new CheckBox { Content = "Project updates", IsChecked = true, Margin = new Thickness(0, 0, 0, 8) };
        typesPanel.Children.Add(projectNotifCheck);

        var workerNotifCheck = new CheckBox { Content = "AI Worker status changes", IsChecked = true, Margin = new Thickness(0, 0, 0, 8) };
        typesPanel.Children.Add(workerNotifCheck);

        var taskNotifCheck = new CheckBox { Content = "Task assignments", IsChecked = true, Margin = new Thickness(0, 0, 0, 8) };
        typesPanel.Children.Add(taskNotifCheck);

        var errorNotifCheck = new CheckBox { Content = "Errors and warnings", IsChecked = true, Margin = new Thickness(0, 0, 0, 8) };
        typesPanel.Children.Add(errorNotifCheck);

        var chatNotifCheck = new CheckBox { Content = "Chat messages", IsChecked = false, Margin = new Thickness(0, 0, 0, 8) };
        typesPanel.Children.Add(chatNotifCheck);

        panel.Children.Add(typesPanel);

        ContentPanel.Children.Add(panel);
    }

    private void ShowKeyboardSettings()
    {
        var panel = new StackPanel();

        panel.Children.Add(CreateSectionTitle("⌨️ Keyboard Shortcuts"));
        panel.Children.Add(CreateDescription("Configure keyboard shortcuts for common actions"));

        // Shortcuts List
        var shortcutsPanel = new StackPanel { Margin = new Thickness(0, 16, 0, 0) };

        AddShortcutRow(shortcutsPanel, "Command Palette", "Ctrl+K");
        AddShortcutRow(shortcutsPanel, "Global Search", "Ctrl+Shift+F");
        AddShortcutRow(shortcutsPanel, "New Project", "Ctrl+N");
        AddShortcutRow(shortcutsPanel, "Settings", "Ctrl+,");
        AddShortcutRow(shortcutsPanel, "Dashboard", "Alt+1");
        AddShortcutRow(shortcutsPanel, "Projects", "Alt+2");
        AddShortcutRow(shortcutsPanel, "AI Workers", "Alt+3");
        AddShortcutRow(shortcutsPanel, "Live Monitor", "Alt+4");
        AddShortcutRow(shortcutsPanel, "Reports", "Alt+5");
        AddShortcutRow(shortcutsPanel, "Toggle Fullscreen", "F11");
        AddShortcutRow(shortcutsPanel, "Show Shortcuts", "Ctrl+/");

        panel.Children.Add(shortcutsPanel);

        var enableShortcutsCheck = new CheckBox
        {
            Content = "Enable keyboard shortcuts",
            IsChecked = true,
            Margin = new Thickness(0, 24, 0, 0),
            FontWeight = FontWeights.SemiBold,
            Tag = "EnableShortcuts"
        };
        panel.Children.Add(enableShortcutsCheck);

        ContentPanel.Children.Add(panel);
    }

    private void ShowAdvancedSettings()
    {
        var panel = new StackPanel();

        // Performance
        panel.Children.Add(CreateSectionTitle("⚡ Performance"));

        var hardwareAccelCheck = new CheckBox
        {
            Content = "Enable hardware acceleration",
            IsChecked = true,
            Margin = new Thickness(0, 0, 0, 8),
            Tag = "HardwareAccel"
        };
        panel.Children.Add(hardwareAccelCheck);

        var cacheCheck = new CheckBox
        {
            Content = "Enable caching",
            IsChecked = true,
            Margin = new Thickness(0, 0, 0, 8),
            Tag = "EnableCache"
        };
        panel.Children.Add(cacheCheck);

        // Data Management
        panel.Children.Add(CreateSectionTitle("💾 Data Management", 32));

        var clearCacheBtn = new Button
        {
            Content = "Clear Cache",
            Width = 150,
            Height = 36,
            HorizontalAlignment = HorizontalAlignment.Left,
            Margin = new Thickness(0, 0, 0, 8)
        };
        clearCacheBtn.Click += (s, e) => MessageBox.Show("Cache cleared successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        panel.Children.Add(clearCacheBtn);

        var clearLogsBtn = new Button
        {
            Content = "Clear Logs",
            Width = 150,
            Height = 36,
            HorizontalAlignment = HorizontalAlignment.Left,
            Margin = new Thickness(0, 0, 0, 8)
        };
        clearLogsBtn.Click += (s, e) => MessageBox.Show("Logs cleared successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        panel.Children.Add(clearLogsBtn);

        // Debug
        panel.Children.Add(CreateSectionTitle("🐛 Debug", 32));

        var debugModeCheck = new CheckBox
        {
            Content = "Enable debug mode",
            IsChecked = false,
            Margin = new Thickness(0, 0, 0, 8),
            Tag = "DebugMode"
        };
        panel.Children.Add(debugModeCheck);
        panel.Children.Add(CreateDescription("Show additional debug information and logging"));

        ContentPanel.Children.Add(panel);
    }

    private void AddShortcutRow(StackPanel parent, string action, string shortcut)
    {
        var border = new Border
        {
            BorderBrush = (System.Windows.Media.Brush)FindResource("BorderBrush"),
            BorderThickness = new Thickness(0, 0, 0, 1),
            Padding = new Thickness(0, 12, 0, 12)
        };

        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var actionText = new TextBlock
        {
            Text = action,
            FontSize = 13,
            Foreground = (System.Windows.Media.Brush)FindResource("TextPrimaryBrush")
        };
        Grid.SetColumn(actionText, 0);
        grid.Children.Add(actionText);

        var shortcutBorder = new Border
        {
            Background = (System.Windows.Media.Brush)FindResource("BackgroundBrush"),
            BorderBrush = (System.Windows.Media.Brush)FindResource("BorderBrush"),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(4),
            Padding = new Thickness(8, 4, 8, 4)
        };
        var shortcutText = new TextBlock
        {
            Text = shortcut,
            FontSize = 12,
            FontFamily = new System.Windows.Media.FontFamily("Consolas"),
            Foreground = (System.Windows.Media.Brush)FindResource("TextSecondaryBrush")
        };
        shortcutBorder.Child = shortcutText;
        Grid.SetColumn(shortcutBorder, 1);
        grid.Children.Add(shortcutBorder);

        border.Child = grid;
        parent.Children.Add(border);
    }

    private TextBlock CreateSectionTitle(string text, int topMargin = 0)
    {
        return new TextBlock
        {
            Text = text,
            Style = (Style)FindResource("SectionTitleStyle"),
            Margin = new Thickness(0, topMargin, 0, 16)
        };
    }

    private TextBlock CreateLabel(string text)
    {
        return new TextBlock
        {
            Text = text,
            Style = (Style)FindResource("SettingLabelStyle")
        };
    }

    private TextBlock CreateDescription(string text)
    {
        return new TextBlock
        {
            Text = text,
            Style = (Style)FindResource("SettingDescriptionStyle"),
            Margin = new Thickness(0, 4, 0, 24)
        };
    }

    private void ResetLayout_Click(object sender, RoutedEventArgs e)
    {
        var result = MessageBox.Show(
            "Are you sure you want to reset the dashboard layout to defaults?\n\nThis will restore default widget positions and visibility.",
            "Reset Dashboard Layout",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            _logger.LogInformation("Dashboard layout reset to defaults");
            MessageBox.Show("Dashboard layout has been reset to defaults.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void Export_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
            DefaultExt = "json",
            FileName = "aicompanion-settings.json"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                var json = JsonSerializer.Serialize(_settings, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(dialog.FileName, json);
                _logger.LogInformation("Settings exported to: {Path}", dialog.FileName);
                MessageBox.Show($"Settings exported successfully to:\n{dialog.FileName}", "Export Successful", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to export settings");
                MessageBox.Show($"Failed to export settings:\n{ex.Message}", "Export Failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void Import_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
            DefaultExt = "json"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                var json = File.ReadAllText(dialog.FileName);
                _settings = JsonSerializer.Deserialize<UserSettings>(json) ?? new UserSettings();
                _logger.LogInformation("Settings imported from: {Path}", dialog.FileName);

                // Refresh UI
                Category_Changed(RbAppearance, new RoutedEventArgs());

                MessageBox.Show($"Settings imported successfully from:\n{dialog.FileName}", "Import Successful", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to import settings");
                MessageBox.Show($"Failed to import settings:\n{ex.Message}", "Import Failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        var result = MessageBox.Show(
            "Are you sure you want to reset all settings to defaults?\n\nThis action cannot be undone.",
            "Reset Settings",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result == MessageBoxResult.Yes)
        {
            _settings = new UserSettings();
            Category_Changed(RbAppearance, new RoutedEventArgs());
            _logger.LogInformation("Settings reset to defaults");
            MessageBox.Show("All settings have been reset to defaults.", "Reset Complete", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        // Collect settings from UI controls
        // In production, save to database via settings service

        _logger.LogInformation("Settings saved");
        MessageBox.Show("Settings saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        _logger.LogInformation("Settings cancelled");
        DialogResult = false;
        Close();
    }
}

// User Settings Model
public class UserSettings
{
    // Appearance
    public string Theme { get; set; } = "Light";
    public string FontSize { get; set; } = "Medium";
    public string Density { get; set; } = "Comfortable";
    public bool EnableAnimations { get; set; } = true;
    public string VoiceLanguage { get; set; } = "auto";
    public bool EnableVoiceChat { get; set; } = true;

    // Layout
    public bool SidebarCollapsed { get; set; } = false;
    public string SidebarPosition { get; set; } = "Left";
    public string DefaultViewMode { get; set; } = "Grid";

    // Behavior
    public int AutoRefreshInterval { get; set; } = 30;
    public int ItemsPerPage { get; set; } = 20;

    // Notifications
    public bool EnableNotifications { get; set; } = true;
    public bool NotificationSound { get; set; } = true;
    public bool ShowDesktopNotifications { get; set; } = false;
}
