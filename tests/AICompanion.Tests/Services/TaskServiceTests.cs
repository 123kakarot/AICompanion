using AICompanion.App.Data.Repositories;
using AICompanion.App.Models;
using AICompanion.App.Models.Dtos;
using AICompanion.App.Models.Enums;
using AICompanion.App.Services;
using AICompanion.App.Services.Interfaces;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace AICompanion.Tests.Services;

public class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _mockRepository = new();
    private readonly Mock<ILogger<TaskService>> _mockLogger = new();
    private readonly TaskService _service;

    public TaskServiceTests()
    {
        _service = new TaskService(_mockRepository.Object, _mockLogger.Object);
    }

    #region CreateTaskAsync Tests

    [Fact]
    public async Task CreateTaskAsync_ShouldCreateTaskWithCorrectProperties()
    {
        // Arrange
        var dto = new TaskCreateDto(
            Title: "Test Task",
            Description: "Test Description",
            Category: TaskCategory.Work,
            Location: "Office",
            Deadline: DateTime.UtcNow.AddDays(1),
            Priority: TaskPriority.High);

        _mockRepository.Setup(r => r.AddAsync(It.IsAny<TaskItem>()))
            .ReturnsAsync((TaskItem t) => { t.Id = 1; return t; });

        // Act
        var result = await _service.CreateTaskAsync(dto);

        // Assert
        result.Title.Should().Be("Test Task");
        result.Description.Should().Be("Test Description");
        result.Category.Should().Be(TaskCategory.Work);
        result.Location.Should().Be("Office");
        result.Priority.Should().Be(TaskPriority.High);
        result.Status.Should().Be(TaskItemStatus.Pending);
    }

    [Fact]
    public async Task CreateTaskAsync_ShouldSetCreatedAtToUtcNow()
    {
        // Arrange
        var dto = new TaskCreateDto(Title: "Test Task");
        var beforeCreate = DateTime.UtcNow;

        _mockRepository.Setup(r => r.AddAsync(It.IsAny<TaskItem>()))
            .ReturnsAsync((TaskItem t) => t);

        // Act
        var result = await _service.CreateTaskAsync(dto);
        var afterCreate = DateTime.UtcNow;

        // Assert
        result.CreatedAt.Should().BeOnOrAfter(beforeCreate);
        result.CreatedAt.Should().BeOnOrBefore(afterCreate);
    }

    #endregion

    #region UpdateTaskAsync Tests

    [Fact]
    public async Task UpdateTaskAsync_WhenTaskExists_ShouldUpdateProperties()
    {
        // Arrange
        var existingTask = new TaskItem
        {
            Id = 1,
            Title = "Old Title",
            Status = TaskItemStatus.Pending
        };

        _mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingTask);
        _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<TaskItem>())).Returns(Task.CompletedTask);

        var dto = new TaskUpdateDto(
            Title: "New Title",
            Priority: TaskPriority.High,
            Status: TaskItemStatus.InProgress);

        // Act
        var result = await _service.UpdateTaskAsync(1, dto);

        // Assert
        result.Should().NotBeNull();
        result!.Title.Should().Be("New Title");
        result.Priority.Should().Be(TaskPriority.High);
        result.Status.Should().Be(TaskItemStatus.InProgress);
        result.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task UpdateTaskAsync_WhenTaskNotFound_ShouldReturnNull()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((TaskItem?)null);

        var dto = new TaskUpdateDto(Title: "New Title");

        // Act
        var result = await _service.UpdateTaskAsync(999, dto);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateTaskAsync_ShouldOnlyUpdateProvidedFields()
    {
        // Arrange
        var existingTask = new TaskItem
        {
            Id = 1,
            Title = "Original Title",
            Description = "Original Description",
            Priority = TaskPriority.Normal
        };

        _mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingTask);
        _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<TaskItem>())).Returns(Task.CompletedTask);

        var dto = new TaskUpdateDto(Title: "Updated Title");

        // Act
        var result = await _service.UpdateTaskAsync(1, dto);

        // Assert
        result!.Title.Should().Be("Updated Title");
        result.Description.Should().Be("Original Description");
        result.Priority.Should().Be(TaskPriority.Normal);
    }

    #endregion

    #region DeleteTaskAsync Tests

    [Fact]
    public async Task DeleteTaskAsync_WhenTaskExists_ShouldSoftDelete()
    {
        // Arrange
        var existingTask = new TaskItem { Id = 1, Title = "Test" };
        _mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingTask);
        _mockRepository.Setup(r => r.SoftDeleteAsync(1)).Returns(Task.CompletedTask);

        // Act
        var result = await _service.DeleteTaskAsync(1);

        // Assert
        result.Should().BeTrue();
        _mockRepository.Verify(r => r.SoftDeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task DeleteTaskAsync_WhenTaskNotFound_ShouldReturnFalse()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((TaskItem?)null);

        // Act
        var result = await _service.DeleteTaskAsync(999);

        // Assert
        result.Should().BeFalse();
        _mockRepository.Verify(r => r.SoftDeleteAsync(It.IsAny<int>()), Times.Never);
    }

    #endregion

    #region GetTaskAsync Tests

    [Fact]
    public async Task GetTaskAsync_ShouldReturnTask()
    {
        // Arrange
        var task = new TaskItem { Id = 1, Title = "Test" };
        _mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(task);

        // Act
        var result = await _service.GetTaskAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
    }

    #endregion

    #region GetTasksAsync Tests

    [Fact]
    public async Task GetTasksAsync_ShouldCallRepositoryWithFilter()
    {
        // Arrange
        var filter = new TaskFilter(Category: TaskCategory.Work, Status: TaskItemStatus.Pending);
        var tasks = new List<TaskItem> { new() { Id = 1, Title = "Work Task" } };
        _mockRepository.Setup(r => r.GetByFilterAsync(filter)).ReturnsAsync(tasks);

        // Act
        var result = await _service.GetTasksAsync(filter);

        // Assert
        result.Should().HaveCount(1);
        _mockRepository.Verify(r => r.GetByFilterAsync(filter), Times.Once);
    }

    #endregion

    #region GetOverdueTasksAsync Tests

    [Fact]
    public async Task GetOverdueTasksAsync_ShouldCallRepository()
    {
        // Arrange
        var overdueTasks = new List<TaskItem>
        {
            new() { Id = 1, Title = "Overdue", Deadline = DateTime.UtcNow.AddDays(-1) }
        };
        _mockRepository.Setup(r => r.GetOverdueAsync()).ReturnsAsync(overdueTasks);

        // Act
        var result = await _service.GetOverdueTasksAsync();

        // Assert
        result.Should().HaveCount(1);
        _mockRepository.Verify(r => r.GetOverdueAsync(), Times.Once);
    }

    #endregion

    #region GetTasksByLocationAsync Tests

    [Fact]
    public async Task GetTasksByLocationAsync_ShouldCallRepositoryWithLocation()
    {
        // Arrange
        var tasks = new List<TaskItem> { new() { Id = 1, Location = "Office" } };
        _mockRepository.Setup(r => r.GetByLocationAsync("Office")).ReturnsAsync(tasks);

        // Act
        var result = await _service.GetTasksByLocationAsync("Office");

        // Assert
        result.Should().HaveCount(1);
        _mockRepository.Verify(r => r.GetByLocationAsync("Office"), Times.Once);
    }

    #endregion

    #region GetUpcomingTasksAsync Tests

    [Fact]
    public async Task GetUpcomingTasksAsync_ShouldCallRepositoryWithDeadline()
    {
        // Arrange
        var window = TimeSpan.FromHours(24);
        var tasks = new List<TaskItem> { new() { Id = 1, Deadline = DateTime.UtcNow.AddHours(12) } };
        _mockRepository.Setup(r => r.GetUpcomingAsync(It.IsAny<DateTime>())).ReturnsAsync(tasks);

        // Act
        var result = await _service.GetUpcomingTasksAsync(window);

        // Assert
        result.Should().HaveCount(1);
        _mockRepository.Verify(r => r.GetUpcomingAsync(It.IsAny<DateTime>()), Times.Once);
    }

    #endregion

    #region GetTasksForAISummaryAsync Tests

    [Fact]
    public async Task GetTasksForAISummaryAsync_ShouldReturnOnlyPendingAndInProgress()
    {
        // Arrange
        var tasks = new List<TaskItem>
        {
            new() { Id = 1, Status = TaskItemStatus.Pending },
            new() { Id = 2, Status = TaskItemStatus.InProgress },
            new() { Id = 3, Status = TaskItemStatus.Completed },
            new() { Id = 4, Status = TaskItemStatus.Cancelled }
        };
        _mockRepository.Setup(r => r.GetByFilterAsync(It.IsAny<TaskFilter>())).ReturnsAsync(tasks);

        // Act
        var result = (await _service.GetTasksForAISummaryAsync()).ToList();

        // Assert
        result.Should().HaveCount(2);
        result.Should().OnlyContain(t =>
            t.Status == TaskItemStatus.Pending ||
            t.Status == TaskItemStatus.InProgress);
    }

    #endregion

    #region CompleteTaskAsync Tests

    [Fact]
    public async Task CompleteTaskAsync_WhenTaskExists_ShouldSetStatusToCompleted()
    {
        // Arrange
        var task = new TaskItem { Id = 1, Title = "Test", Status = TaskItemStatus.InProgress };
        _mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(task);
        _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<TaskItem>())).Returns(Task.CompletedTask);

        // Act
        var result = await _service.CompleteTaskAsync(1);

        // Assert
        result.Should().BeTrue();
        task.Status.Should().Be(TaskItemStatus.Completed);
        task.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task CompleteTaskAsync_WhenTaskNotFound_ShouldReturnFalse()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((TaskItem?)null);

        // Act
        var result = await _service.CompleteTaskAsync(999);

        // Assert
        result.Should().BeFalse();
    }

    #endregion

    #region GetStatisticsAsync Tests

    [Fact]
    public async Task GetStatisticsAsync_ShouldReturnCorrectCounts()
    {
        // Arrange
        var today = DateTime.UtcNow.Date;
        var tasks = new List<TaskItem>
        {
            new() { Id = 1, Status = TaskItemStatus.Pending },
            new() { Id = 2, Status = TaskItemStatus.Pending },
            new() { Id = 3, Status = TaskItemStatus.InProgress },
            new() { Id = 4, Status = TaskItemStatus.Completed, UpdatedAt = today },
            new() { Id = 5, Status = TaskItemStatus.Completed, UpdatedAt = today.AddDays(-2) },
            new() { Id = 6, Deadline = DateTime.UtcNow.AddDays(-1), Status = TaskItemStatus.Pending }
        };
        _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(tasks);

        // Act
        var stats = await _service.GetStatisticsAsync();

        // Assert
        stats.TotalTasks.Should().Be(6);
        stats.PendingTasks.Should().Be(3); // Tasks 1, 2, 6
        stats.OverdueTasks.Should().Be(1); // Task 6
        stats.CompletedToday.Should().Be(1); // Task 4
    }

    [Fact]
    public async Task GetStatisticsAsync_WithNoTasks_ShouldReturnZeros()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<TaskItem>());

        // Act
        var stats = await _service.GetStatisticsAsync();

        // Assert
        stats.TotalTasks.Should().Be(0);
        stats.PendingTasks.Should().Be(0);
        stats.OverdueTasks.Should().Be(0);
        stats.CompletedToday.Should().Be(0);
        stats.CompletedThisWeek.Should().Be(0);
    }

    #endregion
}
