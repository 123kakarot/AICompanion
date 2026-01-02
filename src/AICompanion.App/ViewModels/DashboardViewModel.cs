using System.Collections.ObjectModel;
using System.Windows.Input;
using AICompanion.App.Core;
using AICompanion.App.Models;
using AICompanion.App.Models.Enums;
using AICompanion.App.Services.Interfaces;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.ViewModels;

/// <summary>
/// ViewModel for the enhanced dashboard with widgets and quick stats.
/// </summary>
public class DashboardViewModel : ViewModelBase
{
    private readonly IProjectService _projectService;
    private readonly IAiWorkerService _workerService;
    private readonly ITaskService _taskService;
    private readonly ILogger<DashboardViewModel> _logger;

    public DashboardViewModel(
        IProjectService projectService,
        IAiWorkerService workerService,
        ITaskService taskService,
        ILogger<DashboardViewModel> logger)
    {
        _projectService = projectService;
        _workerService = workerService;
        _taskService = taskService;
        _logger = logger;

        QuickStats = new ObservableCollection<QuickStat>();
        Widgets = new ObservableCollection<DashboardWidget>();

        // Commands
        RefreshCommand = new AsyncRelayCommand(LoadDashboardDataAsync);
        ToggleWidgetVisibilityCommand = new RelayCommand<DashboardWidget>(ToggleWidgetVisibility);

        // Initialize data
        _ = LoadDashboardDataAsync();
    }

    public ObservableCollection<QuickStat> QuickStats { get; }
    public ObservableCollection<DashboardWidget> Widgets { get; }

    public ICommand RefreshCommand { get; }
    public ICommand ToggleWidgetVisibilityCommand { get; }

    /// <summary>
    /// Loads all dashboard data including quick stats and widgets.
    /// </summary>
    public async Task LoadDashboardDataAsync()
    {
        try
        {
            IsBusy = true;
            _logger.LogInformation("Loading dashboard data");

            await Task.WhenAll(
                LoadQuickStatsAsync(),
                LoadWidgetsAsync()
            );

            _logger.LogInformation("Dashboard data loaded successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading dashboard data");
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Loads hero section quick statistics.
    /// </summary>
    private async Task LoadQuickStatsAsync()
    {
        try
        {
            QuickStats.Clear();

            // Load data from services
            var projects = await _projectService.GetAllProjectsAsync();
            var workers = await _workerService.GetAllWorkersAsync();
            var tasks = await _taskService.GetTasksAsync(new Models.Dtos.TaskFilter());

            // Calculate statistics
            var activeProjects = projects.Count(p => p.Status == ProjectStatus.Active);
            var totalProjects = projects.Count();
            var activeWorkers = workers.Count(w => w.Status == "Working" || w.Status == "Available");
            var pendingTasks = tasks.Count(t => t.Status == TaskItemStatus.Pending || t.Status == TaskItemStatus.InProgress);
            var completedTasks = tasks.Count(t => t.Status == TaskItemStatus.Completed);
            var totalTasks = tasks.Count();
            var completionRate = totalTasks > 0 ? (completedTasks * 100 / totalTasks) : 0;

            // Active Projects stat
            QuickStats.Add(new QuickStat
            {
                Label = "Active Projects",
                Value = $"{activeProjects}/{totalProjects}",
                Icon = "📁",
                Color = "#667eea",
                TrendIcon = activeProjects > 0 ? "▲" : "▬",
                TrendText = $"{activeProjects} in progress"
            });

            // Active Workers stat
            QuickStats.Add(new QuickStat
            {
                Label = "Active Workers",
                Value = activeWorkers.ToString(),
                Icon = "👥",
                Color = "#10B981",
                TrendIcon = activeWorkers > 0 ? "▲" : "▬",
                TrendText = $"{workers.Count()} total workers"
            });

            // Pending Tasks stat
            QuickStats.Add(new QuickStat
            {
                Label = "Pending Tasks",
                Value = pendingTasks.ToString(),
                Icon = "📋",
                Color = "#F59E0B",
                TrendIcon = pendingTasks > 0 ? "▲" : "▬",
                TrendText = $"{totalTasks} total tasks"
            });

            // Task Completion stat
            QuickStats.Add(new QuickStat
            {
                Label = "Task Completion",
                Value = $"{completionRate}%",
                Icon = "✅",
                Color = "#3B82F6",
                TrendIcon = completionRate >= 50 ? "▲" : "▼",
                TrendText = $"{completedTasks}/{totalTasks} completed"
            });

            _logger.LogInformation("Loaded {Count} quick stats", QuickStats.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading quick stats");
        }
    }

    /// <summary>
    /// Loads dashboard widgets configuration.
    /// </summary>
    private Task LoadWidgetsAsync()
    {
        try
        {
            Widgets.Clear();

            // Initialize default widgets
            Widgets.Add(new DashboardWidget
            {
                Type = "RecentProjects",
                Title = "Recent Projects",
                Position = 0,
                Size = WidgetSize.Large,
                IsVisible = true
            });

            Widgets.Add(new DashboardWidget
            {
                Type = "ActivityFeed",
                Title = "Recent Activity",
                Position = 1,
                Size = WidgetSize.Medium,
                IsVisible = true
            });

            Widgets.Add(new DashboardWidget
            {
                Type = "PerformanceMetrics",
                Title = "Performance Metrics",
                Position = 2,
                Size = WidgetSize.Medium,
                IsVisible = true
            });

            Widgets.Add(new DashboardWidget
            {
                Type = "SystemHealth",
                Title = "System Health",
                Position = 3,
                Size = WidgetSize.Small,
                IsVisible = true
            });

            Widgets.Add(new DashboardWidget
            {
                Type = "UpcomingDeadlines",
                Title = "Upcoming Deadlines",
                Position = 4,
                Size = WidgetSize.Medium,
                IsVisible = false // Hidden by default
            });

            Widgets.Add(new DashboardWidget
            {
                Type = "TeamProductivity",
                Title = "Team Productivity",
                Position = 5,
                Size = WidgetSize.Large,
                IsVisible = false // Hidden by default
            });

            _logger.LogInformation("Loaded {Count} widgets", Widgets.Count);

            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading widgets");
            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// Toggles widget visibility.
    /// </summary>
    private void ToggleWidgetVisibility(DashboardWidget? widget)
    {
        if (widget == null) return;

        try
        {
            widget.IsVisible = !widget.IsVisible;
            _logger.LogInformation("Toggled widget {WidgetType} visibility to {IsVisible}",
                widget.Type, widget.IsVisible);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error toggling widget visibility");
        }
    }

    /// <summary>
    /// Saves widget layout configuration to persistence.
    /// </summary>
    public Task SaveWidgetLayoutAsync()
    {
        try
        {
            // TODO: Implement widget layout persistence to database or file
            _logger.LogInformation("Saving widget layout (not yet implemented)");
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving widget layout");
            return Task.CompletedTask;
        }
    }
}
