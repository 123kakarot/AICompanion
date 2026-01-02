using AICompanion.App.Core;
using AICompanion.App.Models;
using AICompanion.App.Models.Enums;

namespace AICompanion.App.ViewModels;

/// <summary>
/// ViewModel for displaying a single project.
/// </summary>
public class ProjectViewModel : ViewModelBase
{
    private readonly Project _project;

    public ProjectViewModel(Project project)
    {
        _project = project;
    }

    public int Id => _project.Id;
    public string Name => _project.Name;
    public string? Description => _project.Description;
    public string? RepositoryUrl => _project.RepositoryUrl;
    public string? LocalCodePath => _project.LocalCodePath;
    public string? TeamName => _project.TeamName;
    public ProjectStatus Status => _project.Status;
    public ProjectPriority Priority => _project.Priority;
    public bool HasCodeAccess => _project.HasCodeAccess;
    public int TaskCount => _project.Tasks?.Count ?? 0;

    // Display helpers
    public string StatusDisplay => Status.ToString();
    public string PriorityDisplay => Priority.ToString();
    public string TeamDisplay => TeamName ?? "No Team";
    public string CodeAccessDisplay => HasCodeAccess ? "✓ Configured" : "No Code Access";

    public string StatusColor => Status switch
    {
        ProjectStatus.Active => "#4CAF50",
        ProjectStatus.OnHold => "#FF9800",
        ProjectStatus.Completed => "#2196F3",
        ProjectStatus.Archived => "#9E9E9E",
        _ => "#757575"
    };

    public string PriorityColor => Priority switch
    {
        ProjectPriority.Critical => "#F44336",
        ProjectPriority.High => "#FF5722",
        ProjectPriority.Normal => "#2196F3",
        ProjectPriority.Low => "#4CAF50",
        _ => "#757575"
    };
}
