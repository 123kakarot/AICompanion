using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using AICompanion.App.Models;
using AICompanion.App.Services.Interfaces;

namespace AICompanion.App.Views;

public partial class LiveMonitorView : UserControl
{
    private readonly IAiWorkerService _workerService;
    private readonly DispatcherTimer _monitorTimer;
    private AiWorker? _selectedWorker;
    private bool _isMonitoring;
    private readonly Random _random = new();

    private readonly string[] _activities = new[]
    {
        "📖 Reading project documentation",
        "💻 Writing code: class DatabaseService",
        "🔍 Analyzing code structure",
        "📝 Creating unit tests",
        "🐛 Debugging issue in authentication module",
        "🔄 Refactoring payment service",
        "📊 Generating performance report",
        "✅ Running test suite",
        "🎨 Updating UI components",
        "🔐 Implementing security checks",
        "📦 Installing dependencies",
        "🚀 Deploying to test environment",
        "📋 Reviewing pull request",
        "💡 Planning architecture changes",
        "🔧 Configuring build pipeline"
    };

    public LiveMonitorView(IAiWorkerService workerService)
    {
        InitializeComponent();
        _workerService = workerService;

        _monitorTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(3)
        };
        _monitorTimer.Tick += MonitorTimer_Tick;

        Loaded += async (s, e) =>
        {
            var workers = await _workerService.GetAllWorkersAsync();
            WorkerSelector.ItemsSource = workers;
            WorkerSelector.DisplayMemberPath = "Name";
        };
    }

    private void WorkerSelector_Changed(object sender, SelectionChangedEventArgs e)
    {
        _selectedWorker = WorkerSelector.SelectedItem as AiWorker;
        if (_selectedWorker != null)
        {
            TxtWorkerName.Text = $"🤖 {_selectedWorker.Name}";
            TxtWorkerStatus.Text = $"Status: {_selectedWorker.Status} | Energy: {_selectedWorker.EnergyLevel}%";
        }
    }

    private void StartMonitor_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedWorker == null)
        {
            MessageBox.Show("Please select a worker first", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        _isMonitoring = true;
        _monitorTimer.Start();
        AddActivity("🟢 Monitoring started", "#27AE60");
    }

    private void StopMonitor_Click(object sender, RoutedEventArgs e)
    {
        _isMonitoring = false;
        _monitorTimer.Stop();
        AddActivity("⏸️ Monitoring paused", "#E74C3C");
    }

    private void MonitorTimer_Tick(object? sender, EventArgs e)
    {
        if (!_isMonitoring || _selectedWorker == null) return;

        // Simulate real-time AI activity
        var activity = _activities[_random.Next(_activities.Length)];
        AddActivity(activity, "#3498DB");

        // Occasionally show code snippets
        if (_random.Next(5) == 0)
        {
            var codeSnippet = @"public async Task<User> GetUserAsync(int id) {
    return await _context.Users.FindAsync(id);
}";
            AddActivity($"💻 Code Preview:\n{codeSnippet}", "#9B59B6");
        }
    }

    private void AddActivity(string message, string color)
    {
        var border = new Border
        {
            Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0F3460")),
            Padding = new Thickness(15),
            CornerRadius = new CornerRadius(8),
            Margin = new Thickness(0, 0, 0, 10)
        };

        var panel = new StackPanel();

        var timeText = new TextBlock
        {
            Text = DateTime.Now.ToString("HH:mm:ss"),
            FontSize = 11,
            Foreground = new SolidColorBrush(Colors.Gray)
        };

        var activityText = new TextBlock
        {
            Text = message,
            FontSize = 14,
            Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color)),
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 5, 0, 0)
        };

        panel.Children.Add(timeText);
        panel.Children.Add(activityText);
        border.Child = panel;

        ActivityPanel.Children.Insert(1, border); // Insert after initial message

        // Keep only last 20 activities
        while (ActivityPanel.Children.Count > 21)
        {
            ActivityPanel.Children.RemoveAt(ActivityPanel.Children.Count - 1);
        }
    }
}
