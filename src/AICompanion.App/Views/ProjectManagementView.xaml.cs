using System.Windows;
using System.Windows.Controls;
using AICompanion.App.Models.Enums;
using AICompanion.App.Services.Interfaces;
using AICompanion.App.ViewModels;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Views;

public partial class ProjectManagementView : UserControl
{
    private readonly IProjectService _projectService;
    private readonly ILogger<ProjectManagementView> _logger;
    private ViewMode _currentViewMode = ViewMode.Grid;
    private List<ProjectViewModel> _projectViewModels = new();

    public ProjectManagementView(IProjectService projectService, ILogger<ProjectManagementView> logger)
    {
        InitializeComponent();
        _projectService = projectService;
        _logger = logger;

        Loaded += async (s, e) => await LoadProjects();
    }

    private async Task LoadProjects()
    {
        try
        {
            var projects = await _projectService.GetAllProjectsAsync();
            _projectViewModels = projects.Select(p => new ProjectViewModel(p)).ToList();

            ProjectsGrid.ItemsSource = _projectViewModels;

            // Update stats
            TxtActiveCount.Text = _projectViewModels.Count(p => p.Status == Models.Enums.ProjectStatus.Active).ToString();
            TxtTeamsCount.Text = _projectViewModels.Select(p => p.TeamName).Distinct().Count().ToString();
            TxtReposCount.Text = _projectViewModels.Count(p => p.HasCodeAccess).ToString();
            TxtTasksCount.Text = _projectViewModels.Sum(p => p.TaskCount).ToString();

            // Update current view
            RefreshProjectView();

            _logger.LogInformation("Loaded {Count} projects", _projectViewModels.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading projects");
            MessageBox.Show($"Error loading projects: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void QuickTask_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new QuickTaskDialog { Owner = Window.GetWindow(this) };
        if (dialog.ShowDialog() == true)
        {
            _logger.LogInformation("Quick task created: {Title}", dialog.CreatedTask?.Title);
            // Optionally reload projects to update task counts
            _ = LoadProjects();
        }
    }

    private async void NewProject_Click(object sender, RoutedEventArgs e)
    {
        var window = new ProjectFormWindow();
        if (window.ShowDialog() == true && window.Project != null)
        {
            await _projectService.CreateProjectAsync(window.Project);
            await LoadProjects();
        }
    }

    private async void Refresh_Click(object sender, RoutedEventArgs e) => await LoadProjects();

    private async void Edit_Click(object sender, RoutedEventArgs e)
    {
        var project = ((Button)sender).Tag as ProjectViewModel;
        if (project == null) return;

        var fullProject = await _projectService.GetProjectByIdAsync(project.Id);
        if (fullProject != null)
        {
            var window = new ProjectFormWindow(fullProject);
            if (window.ShowDialog() == true && window.Project != null)
            {
                await _projectService.UpdateProjectAsync(window.Project);
                await LoadProjects();
            }
        }
    }

    private void View_Click(object sender, RoutedEventArgs e)
    {
        var project = ((Button)sender).Tag as ProjectViewModel;
        if (project == null) return;

        var details = $"Project: {project.Name}\n\n" +
                     $"Team: {project.TeamDisplay}\n" +
                     $"Status: {project.StatusDisplay}\n" +
                     $"Priority: {project.PriorityDisplay}\n" +
                     $"Tasks: {project.TaskCount}\n" +
                     $"Code Access: {project.CodeAccessDisplay}\n\n" +
                     $"Description:\n{project.Description ?? "No description"}";

        MessageBox.Show(details, "Project Details", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private async void Delete_Click(object sender, RoutedEventArgs e)
    {
        var project = ((Button)sender).Tag as ProjectViewModel;
        if (project == null) return;

        var result = MessageBox.Show($"Delete project '{project.Name}'?", "Confirm Delete",
            MessageBoxButton.YesNo, MessageBoxImage.Warning);

        if (result == MessageBoxResult.Yes)
        {
            await _projectService.DeleteProjectAsync(project.Id);
            await LoadProjects();
        }
    }

    private void ViewMode_Changed(object sender, RoutedEventArgs e)
    {
        if (sender is not RadioButton rb || rb.Tag is not string mode)
            return;

        _currentViewMode = Enum.Parse<ViewMode>(mode);
        _logger.LogInformation("View mode changed to: {ViewMode}", _currentViewMode);

        RefreshProjectView();
    }

    private void RefreshProjectView()
    {
        switch (_currentViewMode)
        {
            case ViewMode.Grid:
                ShowGridView();
                break;
            case ViewMode.List:
                ShowListView();
                break;
            case ViewMode.Kanban:
                ShowKanbanView();
                break;
            case ViewMode.Timeline:
                ShowTimelineView();
                break;
        }
    }

    private void ShowGridView()
    {
        ProjectsGrid.Visibility = Visibility.Visible;
        ListPanel.Visibility = Visibility.Collapsed;
        KanbanPanel.Visibility = Visibility.Collapsed;
        _logger.LogInformation("Showing Grid view");
    }

    private void ShowListView()
    {
        ProjectsGrid.Visibility = Visibility.Collapsed;
        ListPanel.Visibility = Visibility.Visible;
        KanbanPanel.Visibility = Visibility.Collapsed;
        ListPanel.SetProjects(_projectViewModels);
        _logger.LogInformation("Showing List view");
    }

    private void ShowKanbanView()
    {
        ProjectsGrid.Visibility = Visibility.Collapsed;
        ListPanel.Visibility = Visibility.Collapsed;
        KanbanPanel.Visibility = Visibility.Visible;
        KanbanPanel.SetProjects(_projectViewModels);
        _logger.LogInformation("Showing Kanban view");
    }

    private void ShowTimelineView()
    {
        // TODO: Implement timeline/Gantt view
        ProjectsGrid.Visibility = Visibility.Visible;
        ListPanel.Visibility = Visibility.Collapsed;
        KanbanPanel.Visibility = Visibility.Collapsed;
        MessageBox.Show("Timeline view coming soon!", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        _logger.LogInformation("Timeline view requested (not implemented yet)");
    }

    // List Panel Event Handlers
    private async void ListPanel_EditRequested(object? sender, ProjectViewModel project)
    {
        var fullProject = await _projectService.GetProjectByIdAsync(project.Id);
        if (fullProject != null)
        {
            var window = new ProjectFormWindow(fullProject);
            if (window.ShowDialog() == true && window.Project != null)
            {
                await _projectService.UpdateProjectAsync(window.Project);
                await LoadProjects();
            }
        }
    }

    private void ListPanel_ViewRequested(object? sender, ProjectViewModel project)
    {
        var details = $"Project: {project.Name}\n\n" +
                     $"Team: {project.TeamDisplay}\n" +
                     $"Status: {project.StatusDisplay}\n" +
                     $"Priority: {project.PriorityDisplay}\n" +
                     $"Tasks: {project.TaskCount}\n" +
                     $"Code Access: {project.CodeAccessDisplay}\n\n" +
                     $"Description:\n{project.Description ?? "No description"}";

        MessageBox.Show(details, "Project Details", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private async void ListPanel_DeleteRequested(object? sender, ProjectViewModel project)
    {
        var result = MessageBox.Show($"Delete project '{project.Name}'?", "Confirm Delete",
            MessageBoxButton.YesNo, MessageBoxImage.Warning);

        if (result == MessageBoxResult.Yes)
        {
            await _projectService.DeleteProjectAsync(project.Id);
            await LoadProjects();
        }
    }

    // Kanban Panel Event Handler
    private void KanbanPanel_CardClicked(object? sender, ProjectViewModel project)
    {
        var details = $"Project: {project.Name}\n\n" +
                     $"Team: {project.TeamDisplay}\n" +
                     $"Status: {project.StatusDisplay}\n" +
                     $"Priority: {project.PriorityDisplay}\n" +
                     $"Tasks: {project.TaskCount}\n" +
                     $"Code Access: {project.CodeAccessDisplay}\n\n" +
                     $"Description:\n{project.Description ?? "No description"}";

        MessageBox.Show(details, "Project Details", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
