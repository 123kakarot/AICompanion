using AICompanion.App.Models;
using AICompanion.App.Models.Dtos;
using AICompanion.App.Models.Enums;

namespace AICompanion.App.Data.Repositories;

/// <summary>
/// Repository interface for TaskItem operations.
/// </summary>
public interface ITaskRepository : IRepository<TaskItem>
{
    Task<IEnumerable<TaskItem>> GetByStatusAsync(TaskItemStatus status);
    Task<IEnumerable<TaskItem>> GetByPriorityAsync(TaskPriority priority);
    Task<IEnumerable<TaskItem>> GetOverdueAsync();
    Task<IEnumerable<TaskItem>> GetByLocationAsync(string location);
    Task<IEnumerable<TaskItem>> GetByFilterAsync(TaskFilter filter);
    Task<IEnumerable<TaskItem>> GetUpcomingAsync(DateTime deadline);
    Task SoftDeleteAsync(int id);
}
