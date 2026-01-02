using System.Windows;
using System.Windows.Controls;
using AICompanion.App.Services.Interfaces;
using AICompanion.App.Models.Enums;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Views.Dashboard;

/// <summary>
/// Widget displaying performance metrics with visual indicators.
/// </summary>
public partial class PerformanceMetricsWidget : UserControl
{
    private readonly IProjectService _projectService;
    private readonly ITaskService _taskService;
    private readonly IAiWorkerService _workerService;
    private readonly ILogger<PerformanceMetricsWidget> _logger;

    public PerformanceMetricsWidget()
    {
        InitializeComponent();

        _projectService = App.Services.GetRequiredService<IProjectService>();
        _taskService = App.Services.GetRequiredService<ITaskService>();
        _workerService = App.Services.GetRequiredService<IAiWorkerService>();
        _logger = App.Services.GetRequiredService<ILogger<PerformanceMetricsWidget>>();

        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        await LoadMetricsAsync();
    }

    private async Task LoadMetricsAsync()
    {
        try
        {
            // Load data
            var tasks = await _taskService.GetTasksAsync(new Models.Dtos.TaskFilter());
            var workers = await _workerService.GetAllWorkersAsync();
            var projects = await _projectService.GetAllProjectsAsync();

            // Calculate Task Completion Rate
            var totalTasks = tasks.Count();
            var completedTasks = tasks.Count(t => t.Status == TaskItemStatus.Completed);
            var taskCompletionRate = totalTasks > 0 ? (completedTasks * 100.0 / totalTasks) : 0;

            TaskCompletionValue.Text = $"{taskCompletionRate:F0}%";
            AnimateBar(TaskCompletionBar, taskCompletionRate);

            // Calculate Worker Utilization
            var totalWorkers = workers.Count();
            var activeWorkers = workers.Count(w => w.Status == "Working" || w.Status == "Available");
            var workerUtilization = totalWorkers > 0 ? (activeWorkers * 100.0 / totalWorkers) : 0;

            WorkerUtilizationValue.Text = $"{workerUtilization:F0}%";
            AnimateBar(WorkerUtilizationBar, workerUtilization);

            // Calculate Project Velocity (based on active projects)
            var totalProjects = projects.Count();
            var activeProjects = projects.Count(p => p.Status == ProjectStatus.Active);
            var projectVelocity = totalProjects > 0 ? (activeProjects * 100.0 / totalProjects) : 0;

            ProjectVelocityValue.Text = $"{projectVelocity:F0}%";
            AnimateBar(ProjectVelocityBar, projectVelocity);

            // Calculate System Efficiency (average of all metrics)
            var systemEfficiency = (taskCompletionRate + workerUtilization + projectVelocity) / 3.0;

            SystemEfficiencyValue.Text = $"{systemEfficiency:F0}%";
            AnimateBar(SystemEfficiencyBar, systemEfficiency);

            _logger.LogInformation("Loaded performance metrics: Task={TaskRate}%, Worker={WorkerRate}%, Project={ProjectRate}%, System={SystemRate}%",
                taskCompletionRate, workerUtilization, projectVelocity, systemEfficiency);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading performance metrics");
        }
    }

    private void AnimateBar(Border bar, double percentage)
    {
        if (bar.Parent is Border parentBorder)
        {
            // Calculate target width based on parent width
            var maxWidth = 200.0; // Approximate max width
            var targetWidth = maxWidth * (percentage / 100.0);

            // Simple width animation
            bar.Width = targetWidth;
        }
    }
}
