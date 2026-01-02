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
/// ViewModel for managing the project list view.
/// </summary>
public class ProjectListViewModel : ViewModelBase
{
    private readonly IProjectService _projectService;
    private readonly ILogger<ProjectListViewModel> _logger;

    public ProjectListViewModel(
        IProjectService projectService,
        ILogger<ProjectListViewModel> logger)
    {
        _projectService = projectService;
        _logger = logger;

        Projects = new ObservableCollection<ProjectViewModel>();

        // Commands
        RefreshCommand = new AsyncRelayCommand(LoadProjectsAsync);
        CreateProjectCommand = new RelayCommand(ShowCreateForm);
        EditProjectCommand = new RelayCommand<ProjectViewModel>(ShowEditForm);
        DeleteProjectCommand = new AsyncRelayCommand<ProjectViewModel>(DeleteProjectAsync);
        FilterCommand = new AsyncRelayCommand(ApplyFiltersAsync);
    }

    public ObservableCollection<ProjectViewModel> Projects { get; }

    public ICommand RefreshCommand { get; }
    public ICommand CreateProjectCommand { get; }
    public ICommand EditProjectCommand { get; }
    public ICommand DeleteProjectCommand { get; }
    public ICommand FilterCommand { get; }

    // Filters
    private ProjectStatus? _statusFilter;
    public ProjectStatus? StatusFilter
    {
        get => _statusFilter;
        set => SetProperty(ref _statusFilter, value);
    }

    private string? _teamFilter;
    public string? TeamFilter
    {
        get => _teamFilter;
        set => SetProperty(ref _teamFilter, value);
    }

    private ProjectPriority? _priorityFilter;
    public ProjectPriority? PriorityFilter
    {
        get => _priorityFilter;
        set => SetProperty(ref _priorityFilter, value);
    }

    public async Task LoadProjectsAsync()
    {
        try
        {
            IsBusy = true;
            Projects.Clear();

            var projects = await _projectService.GetAllProjectsAsync();

            foreach (var project in projects)
            {
                Projects.Add(new ProjectViewModel(project));
            }

            _logger.LogInformation("Loaded {Count} projects", Projects.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading projects");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task ApplyFiltersAsync()
    {
        try
        {
            IsBusy = true;
            Projects.Clear();

            IEnumerable<Project> projects;

            if (StatusFilter.HasValue)
            {
                projects = await _projectService.GetProjectsByStatusAsync(StatusFilter.Value);
            }
            else if (!string.IsNullOrEmpty(TeamFilter))
            {
                projects = await _projectService.GetProjectsByTeamAsync(TeamFilter);
            }
            else
            {
                projects = await _projectService.GetAllProjectsAsync();
            }

            // Apply priority filter in memory if needed
            if (PriorityFilter.HasValue)
            {
                projects = projects.Where(p => p.Priority == PriorityFilter.Value);
            }

            foreach (var project in projects)
            {
                Projects.Add(new ProjectViewModel(project));
            }

            _logger.LogInformation("Filtered to {Count} projects", Projects.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error applying filters");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async void ShowCreateForm()
    {
        try
        {
            _logger.LogInformation("Opening create project form");

            var window = new Views.ProjectFormWindow();
            if (window.ShowDialog() == true && window.Project != null)
            {
                var created = await _projectService.CreateProjectAsync(window.Project);
                Projects.Add(new ProjectViewModel(created));
                _logger.LogInformation("Created project {ProjectName}", created.Name);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating project");
        }
    }

    private async void ShowEditForm(ProjectViewModel? project)
    {
        if (project == null) return;

        try
        {
            _logger.LogInformation("Opening edit form for project {ProjectId}", project.Id);

            // Get full project from service
            var fullProject = await _projectService.GetProjectByIdAsync(project.Id);
            if (fullProject == null) return;

            var window = new Views.ProjectFormWindow(fullProject);
            if (window.ShowDialog() == true && window.Project != null)
            {
                await _projectService.UpdateProjectAsync(window.Project);
                await LoadProjectsAsync(); // Refresh list
                _logger.LogInformation("Updated project {ProjectId}", project.Id);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error editing project {ProjectId}", project.Id);
        }
    }

    private async Task DeleteProjectAsync(ProjectViewModel? project)
    {
        if (project == null) return;

        try
        {
            var success = await _projectService.DeleteProjectAsync(project.Id);
            if (success)
            {
                Projects.Remove(project);
                _logger.LogInformation("Deleted project {ProjectId}", project.Id);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting project {ProjectId}", project.Id);
        }
    }
}
