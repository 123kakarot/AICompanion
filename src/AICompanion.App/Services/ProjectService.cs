using AICompanion.App.Data;
using AICompanion.App.Models;
using AICompanion.App.Models.Enums;
using AICompanion.App.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Services;

/// <summary>
/// Service for managing projects and their relationships.
/// </summary>
public class ProjectService : IProjectService
{
    private readonly AppDbContext _context;
    private readonly ILogger<ProjectService> _logger;

    public ProjectService(AppDbContext context, ILogger<ProjectService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<Project>> GetAllProjectsAsync()
    {
        try
        {
            return await _context.Projects
                .Include(p => p.Tasks)
                .OrderByDescending(p => p.Priority)
                .ThenBy(p => p.Name)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all projects");
            throw;
        }
    }

    public async Task<IEnumerable<Project>> GetProjectsByStatusAsync(ProjectStatus status)
    {
        try
        {
            return await _context.Projects
                .Include(p => p.Tasks)
                .Where(p => p.Status == status)
                .OrderByDescending(p => p.Priority)
                .ThenBy(p => p.Name)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving projects with status {Status}", status);
            throw;
        }
    }

    public async Task<IEnumerable<Project>> GetProjectsByTeamAsync(string teamName)
    {
        try
        {
            return await _context.Projects
                .Include(p => p.Tasks)
                .Where(p => p.TeamName == teamName)
                .OrderByDescending(p => p.Priority)
                .ThenBy(p => p.Name)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving projects for team {TeamName}", teamName);
            throw;
        }
    }

    public async Task<Project?> GetProjectByIdAsync(int id)
    {
        try
        {
            return await _context.Projects
                .Include(p => p.Tasks)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving project with ID {ProjectId}", id);
            throw;
        }
    }

    public async Task<Project> CreateProjectAsync(Project project)
    {
        try
        {
            project.CreatedAt = DateTime.UtcNow;
            project.UpdatedAt = DateTime.UtcNow;

            await _context.Projects.AddAsync(project);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Created project {ProjectName} with ID {ProjectId}",
                project.Name, project.Id);

            return project;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating project {ProjectName}", project.Name);
            throw;
        }
    }

    public async Task<Project> UpdateProjectAsync(Project project)
    {
        try
        {
            var existing = await _context.Projects.FindAsync(project.Id);
            if (existing == null)
            {
                throw new InvalidOperationException($"Project with ID {project.Id} not found");
            }

            existing.Name = project.Name;
            existing.Description = project.Description;
            existing.RepositoryUrl = project.RepositoryUrl;
            existing.LocalCodePath = project.LocalCodePath;
            existing.TeamName = project.TeamName;
            existing.Status = project.Status;
            existing.Priority = project.Priority;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Updated project {ProjectName} with ID {ProjectId}",
                project.Name, project.Id);

            return existing;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating project with ID {ProjectId}", project.Id);
            throw;
        }
    }

    public async Task<bool> DeleteProjectAsync(int id)
    {
        try
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null)
            {
                _logger.LogWarning("Project with ID {ProjectId} not found for deletion", id);
                return false;
            }

            // Soft delete
            project.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Soft deleted project {ProjectName} with ID {ProjectId}",
                project.Name, id);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting project with ID {ProjectId}", id);
            throw;
        }
    }

    public async Task<bool> AssignTaskToProjectAsync(int taskId, int projectId)
    {
        try
        {
            var task = await _context.Tasks.FindAsync(taskId);
            if (task == null)
            {
                _logger.LogWarning("Task with ID {TaskId} not found", taskId);
                return false;
            }

            var project = await _context.Projects.FindAsync(projectId);
            if (project == null)
            {
                _logger.LogWarning("Project with ID {ProjectId} not found", projectId);
                return false;
            }

            task.ProjectId = projectId;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Assigned task {TaskId} to project {ProjectId}", taskId, projectId);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error assigning task {TaskId} to project {ProjectId}",
                taskId, projectId);
            throw;
        }
    }

    public async Task<bool> RemoveTaskFromProjectAsync(int taskId)
    {
        try
        {
            var task = await _context.Tasks.FindAsync(taskId);
            if (task == null)
            {
                _logger.LogWarning("Task with ID {TaskId} not found", taskId);
                return false;
            }

            task.ProjectId = null;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Removed task {TaskId} from its project", taskId);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing task {TaskId} from project", taskId);
            throw;
        }
    }

    public async Task<IEnumerable<TaskItem>> GetProjectTasksAsync(int projectId)
    {
        try
        {
            return await _context.Tasks
                .Where(t => t.ProjectId == projectId)
                .OrderBy(t => t.Priority)
                .ThenBy(t => t.Deadline)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving tasks for project {ProjectId}", projectId);
            throw;
        }
    }

    public async Task<string?> GetProjectCodePathAsync(int projectId)
    {
        try
        {
            var project = await _context.Projects.FindAsync(projectId);
            if (project == null)
            {
                _logger.LogWarning("Project with ID {ProjectId} not found", projectId);
                return null;
            }

            // Prefer local path if available, otherwise return repository URL
            return !string.IsNullOrEmpty(project.LocalCodePath)
                ? project.LocalCodePath
                : project.RepositoryUrl;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving code path for project {ProjectId}", projectId);
            throw;
        }
    }
}
