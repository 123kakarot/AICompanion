using System.Windows;
using System.Windows.Controls;
using AICompanion.App.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Views;

public partial class EnhancedLiveMonitorView : UserControl
{
    private readonly ILogger<EnhancedLiveMonitorView> _logger;
    private readonly EnhancedLiveMonitorViewModel _viewModel;
    private bool _isRecording = false;
    private bool _isPlaying = false;
    private DateTime _recordingStartTime;
    private System.Timers.Timer? _timelineTimer;

    public EnhancedLiveMonitorView()
    {
        InitializeComponent();
        _logger = App.Services.GetRequiredService<ILogger<EnhancedLiveMonitorView>>();
        _viewModel = App.Services.GetRequiredService<EnhancedLiveMonitorViewModel>();

        DataContext = _viewModel;

        InitializeTimeline();
        _ = InitializeViewModelAsync();
    }

    private async Task InitializeViewModelAsync()
    {
        try
        {
            await _viewModel.InitializeAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initializing Live Monitor ViewModel");
        }
    }

    private void InitializeTimeline()
    {
        _timelineTimer = new System.Timers.Timer(1000); // Update every second
        _timelineTimer.Elapsed += (s, e) => Dispatcher.Invoke(UpdateTimeline);
    }

    private void ViewMode_Changed(object sender, RoutedEventArgs e)
    {
        if (sender is not RadioButton rb || rb.Tag is not string mode)
            return;

        switch (mode)
        {
            case "Grid":
                GridViewPanel.Visibility = Visibility.Visible;
                TabsViewPanel.Visibility = Visibility.Collapsed;
                _logger.LogInformation("Switched to Grid view");
                break;
            case "Tabs":
                GridViewPanel.Visibility = Visibility.Collapsed;
                TabsViewPanel.Visibility = Visibility.Visible;
                _logger.LogInformation("Switched to Tabs view");
                break;
        }
    }

    private void Record_Click(object sender, RoutedEventArgs e)
    {
        if (!_isRecording)
        {
            StartRecording();
        }
        else
        {
            StopRecording();
        }
    }

    private void StartRecording()
    {
        _isRecording = true;
        _recordingStartTime = DateTime.Now;
        _timelineTimer?.Start();

        BtnRecord.Background = System.Windows.Media.Brushes.DarkRed;
        BtnRecord.Content = "⏺️";

        _logger.LogInformation("Recording started at {Time}", _recordingStartTime);
        MessageBox.Show("Recording started!", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void StopRecording()
    {
        _isRecording = false;
        _timelineTimer?.Stop();

        BtnRecord.Background = new System.Windows.Media.SolidColorBrush(
            System.Windows.Media.Color.FromRgb(0xE7, 0x4C, 0x3C));

        var duration = DateTime.Now - _recordingStartTime;
        _logger.LogInformation("Recording stopped. Duration: {Duration}", duration);
        MessageBox.Show($"Recording stopped. Duration: {duration:mm\\:ss}", "Info",
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Play_Click(object sender, RoutedEventArgs e)
    {
        if (!_isPlaying)
        {
            _isPlaying = true;
            _timelineTimer?.Start();
            BtnPlay.Content = "⏸️";
            _logger.LogInformation("Playback started");
        }
        else
        {
            _isPlaying = false;
            _timelineTimer?.Stop();
            BtnPlay.Content = "▶️";
            _logger.LogInformation("Playback paused");
        }
    }

    private void Pause_Click(object sender, RoutedEventArgs e)
    {
        _isPlaying = false;
        _timelineTimer?.Stop();
        BtnPlay.Content = "▶️";
        _logger.LogInformation("Playback paused");
    }

    private void Stop_Click(object sender, RoutedEventArgs e)
    {
        _isPlaying = false;
        _isRecording = false;
        _timelineTimer?.Stop();

        TimelineSlider.Value = 0;
        TxtCurrentTime.Text = "00:00:00";
        BtnPlay.Content = "▶️";
        BtnRecord.Background = new System.Windows.Media.SolidColorBrush(
            System.Windows.Media.Color.FromRgb(0xE7, 0x4C, 0x3C));

        _logger.LogInformation("Monitoring stopped");
    }

    private void Timeline_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (!_isPlaying && !_isRecording)
        {
            var timeSpan = TimeSpan.FromSeconds(e.NewValue);
            TxtCurrentTime.Text = $"{timeSpan:hh\\:mm\\:ss}";
        }
    }

    private void UpdateTimeline()
    {
        if (_isRecording || _isPlaying)
        {
            var elapsed = DateTime.Now - _recordingStartTime;
            TxtCurrentTime.Text = $"{elapsed:hh\\:mm\\:ss}";

            if (_isRecording)
            {
                TimelineSlider.Maximum = elapsed.TotalSeconds;
                TimelineSlider.Value = elapsed.TotalSeconds;
            }
            else if (_isPlaying)
            {
                TimelineSlider.Value = Math.Min(TimelineSlider.Value + 1, TimelineSlider.Maximum);

                if (TimelineSlider.Value >= TimelineSlider.Maximum)
                {
                    _isPlaying = false;
                    _timelineTimer?.Stop();
                    BtnPlay.Content = "▶️";
                }
            }
        }
    }

    private void Bookmark_Click(object sender, RoutedEventArgs e)
    {
        var currentTime = TimelineSlider.Value;
        var timeSpan = TimeSpan.FromSeconds(currentTime);

        _logger.LogInformation("Bookmark created at {Time}", timeSpan);
        MessageBox.Show($"Bookmark created at {timeSpan:hh\\:mm\\:ss}", "Bookmark",
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Export_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Filter = "Video files (*.mp4)|*.mp4|Log files (*.txt)|*.txt|All files (*.*)|*.*",
            DefaultExt = ".mp4",
            FileName = $"LiveMonitor_{DateTime.Now:yyyyMMdd_HHmmss}"
        };

        if (dialog.ShowDialog() == true)
        {
            _logger.LogInformation("Exporting recording to {Path}", dialog.FileName);
            MessageBox.Show($"Export functionality coming soon!\nFile: {dialog.FileName}", "Export",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Monitor settings coming soon!", "Settings",
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Worker1_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (_viewModel.Worker1 != null)
        {
            var detailedWindow = new WorkerDetailedMonitorWindow(_viewModel.Worker1.Id);
            detailedWindow.Show();
            _logger.LogInformation("Opened detailed monitor for Worker 1 (ID: {WorkerId})", _viewModel.Worker1.Id);
        }
    }

    private void Worker2_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (_viewModel.Worker2 != null)
        {
            var detailedWindow = new WorkerDetailedMonitorWindow(_viewModel.Worker2.Id);
            detailedWindow.Show();
            _logger.LogInformation("Opened detailed monitor for Worker 2 (ID: {WorkerId})", _viewModel.Worker2.Id);
        }
    }

    private void Worker3_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (_viewModel.Worker3 != null)
        {
            var detailedWindow = new WorkerDetailedMonitorWindow(_viewModel.Worker3.Id);
            detailedWindow.Show();
            _logger.LogInformation("Opened detailed monitor for Worker 3 (ID: {WorkerId})", _viewModel.Worker3.Id);
        }
    }

    private void Worker4_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (_viewModel.Worker4 != null)
        {
            var detailedWindow = new WorkerDetailedMonitorWindow(_viewModel.Worker4.Id);
            detailedWindow.Show();
            _logger.LogInformation("Opened detailed monitor for Worker 4 (ID: {WorkerId})", _viewModel.Worker4.Id);
        }
    }

    private void Worker5_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (_viewModel.Worker5 != null)
        {
            var detailedWindow = new WorkerDetailedMonitorWindow(_viewModel.Worker5.Id);
            detailedWindow.Show();
            _logger.LogInformation("Opened detailed monitor for Worker 5 (ID: {WorkerId})", _viewModel.Worker5.Id);
        }
    }

    private void Worker6_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (_viewModel.Worker6 != null)
        {
            var detailedWindow = new WorkerDetailedMonitorWindow(_viewModel.Worker6.Id);
            detailedWindow.Show();
            _logger.LogInformation("Opened detailed monitor for Worker 6 (ID: {WorkerId})", _viewModel.Worker6.Id);
        }
    }

    private void Worker7_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (_viewModel.Worker7 != null)
        {
            var detailedWindow = new WorkerDetailedMonitorWindow(_viewModel.Worker7.Id);
            detailedWindow.Show();
            _logger.LogInformation("Opened detailed monitor for Worker 7 (ID: {WorkerId})", _viewModel.Worker7.Id);
        }
    }

    private void Worker8_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (_viewModel.Worker8 != null)
        {
            var detailedWindow = new WorkerDetailedMonitorWindow(_viewModel.Worker8.Id);
            detailedWindow.Show();
            _logger.LogInformation("Opened detailed monitor for Worker 8 (ID: {WorkerId})", _viewModel.Worker8.Id);
        }
    }

    private void Worker9_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (_viewModel.Worker9 != null)
        {
            var detailedWindow = new WorkerDetailedMonitorWindow(_viewModel.Worker9.Id);
            detailedWindow.Show();
            _logger.LogInformation("Opened detailed monitor for Worker 9 (ID: {WorkerId})", _viewModel.Worker9.Id);
        }
    }

    private void Worker10_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (_viewModel.Worker10 != null)
        {
            var detailedWindow = new WorkerDetailedMonitorWindow(_viewModel.Worker10.Id);
            detailedWindow.Show();
            _logger.LogInformation("Opened detailed monitor for Worker 10 (ID: {WorkerId})", _viewModel.Worker10.Id);
        }
    }

    private void Worker11_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (_viewModel.Worker11 != null)
        {
            var detailedWindow = new WorkerDetailedMonitorWindow(_viewModel.Worker11.Id);
            detailedWindow.Show();
            _logger.LogInformation("Opened detailed monitor for Worker 11 (ID: {WorkerId})", _viewModel.Worker11.Id);
        }
    }

    private void Worker12_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (_viewModel.Worker12 != null)
        {
            var detailedWindow = new WorkerDetailedMonitorWindow(_viewModel.Worker12.Id);
            detailedWindow.Show();
            _logger.LogInformation("Opened detailed monitor for Worker 12 (ID: {WorkerId})", _viewModel.Worker12.Id);
        }
    }

    // Button click handlers for Tabs view (RoutedEventHandler signature)
    private void Worker1Button_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.Worker1 != null)
        {
            var detailedWindow = new WorkerDetailedMonitorWindow(_viewModel.Worker1.Id);
            detailedWindow.Show();
            _logger.LogInformation("Opened detailed monitor for Worker 1 (ID: {WorkerId})", _viewModel.Worker1.Id);
        }
    }

    private void Worker2Button_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.Worker2 != null)
        {
            var detailedWindow = new WorkerDetailedMonitorWindow(_viewModel.Worker2.Id);
            detailedWindow.Show();
            _logger.LogInformation("Opened detailed monitor for Worker 2 (ID: {WorkerId})", _viewModel.Worker2.Id);
        }
    }

    private void Worker3Button_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.Worker3 != null)
        {
            var detailedWindow = new WorkerDetailedMonitorWindow(_viewModel.Worker3.Id);
            detailedWindow.Show();
            _logger.LogInformation("Opened detailed monitor for Worker 3 (ID: {WorkerId})", _viewModel.Worker3.Id);
        }
    }

    private void Worker4Button_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.Worker4 != null)
        {
            var detailedWindow = new WorkerDetailedMonitorWindow(_viewModel.Worker4.Id);
            detailedWindow.Show();
            _logger.LogInformation("Opened detailed monitor for Worker 4 (ID: {WorkerId})", _viewModel.Worker4.Id);
        }
    }

    private void Worker5Button_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.Worker5 != null)
        {
            var detailedWindow = new WorkerDetailedMonitorWindow(_viewModel.Worker5.Id);
            detailedWindow.Show();
            _logger.LogInformation("Opened detailed monitor for Worker 5 (ID: {WorkerId})", _viewModel.Worker5.Id);
        }
    }

    private void Worker6Button_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.Worker6 != null)
        {
            var detailedWindow = new WorkerDetailedMonitorWindow(_viewModel.Worker6.Id);
            detailedWindow.Show();
            _logger.LogInformation("Opened detailed monitor for Worker 6 (ID: {WorkerId})", _viewModel.Worker6.Id);
        }
    }

    private void Worker7Button_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.Worker7 != null)
        {
            var detailedWindow = new WorkerDetailedMonitorWindow(_viewModel.Worker7.Id);
            detailedWindow.Show();
            _logger.LogInformation("Opened detailed monitor for Worker 7 (ID: {WorkerId})", _viewModel.Worker7.Id);
        }
    }

    private void Worker8Button_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.Worker8 != null)
        {
            var detailedWindow = new WorkerDetailedMonitorWindow(_viewModel.Worker8.Id);
            detailedWindow.Show();
            _logger.LogInformation("Opened detailed monitor for Worker 8 (ID: {WorkerId})", _viewModel.Worker8.Id);
        }
    }

    private void Worker9Button_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.Worker9 != null)
        {
            var detailedWindow = new WorkerDetailedMonitorWindow(_viewModel.Worker9.Id);
            detailedWindow.Show();
            _logger.LogInformation("Opened detailed monitor for Worker 9 (ID: {WorkerId})", _viewModel.Worker9.Id);
        }
    }

    private void Worker10Button_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.Worker10 != null)
        {
            var detailedWindow = new WorkerDetailedMonitorWindow(_viewModel.Worker10.Id);
            detailedWindow.Show();
            _logger.LogInformation("Opened detailed monitor for Worker 10 (ID: {WorkerId})", _viewModel.Worker10.Id);
        }
    }

    private void Worker11Button_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.Worker11 != null)
        {
            var detailedWindow = new WorkerDetailedMonitorWindow(_viewModel.Worker11.Id);
            detailedWindow.Show();
            _logger.LogInformation("Opened detailed monitor for Worker 11 (ID: {WorkerId})", _viewModel.Worker11.Id);
        }
    }

    private void Worker12Button_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.Worker12 != null)
        {
            var detailedWindow = new WorkerDetailedMonitorWindow(_viewModel.Worker12.Id);
            detailedWindow.Show();
            _logger.LogInformation("Opened detailed monitor for Worker 12 (ID: {WorkerId})", _viewModel.Worker12.Id);
        }
    }

    public void Dispose()
    {
        _timelineTimer?.Stop();
        _timelineTimer?.Dispose();
    }
}
