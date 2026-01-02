using AICompanion.App.Models;
using AICompanion.App.Models.Enums;

namespace AICompanion.App.Services.Interfaces;

/// <summary>
/// Service for managing projects.
/// </summary>
public interface IProjectService
{
    Task<IEnumerable<Project>> GetAllProjectsAsync();
    Task<IEnumerable<Project>> GetProjectsByStatusAsync(ProjectStatus status);
    Task<IEnumerable<Project>> GetProjectsByTeamAsync(string teamName);
    Task<Project?> GetProjectByIdAsync(int id);
    Task<Project> CreateProjectAsync(Project project);
    Task<Project> UpdateProjectAsync(Project project);
    Task<bool> DeleteProjectAsync(int id);
    Task<bool> AssignTaskToProjectAsync(int taskId, int projectId);
    Task<bool> RemoveTaskFromProjectAsync(int taskId);
    Task<IEnumerable<TaskItem>> GetProjectTasksAsync(int projectId);
    Task<string?> GetProjectCodePathAsync(int projectId);
}
