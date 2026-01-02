using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using Microsoft.Extensions.DependencyInjection;
using AICompanion.App.Services.Interfaces;

namespace AICompanion.App.Views;

public partial class DashboardWindow : Window
{
    private readonly IThemeService _themeService;
    private bool _isSidebarCollapsed = false;

    public DashboardWindow()
    {
        InitializeComponent();

        // Get theme service
        _themeService = App.Services.GetRequiredService<IThemeService>();

        // Subscribe to theme changes
        _themeService.ThemeChanged += OnThemeChanged;

        // Update theme icon
        UpdateThemeIcon();

        // Load Dashboard by default
        NavigateToDashboard();
    }

    private void BtnDashboard_Click(object sender, RoutedEventArgs e) => NavigateToDashboard();
    private void BtnProjects_Click(object sender, RoutedEventArgs e) => NavigateToProjects();
    private void BtnWorkers_Click(object sender, RoutedEventArgs e) => NavigateToWorkers();
    private void BtnMonitor_Click(object sender, RoutedEventArgs e) => NavigateToMonitor();
    private void BtnTasks_Click(object sender, RoutedEventArgs e) => NavigateToTasks();
    private void BtnSettings_Click(object sender, RoutedEventArgs e) => NavigateToSettings();

    private async void BtnThemeToggle_Click(object sender, RoutedEventArgs e)
    {
        _themeService.ToggleTheme();
        await _themeService.SaveThemePreferenceAsync();
    }

    private void OnThemeChanged(object? sender, string themeName)
    {
        UpdateThemeIcon();
    }

    private void UpdateThemeIcon()
    {
        TxtThemeIcon.Text = _themeService.CurrentTheme == "Light" ? "🌙" : "☀️";
    }

    private void BtnToggleSidebar_Click(object sender, RoutedEventArgs e)
    {
        _isSidebarCollapsed = !_isSidebarCollapsed;

        // Animate sidebar width
        var animation = new DoubleAnimation
        {
            Duration = TimeSpan.FromMilliseconds(250),
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseInOut }
        };

        if (_isSidebarCollapsed)
        {
            // Collapse to icons-only mode (70px)
            animation.To = 70;

            // Hide text labels
            SubtitleText.Visibility = Visibility.Collapsed;
            TxtDashboard.Visibility = Visibility.Collapsed;
            TxtProjects.Visibility = Visibility.Collapsed;
            TxtWorkers.Visibility = Visibility.Collapsed;
            TxtMonitor.Visibility = Visibility.Collapsed;
            TxtTasks.Visibility = Visibility.Collapsed;
            TxtSettings.Visibility = Visibility.Collapsed;
            TxtThemeLabel.Visibility = Visibility.Collapsed;

            // Center buttons
            BtnDashboard.HorizontalContentAlignment = HorizontalAlignment.Center;
            BtnProjects.HorizontalContentAlignment = HorizontalAlignment.Center;
            BtnWorkers.HorizontalContentAlignment = HorizontalAlignment.Center;
            BtnMonitor.HorizontalContentAlignment = HorizontalAlignment.Center;
            BtnTasks.HorizontalContentAlignment = HorizontalAlignment.Center;
            BtnSettings.HorizontalContentAlignment = HorizontalAlignment.Center;

            // Update toggle icon
            ToggleIcon.Text = "→";
        }
        else
        {
            // Expand to full width (250px)
            animation.To = 250;

            // Show text labels
            SubtitleText.Visibility = Visibility.Visible;
            TxtDashboard.Visibility = Visibility.Visible;
            TxtProjects.Visibility = Visibility.Visible;
            TxtWorkers.Visibility = Visibility.Visible;
            TxtMonitor.Visibility = Visibility.Visible;
            TxtTasks.Visibility = Visibility.Visible;
            TxtSettings.Visibility = Visibility.Visible;
            TxtThemeLabel.Visibility = Visibility.Visible;

            // Align buttons left
            BtnDashboard.HorizontalContentAlignment = HorizontalAlignment.Left;
            BtnProjects.HorizontalContentAlignment = HorizontalAlignment.Left;
            BtnWorkers.HorizontalContentAlignment = HorizontalAlignment.Left;
            BtnMonitor.HorizontalContentAlignment = HorizontalAlignment.Left;
            BtnTasks.HorizontalContentAlignment = HorizontalAlignment.Left;
            BtnSettings.HorizontalContentAlignment = HorizontalAlignment.Left;

            // Update toggle icon
            ToggleIcon.Text = "☰";
        }

        SidebarColumn.BeginAnimation(ColumnDefinition.WidthProperty, animation);
    }

    private void NavigateToDashboard()
    {
        var view = App.Services.GetService<Views.Dashboard.EnhancedDashboardView>();
        ContentFrame.Content = view;
    }

    private void NavigateToProjects()
    {
        var view = App.Services.GetService<ProjectManagementView>();
        ContentFrame.Content = view;
    }

    private void NavigateToWorkers()
    {
        var view = App.Services.GetService<AiWorkerListView>();
        ContentFrame.Content = view;
    }

    private void NavigateToMonitor()
    {
        // Use EnhancedLiveMonitorView for multi-worker support with recording
        var view = App.Services.GetService<EnhancedLiveMonitorView>();
        ContentFrame.Content = view;
    }

    private void NavigateToTasks()
    {
        MessageBox.Show("Tasks view coming soon!", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void NavigateToSettings()
    {
        // Open enhanced settings window
        var settingsWindow = new EnhancedSettingsWindow
        {
            Owner = this
        };
        settingsWindow.ShowDialog();
    }

    /// <summary>
    /// Clean up resources when window is closed.
    /// </summary>
    protected override void OnClosed(EventArgs e)
    {
        // Unsubscribe from theme service to prevent memory leaks
        _themeService.ThemeChanged -= OnThemeChanged;

        base.OnClosed(e);
    }
}
