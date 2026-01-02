using AICompanion.App.Models;
using AICompanion.App.Models.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Data;

/// <summary>
/// Seeds sample Task data into the database on startup.
/// </summary>
public static class TaskDataSeeder
{
    public static async Task SeedAsync(AppDbContext context, ILogger? logger = null)
    {
        // Check if already seeded
        if (await context.Tasks.AnyAsync())
        {
            logger?.LogDebug("Task data already seeded, skipping.");
            return;
        }

        logger?.LogInformation("Seeding sample Task data...");

        var workers = await context.AiWorkers.ToListAsync();
        var tasks = GetSeedData(workers);

        await context.Tasks.AddRangeAsync(tasks);
        await context.SaveChangesAsync();

        logger?.LogInformation("Seeded {Count} sample tasks", tasks.Count);
    }

    private static List<TaskItem> GetSeedData(List<AiWorker> workers)
    {
        var now = DateTime.UtcNow;
        var atlas = workers.FirstOrDefault(w => w.WorkerId == "AI_001");
        var nova = workers.FirstOrDefault(w => w.WorkerId == "AI_002");
        var pixel = workers.FirstOrDefault(w => w.WorkerId == "AI_004");

        return new List<TaskItem>
        {
            new TaskItem
            {
                Title = "Review API authentication implementation",
                Description = "Check OAuth2 flow and JWT token validation in the API controllers",
                Category = TaskCategory.Work,
                Priority = TaskPriority.High,
                Status = TaskItemStatus.Pending,
                Deadline = now.AddDays(2),
                AssignedWorkerId = atlas?.Id,
                CreatedAt = now,
                UpdatedAt = now
            },
            new TaskItem
            {
                Title = "Optimize database queries for user dashboard",
                Description = "Reduce N+1 queries and add proper indexing for performance",
                Category = TaskCategory.Work,
                Priority = TaskPriority.Normal,
                Status = TaskItemStatus.Pending,
                Deadline = now.AddDays(3),
                AssignedWorkerId = nova?.Id,
                CreatedAt = now,
                UpdatedAt = now
            },
            new TaskItem
            {
                Title = "Implement dark mode for main window",
                Description = "Add theme switching capability with user preference persistence",
                Category = TaskCategory.Work,
                Priority = TaskPriority.Normal,
                Status = TaskItemStatus.InProgress,
                Deadline = now.AddDays(5),
                AssignedWorkerId = pixel?.Id,
                CreatedAt = now,
                UpdatedAt = now
            },
            new TaskItem
            {
                Title = "Write unit tests for task service",
                Description = "Achieve 80%+ code coverage for TaskService and TaskRepository",
                Category = TaskCategory.Work,
                Priority = TaskPriority.High,
                Status = TaskItemStatus.Pending,
                Deadline = now.AddDays(1),
                CreatedAt = now,
                UpdatedAt = now
            },
            new TaskItem
            {
                Title = "Update API documentation",
                Description = "Document all endpoints in Swagger with examples and error codes",
                Category = TaskCategory.Routine,
                Priority = TaskPriority.Low,
                Status = TaskItemStatus.Pending,
                Deadline = now.AddDays(7),
                CreatedAt = now,
                UpdatedAt = now
            },
            new TaskItem
            {
                Title = "Fix memory leak in background service",
                Description = "Investigate and resolve memory leak in the Quartz scheduling service",
                Category = TaskCategory.Urgent,
                Priority = TaskPriority.Critical,
                Status = TaskItemStatus.Pending,
                Deadline = now.AddHours(8),
                CreatedAt = now.AddDays(-1),
                UpdatedAt = now
            }
        };
    }
}
