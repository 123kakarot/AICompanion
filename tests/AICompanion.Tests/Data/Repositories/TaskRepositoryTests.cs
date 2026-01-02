using AICompanion.App.Models;
using AICompanion.App.Models.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AICompanion.Tests.Data.Repositories;

public class TaskRepositoryTests
{
    private static TestDbContext CreateTestContext()
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new TestDbContext(options);
    }

    [Fact]
    public async Task AddTask_ShouldAddTaskAndReturnWithId()
    {
        // Arrange
        using var context = CreateTestContext();
        var task = new TaskItem
        {
            Title = "Test Task",
            Description = "Test Description",
            Priority = TaskPriority.High,
            Status = TaskItemStatus.Pending
        };

        // Act
        context.Tasks.Add(task);
        await context.SaveChangesAsync();

        // Assert
        task.Id.Should().BeGreaterThan(0);
        task.Title.Should().Be("Test Task");
    }

    [Fact]
    public async Task GetTaskById_ShouldReturnTask_WhenExists()
    {
        // Arrange
        using var context = CreateTestContext();
        var task = new TaskItem { Title = "Find Me", Priority = TaskPriority.Normal };
        context.Tasks.Add(task);
        await context.SaveChangesAsync();

        // Act
        var result = await context.Tasks.FindAsync(task.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Title.Should().Be("Find Me");
    }

    [Fact]
    public async Task GetTaskById_ShouldReturnNull_WhenNotExists()
    {
        // Arrange
        using var context = CreateTestContext();

        // Act
        var result = await context.Tasks.FindAsync(999);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByStatus_ShouldReturnTasksWithMatchingStatus()
    {
        // Arrange
        using var context = CreateTestContext();
        context.Tasks.Add(new TaskItem { Title = "Pending 1", Status = TaskItemStatus.Pending });
        context.Tasks.Add(new TaskItem { Title = "Pending 2", Status = TaskItemStatus.Pending });
        context.Tasks.Add(new TaskItem { Title = "Completed", Status = TaskItemStatus.Completed });
        await context.SaveChangesAsync();

        // Act
        var result = await context.Tasks.Where(t => t.Status == TaskItemStatus.Pending).ToListAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Should().AllSatisfy(t => t.Status.Should().Be(TaskItemStatus.Pending));
    }

    [Fact]
    public async Task GetByPriority_ShouldReturnTasksWithMatchingPriority()
    {
        // Arrange
        using var context = CreateTestContext();
        context.Tasks.Add(new TaskItem { Title = "High 1", Priority = TaskPriority.High });
        context.Tasks.Add(new TaskItem { Title = "Low", Priority = TaskPriority.Low });
        context.Tasks.Add(new TaskItem { Title = "High 2", Priority = TaskPriority.High });
        await context.SaveChangesAsync();

        // Act
        var result = await context.Tasks.Where(t => t.Priority == TaskPriority.High).ToListAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Should().AllSatisfy(t => t.Priority.Should().Be(TaskPriority.High));
    }

    [Fact]
    public async Task GetOverdue_ShouldReturnOverdueTasks()
    {
        // Arrange
        using var context = CreateTestContext();
        context.Tasks.Add(new TaskItem
        {
            Title = "Overdue",
            Deadline = DateTime.UtcNow.AddDays(-1),
            Status = TaskItemStatus.Pending
        });
        context.Tasks.Add(new TaskItem
        {
            Title = "Future",
            Deadline = DateTime.UtcNow.AddDays(1),
            Status = TaskItemStatus.Pending
        });
        context.Tasks.Add(new TaskItem
        {
            Title = "Completed Overdue",
            Deadline = DateTime.UtcNow.AddDays(-1),
            Status = TaskItemStatus.Completed
        });
        await context.SaveChangesAsync();

        // Act
        var result = await context.Tasks
            .Where(t => t.Deadline < DateTime.UtcNow && t.Status != TaskItemStatus.Completed)
            .ToListAsync();

        // Assert
        result.Should().HaveCount(1);
        result.First().Title.Should().Be("Overdue");
    }

    [Fact]
    public async Task UpdateTask_ShouldUpdateTask()
    {
        // Arrange
        using var context = CreateTestContext();
        var task = new TaskItem { Title = "Original" };
        context.Tasks.Add(task);
        await context.SaveChangesAsync();

        // Act
        task.Title = "Updated";
        context.Tasks.Update(task);
        await context.SaveChangesAsync();

        // Assert
        var result = await context.Tasks.FindAsync(task.Id);
        result!.Title.Should().Be("Updated");
    }

    [Fact]
    public async Task DeleteTask_ShouldRemoveTask()
    {
        // Arrange
        using var context = CreateTestContext();
        var task = new TaskItem { Title = "To Delete" };
        context.Tasks.Add(task);
        await context.SaveChangesAsync();

        // Act
        context.Tasks.Remove(task);
        await context.SaveChangesAsync();

        // Assert
        var result = await context.Tasks.FindAsync(task.Id);
        result.Should().BeNull();
    }

    [Fact]
    public async Task SoftDelete_ShouldSetDeletedAt()
    {
        // Arrange
        using var context = CreateTestContext();
        var task = new TaskItem { Title = "Soft Delete" };
        context.Tasks.Add(task);
        await context.SaveChangesAsync();

        // Act
        task.DeletedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();

        // Assert - bypass query filter
        var result = await context.Tasks.IgnoreQueryFilters().FirstOrDefaultAsync(t => t.Id == task.Id);
        result.Should().NotBeNull();
        result!.DeletedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task SoftDeleteFilter_ShouldExcludeDeletedTasks()
    {
        // Arrange
        using var context = CreateTestContext();
        context.Tasks.Add(new TaskItem { Title = "Active" });
        context.Tasks.Add(new TaskItem { Title = "Deleted", DeletedAt = DateTime.UtcNow });
        await context.SaveChangesAsync();

        // Act
        var result = await context.Tasks.ToListAsync();

        // Assert
        result.Should().HaveCount(1);
        result.First().Title.Should().Be("Active");
    }
}
