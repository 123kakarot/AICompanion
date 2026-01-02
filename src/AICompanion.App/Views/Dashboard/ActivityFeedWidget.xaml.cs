using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using AICompanion.App.Services.Interfaces;

namespace AICompanion.App.Views.Dashboard;

/// <summary>
/// Widget displaying recent activity feed.
/// </summary>
public partial class ActivityFeedWidget : UserControl
{
    private readonly IProjectService _projectService;
    private readonly ITaskService _taskService;
    private readonly IAiWorkerService _workerService;
    private readonly ILogger<ActivityFeedWidget> _logger;

    public ActivityFeedWidget()
    {
        InitializeComponent();

        _projectService = App.Services.GetRequiredService<IProjectService>();
        _taskService = App.Services.GetRequiredService<ITaskService>();
        _workerService = App.Services.GetRequiredService<IAiWorkerService>();
        _logger = App.Services.GetRequiredService<ILogger<ActivityFeedWidget>>();

        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        await LoadActivitiesAsync();
    }

    private async Task LoadActivitiesAsync()
    {
        try
        {
            var activities = new List<ActivityItem>();

            // Load tasks and create activity items
            var tasks = await _taskService.GetTasksAsync(new Models.Dtos.TaskFilter());
            var recentTasks = tasks.OrderByDescending(t => t.CreatedAt).Take(10);

            foreach (var task in recentTasks)
            {
                var timeAgo = GetTimeAgo(task.CreatedAt);
                var icon = task.Status switch
                {
                    Models.Enums.TaskItemStatus.Completed => "✅",
                    Models.Enums.TaskItemStatus.InProgress => "🔄",
                    Models.Enums.TaskItemStatus.Pending => "📋",
                    _ => "📝"
                };

                var iconColor = task.Status switch
                {
                    Models.Enums.TaskItemStatus.Completed => "#10B981",
                    Models.Enums.TaskItemStatus.InProgress => "#3B82F6",
                    Models.Enums.TaskItemStatus.Pending => "#F59E0B",
                    _ => "#6B7280"
                };

                activities.Add(new ActivityItem
                {
                    Icon = icon,
                    IconColor = iconColor,
                    Title = $"Task {task.Status}",
                    Description = task.Title,
                    TimeAgo = timeAgo,
                    Timestamp = task.CreatedAt
                });
            }

            // Load workers and add activity
            var workers = await _workerService.GetAllWorkersAsync();
            var activeWorkers = workers.Where(w => w.Status == "Working" || w.Status == "Available").Take(3);

            foreach (var worker in activeWorkers)
            {
                activities.Add(new ActivityItem
                {
                    Icon = "👤",
                    IconColor = "#10B981",
                    Title = "Worker Active",
                    Description = $"{worker.Name} is currently working",
                    TimeAgo = "Active now",
                    Timestamp = DateTime.Now
                });
            }

            // Sort by timestamp and take latest 15
            var sortedActivities = activities
                .OrderByDescending(a => a.Timestamp)
                .Take(15)
                .ToList();

            ActivityList.ItemsSource = sortedActivities;

            // Show empty state if no activities
            EmptyState.Visibility = sortedActivities.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

            _logger.LogInformation("Loaded {Count} activity items", sortedActivities.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading activities");
        }
    }

    private void RefreshActivity_Click(object sender, RoutedEventArgs e)
    {
        _ = LoadActivitiesAsync();
    }

    private string GetTimeAgo(DateTime timestamp)
    {
        var timeSpan = DateTime.Now - timestamp;

        if (timeSpan.TotalMinutes < 1)
            return "Just now";
        if (timeSpan.TotalMinutes < 60)
            return $"{(int)timeSpan.TotalMinutes}m ago";
        if (timeSpan.TotalHours < 24)
            return $"{(int)timeSpan.TotalHours}h ago";
        if (timeSpan.TotalDays < 7)
            return $"{(int)timeSpan.TotalDays}d ago";

        return timestamp.ToString("MMM dd");
    }
}

/// <summary>
/// Represents an activity feed item.
/// </summary>
public class ActivityItem
{
    public string Icon { get; set; } = string.Empty;
    public string IconColor { get; set; } = "#667eea";
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string TimeAgo { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}
