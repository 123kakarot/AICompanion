using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using AICompanion.App.Services.Interfaces;
using AICompanion.App.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Views.Dashboard;

/// <summary>
/// Widget displaying recent projects.
/// </summary>
public partial class RecentProjectsWidget : UserControl
{
    private readonly IProjectService _projectService;
    private readonly ILogger<RecentProjectsWidget> _logger;

    public RecentProjectsWidget()
    {
        InitializeComponent();

        _projectService = App.Services.GetRequiredService<IProjectService>();
        _logger = App.Services.GetRequiredService<ILogger<RecentProjectsWidget>>();

        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        await LoadRecentProjectsAsync();
    }

    private async Task LoadRecentProjectsAsync()
    {
        try
        {
            var projects = await _projectService.GetAllProjectsAsync();
            var recentProjects = projects
                .OrderByDescending(p => p.UpdatedAt)
                .Take(5)
                .Select(p => new ProjectViewModel(p))
                .ToList();

            ProjectsList.ItemsSource = recentProjects;

            // Show empty state if no projects
            EmptyState.Visibility = recentProjects.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

            // Update last updated time
            LastUpdatedText.Text = DateTime.Now.ToString("HH:mm:ss");

            _logger.LogInformation("Loaded {Count} recent projects", recentProjects.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading recent projects");
        }
    }

    private void ViewAllProjects_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // Open full project management view
            var projectManagementView = App.Services.GetRequiredService<ProjectManagementView>();

            // Get the parent DashboardWindow
            var dashboardWindow = Window.GetWindow(this) as DashboardWindow;
            if (dashboardWindow != null)
            {
                // Navigate to project management view in the dashboard content frame
                var contentFrame = dashboardWindow.FindName("ContentFrame") as System.Windows.Controls.Frame;
                if (contentFrame != null)
                {
                    contentFrame.Content = projectManagementView;
                    _logger.LogInformation("Navigated to full projects view");
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error navigating to projects view");
            MessageBox.Show($"Error opening projects view: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ProjectItem_Click(object sender, MouseButtonEventArgs e)
    {
        try
        {
            if (sender is Border border && border.DataContext is ProjectViewModel project)
            {
                _logger.LogInformation("Project clicked: {ProjectName}", project.Name);
                MessageBox.Show($"Opening project: {project.Name}\n\nProject details view coming soon!",
                    "Project Details", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling project click");
        }
    }
}
