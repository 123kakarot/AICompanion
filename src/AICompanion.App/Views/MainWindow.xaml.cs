using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using AICompanion.App.ViewModels;
using H.NotifyIcon;
using Microsoft.Extensions.DependencyInjection;

namespace AICompanion.App.Views;

/// <summary>
/// Main application window with modern custom UI.
/// </summary>
public partial class MainWindow : Window
{
    private readonly MainWindowViewModel _viewModel;
    private readonly AiWorkerGridViewModel _aiWorkerGridViewModel;
    private TaskbarIcon? _trayIcon;
    private AiWorkerGridWindow? _aiWorkerGridWindow;

    public MainWindow(MainWindowViewModel viewModel, AiWorkerGridViewModel aiWorkerGridViewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        _aiWorkerGridViewModel = aiWorkerGridViewModel;
        DataContext = viewModel;

        // Initialize on load
        Loaded += OnLoaded;

        // Subscribe to chat bubble close event
        ChatBubble.BubbleClosed += OnChatBubbleClosed;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        // Get tray icon from resources and initialize
        _trayIcon = (TaskbarIcon)FindResource("TrayIcon");
        if (_trayIcon != null)
        {
            _trayIcon.DataContext = _viewModel;
            _trayIcon.ForceCreate();
        }

        await _viewModel.InitializeAsync();

        // Auto-open chat bubble on launch (after a short delay for smooth UX)
        await Task.Delay(800);
        ShowChatBubble();
    }

    /// <summary>
    /// Show the chat bubble with slide-in animation and hide the floating icon.
    /// </summary>
    private void ShowChatBubble()
    {
        if (ChatBubble.Visibility == Visibility.Collapsed)
        {
            // Hide the floating chat button icon
            FloatingChatButton.Visibility = Visibility.Collapsed;

            // Show and animate the chat bubble
            ChatBubble.Visibility = Visibility.Visible;
            ChatBubble.SlideIn();
        }
    }

    /// <summary>
    /// Toggle chat bubble visibility with icon sync.
    /// </summary>
    private void ToggleChatBubble()
    {
        if (ChatBubble.Visibility == Visibility.Visible)
        {
            // Slide out the bubble, then show the icon
            ChatBubble.SlideOut(() =>
            {
                // Show the floating chat button after bubble is hidden
                FloatingChatButton.Visibility = Visibility.Visible;
            });
        }
        else
        {
            ShowChatBubble();
        }
    }

    /// <summary>
    /// Handle chat bubble close event - show the floating icon.
    /// </summary>
    private void OnChatBubbleClosed(object? sender, EventArgs e)
    {
        FloatingChatButton.Visibility = Visibility.Visible;
    }

    /// <summary>
    /// Allow dragging the window by the custom title bar.
    /// </summary>
    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2)
        {
            // Double-click to maximize/restore
            WindowState = WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;
        }
        else
        {
            DragMove();
        }
    }

    /// <summary>
    /// Minimize window button click.
    /// </summary>
    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    /// <summary>
    /// Close/hide window button click.
    /// </summary>
    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Hide();
        _viewModel.StatusMessage = "Minimized to tray";
    }

    /// <summary>
    /// Maximize/restore window button click.
    /// </summary>
    private void MaximizeButton_Click(object sender, RoutedEventArgs e)
    {
        if (WindowState == WindowState.Maximized)
        {
            WindowState = WindowState.Normal;
            if (MaximizeButton != null)
                MaximizeButton.Content = "\uE922"; // Maximize icon
        }
        else
        {
            WindowState = WindowState.Maximized;
            if (MaximizeButton != null)
                MaximizeButton.Content = "\uE923"; // Restore icon
        }
    }

    /// <summary>
    /// Override close to hide to tray instead of closing.
    /// </summary>
    protected override void OnClosing(CancelEventArgs e)
    {
        // Cancel close and hide to tray instead
        e.Cancel = true;
        Hide();

        // Update status
        _viewModel.StatusMessage = "Minimized to tray";

        base.OnClosing(e);
    }

    /// <summary>
    /// Dispose tray icon when window is closed.
    /// </summary>
    protected override void OnClosed(EventArgs e)
    {
        _trayIcon?.Dispose();
        base.OnClosed(e);
    }

    /// <summary>
    /// Handle edge button click to open AI panel with slide animation.
    /// </summary>
    private void EdgeButton_Click(object sender, MouseButtonEventArgs e)
    {
        var slideIn = new DoubleAnimation
        {
            From = 320,
            To = 0,
            Duration = TimeSpan.FromMilliseconds(300),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };

        var transform = (System.Windows.Media.TranslateTransform)
            ((Border)FindName("AiPanel")).RenderTransform;
        transform.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, slideIn);
    }

    /// <summary>
    /// Handle close AI panel with slide animation.
    /// </summary>
    private void CloseAiPanel_Click(object sender, RoutedEventArgs e)
    {
        var slideOut = new DoubleAnimation
        {
            From = 0,
            To = 320,
            Duration = TimeSpan.FromMilliseconds(250),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
        };

        var transform = (System.Windows.Media.TranslateTransform)
            ((Border)FindName("AiPanel")).RenderTransform;
        transform.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, slideOut);
    }

    /// <summary>
    /// Handle AI option selection.
    /// </summary>
    private void AiOption_Click(object sender, MouseButtonEventArgs e)
    {
        if (sender is Border border && border.Tag is string modelName)
        {
            _viewModel.SelectAiModelCommand.Execute(modelName);
            CloseAiPanel_Click(sender, new RoutedEventArgs());
        }
    }

    /// <summary>
    /// Handle opening Dashboard window.
    /// </summary>
    private void OpenDashboard_Click(object sender, MouseButtonEventArgs e)
    {
        // Close the AI panel
        CloseAiPanel_Click(sender, new RoutedEventArgs());

        // Open Dashboard using the ViewModel command
        _viewModel.ShowProjectsCommand.Execute(null);
    }

    /// <summary>
    /// Handle opening AI Worker Grid window.
    /// </summary>
    private void OpenAiWorkerGrid_Click(object sender, MouseButtonEventArgs e)
    {
        // Close the AI panel
        CloseAiPanel_Click(sender, new RoutedEventArgs());

        // Open or focus the AI Worker Grid window
        if (_aiWorkerGridWindow == null || !_aiWorkerGridWindow.IsLoaded)
        {
            _aiWorkerGridWindow = new AiWorkerGridWindow(_aiWorkerGridViewModel);
            _aiWorkerGridWindow.Show();
        }
        else
        {
            // If window exists, bring it to front and focus
            _aiWorkerGridWindow.Activate();
            _aiWorkerGridWindow.Focus();
        }
    }

    /// <summary>
    /// Handle opening Task Backlog window.
    /// </summary>
    private void OpenTaskBacklog_Click(object sender, MouseButtonEventArgs e)
    {
        try
        {
            // Close the AI panel
            CloseAiPanel_Click(sender, new RoutedEventArgs());

            // Get TaskBacklogWindow from DI
            var window = App.Services.GetRequiredService<TaskBacklogWindow>();
            window.Show();
            window.Activate();
        }
        catch (Exception ex)
        {
            _viewModel.StatusMessage = $"Error opening Task Backlog: {ex.Message}";
        }
    }

    /// <summary>
    /// Close settings panel when clicking on the overlay.
    /// </summary>
    private void SettingsOverlay_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _viewModel.ToggleSettingsCommand.Execute(null);
    }

    /// <summary>
    /// Prevent closing settings panel when clicking inside the panel itself.
    /// </summary>
    private void SettingsPanel_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        // Stop the event from bubbling up to the overlay
        e.Handled = true;
    }

    /// <summary>
    /// Handle user profile click (for future user profile functionality).
    /// </summary>
    private void UserProfile_Click(object sender, MouseButtonEventArgs e)
    {
        // TODO: Implement user profile functionality
        // For now, show a message
        _viewModel.StatusMessage = "User profile feature coming soon!";
    }

    /// <summary>
    /// Handle floating chat button click to toggle chat bubble.
    /// </summary>
    private void FloatingChatButton_Click(object sender, MouseButtonEventArgs e)
    {
        ToggleChatBubble();
    }
}
