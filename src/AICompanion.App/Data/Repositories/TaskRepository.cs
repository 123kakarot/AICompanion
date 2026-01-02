using AICompanion.App.Models;
using AICompanion.App.Models.Dtos;
using AICompanion.App.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace AICompanion.App.Data.Repositories;

/// <summary>
/// Repository implementation for TaskItem operations.
/// Uses IDbContextFactory for thread-safe DbContext creation.
/// </summary>
public class TaskRepository : ITaskRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public TaskRepository(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<TaskItem?> GetByIdAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Tasks.FindAsync(id);
    }

    public async Task<IEnumerable<TaskItem>> GetAllAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Tasks.ToListAsync();
    }

    public async Task<TaskItem> AddAsync(TaskItem entity)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        context.Tasks.Add(entity);
        await context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(TaskItem entity)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        context.Tasks.Update(entity);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var task = await context.Tasks.FindAsync(id);
        if (task != null)
        {
            context.Tasks.Remove(task);
            await context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<TaskItem>> GetByStatusAsync(TaskItemStatus status)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Tasks
            .Where(t => t.Status == status)
            .OrderBy(t => t.Deadline)
            .ToListAsync();
    }

    public async Task<IEnumerable<TaskItem>> GetByPriorityAsync(TaskPriority priority)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Tasks
            .Where(t => t.Priority == priority)
            .OrderBy(t => t.Deadline)
            .ToListAsync();
    }

    public async Task<IEnumerable<TaskItem>> GetOverdueAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Tasks
            .Where(t => t.Deadline < DateTime.UtcNow && t.Status != TaskItemStatus.Completed)
            .OrderBy(t => t.Deadline)
            .ToListAsync();
    }

    public async Task<IEnumerable<TaskItem>> GetByLocationAsync(string location)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Tasks
            .Where(t => t.Location == location)
            .OrderBy(t => t.Priority)
            .ThenBy(t => t.Deadline)
            .ToListAsync();
    }

    public async Task SoftDeleteAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var task = await context.Tasks.IgnoreQueryFilters().FirstOrDefaultAsync(t => t.Id == id);
        if (task != null)
        {
            task.DeletedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<TaskItem>> GetByFilterAsync(TaskFilter filter)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        Console.WriteLine($"[TaskRepository] GetByFilterAsync called - IncludeDeleted: {filter.IncludeDeleted}");

        var query = filter.IncludeDeleted
            ? context.Tasks.IgnoreQueryFilters()
            : context.Tasks.AsQueryable();

        // Include assigned worker for display (can be null)
        query = query.Include(t => t.AssignedWorker);

        if (filter.Category.HasValue)
            query = query.Where(t => t.Category == filter.Category);

        if (filter.Status.HasValue)
            query = query.Where(t => t.Status == filter.Status);

        if (filter.MinPriority.HasValue)
            query = query.Where(t => t.Priority >= filter.MinPriority);

        if (!string.IsNullOrEmpty(filter.Location))
            query = query.Where(t => t.Location == filter.Location);

        if (filter.DeadlineBefore.HasValue)
            query = query.Where(t => t.Deadline != null && t.Deadline < filter.DeadlineBefore);

        if (filter.DeadlineAfter.HasValue)
            query = query.Where(t => t.Deadline != null && t.Deadline > filter.DeadlineAfter);

        query = query.OrderBy(t => t.Deadline ?? DateTime.MaxValue)
                     .ThenByDescending(t => t.Priority);

        if (filter.Skip.HasValue)
            query = query.Skip(filter.Skip.Value);

        if (filter.Take.HasValue)
            query = query.Take(filter.Take.Value);

        return await query.ToListAsync();
    }

    public async Task<IEnumerable<TaskItem>> GetUpcomingAsync(DateTime deadline)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Tasks
            .Where(t => t.Deadline != null && t.Deadline <= deadline && t.Status != TaskItemStatus.Completed)
            .OrderBy(t => t.Deadline)
            .ToListAsync();
    }
}
