using AICompanion.App.Models.Enums;

namespace AICompanion.App.Models;

/// <summary>
/// Represents a software project that can be assigned to a team.
/// Contains code repository information for AI worker access.
/// </summary>
public class Project : SoftDeleteEntity
{
    /// <summary>Project display name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Detailed project description.</summary>
    public string? Description { get; set; }

    /// <summary>URL to code repository (GitHub, GitLab, etc.).</summary>
    public string? RepositoryUrl { get; set; }

    /// <summary>Local file system path to code (optional).</summary>
    public string? LocalCodePath { get; set; }

    /// <summary>Team assigned to this project.</summary>
    public string? TeamName { get; set; }

    /// <summary>Current project status.</summary>
    public ProjectStatus Status { get; set; } = ProjectStatus.Active;

    /// <summary>Project priority level.</summary>
    public ProjectPriority Priority { get; set; } = ProjectPriority.Normal;

    /// <summary>Navigation: Tasks belonging to this project.</summary>
    public virtual ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();

    /// <summary>Check if project has code access configured.</summary>
    public bool HasCodeAccess => !string.IsNullOrEmpty(RepositoryUrl)
                                  || !string.IsNullOrEmpty(LocalCodePath);
}
