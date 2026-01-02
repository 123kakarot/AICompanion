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

public class CompanionBrainServiceTests
{
    private readonly Mock<IClaudeService> _mockClaude = new();
    private readonly Mock<ITaskService> _mockTasks = new();
    private readonly Mock<ICompanionStateService> _mockState = new();
    private readonly Mock<IMessageRepository> _mockMessages = new();
    private readonly Mock<ILogger<CompanionBrainService>> _mockLogger = new();
    private readonly CompanionBrainService _service;

    public CompanionBrainServiceTests()
    {
        _mockState.Setup(s => s.CurrentStatus).Returns(CompanionStatus.Awake);

        _service = new CompanionBrainService(
            _mockClaude.Object,
            _mockTasks.Object,
            _mockState.Object,
            _mockMessages.Object,
            _mockLogger.Object);
    }

    #region ProcessUserMessageAsync Tests

    [Fact]
    public async Task ProcessUserMessageAsync_ShouldReturnClaudeResponse()
    {
        // Arrange
        var userId = "user123";
        var message = "Hello!";
        var expectedResponse = "Hi there! How can I help you today?";

        SetupDefaultMocks();
        _mockClaude.Setup(c => c.GetCompletionAsync(It.IsAny<string>(), It.IsAny<IEnumerable<ChatMessage>>()))
            .ReturnsAsync(expectedResponse);
        _mockClaude.Setup(c => c.GetSimpleResponseAsync(It.IsAny<string>()))
            .ReturnsAsync("null");

        // Act
        var result = await _service.ProcessUserMessageAsync(userId, message);

        // Assert
        result.Should().Be(expectedResponse);
    }

    [Fact]
    public async Task ProcessUserMessageAsync_ShouldStoreMessages()
    {
        // Arrange
        var userId = "user123";
        var message = "Test message";

        SetupDefaultMocks();
        _mockClaude.Setup(c => c.GetCompletionAsync(It.IsAny<string>(), It.IsAny<IEnumerable<ChatMessage>>()))
            .ReturnsAsync("Response");
        _mockClaude.Setup(c => c.GetSimpleResponseAsync(It.IsAny<string>()))
            .ReturnsAsync("null");

        // Act
        await _service.ProcessUserMessageAsync(userId, message);

        // Assert
        _mockMessages.Verify(m => m.AddAsync(It.Is<Message>(msg =>
            msg.ZaloUserId == userId && msg.Direction == MessageDirection.Inbound)), Times.Once);
        _mockMessages.Verify(m => m.AddAsync(It.Is<Message>(msg =>
            msg.ZaloUserId == userId && msg.Direction == MessageDirection.Outbound)), Times.Once);
    }

    [Fact]
    public async Task ProcessUserMessageAsync_WhenTaskExtracted_ShouldCreateTask()
    {
        // Arrange
        var userId = "user123";
        var message = "Remind me to call John tomorrow";
        var taskJson = """{"title":"Call John","deadline":"2025-12-19"}""";

        SetupDefaultMocks();
        _mockClaude.SetupSequence(c => c.GetSimpleResponseAsync(It.IsAny<string>()))
            .ReturnsAsync(taskJson);
        _mockClaude.Setup(c => c.GetCompletionAsync(It.IsAny<string>(), It.IsAny<IEnumerable<ChatMessage>>()))
            .ReturnsAsync("I'll remind you to call John tomorrow!");

        // Act
        await _service.ProcessUserMessageAsync(userId, message);

        // Assert
        _mockTasks.Verify(t => t.CreateTaskAsync(It.Is<TaskCreateDto>(dto =>
            dto.Title == "Call John")), Times.Once);
    }

    [Fact]
    public async Task ProcessUserMessageAsync_OnError_ShouldReturnFallbackMessage()
    {
        // Arrange
        var userId = "user123";
        var message = "Test";

        _mockMessages.Setup(m => m.GetByZaloUserIdAsync(userId, It.IsAny<int>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _service.ProcessUserMessageAsync(userId, message);

        // Assert
        result.Should().Contain("trouble processing");
    }

    #endregion

    #region PerformProactiveCheckInAsync Tests

    [Fact]
    public async Task PerformProactiveCheckInAsync_ShouldReturnCheckInMessage()
    {
        // Arrange
        var expectedMessage = "Good morning! You have 2 tasks due today.";

        _mockTasks.Setup(t => t.GetOverdueTasksAsync()).ReturnsAsync(new List<TaskItem>());
        _mockTasks.Setup(t => t.GetUpcomingTasksAsync(It.IsAny<TimeSpan>())).ReturnsAsync(new List<TaskItem>
        {
            new() { Title = "Task 1" },
            new() { Title = "Task 2" }
        });
        _mockTasks.Setup(t => t.GetStatisticsAsync()).ReturnsAsync(new TaskStatistics(5, 3, 0, 1, 5));
        _mockClaude.Setup(c => c.GetSimpleResponseAsync(It.IsAny<string>())).ReturnsAsync(expectedMessage);

        // Act
        var result = await _service.PerformProactiveCheckInAsync();

        // Assert
        result.Should().Be(expectedMessage);
    }

    [Fact]
    public async Task PerformProactiveCheckInAsync_OnError_ShouldReturnFallbackMessage()
    {
        // Arrange
        _mockTasks.Setup(t => t.GetOverdueTasksAsync()).ThrowsAsync(new Exception("Error"));

        // Act
        var result = await _service.PerformProactiveCheckInAsync();

        // Assert
        result.Should().Contain("checking in");
    }

    #endregion

    #region GenerateDailySummaryAsync Tests

    [Fact]
    public async Task GenerateDailySummaryAsync_ShouldReturnSummary()
    {
        // Arrange
        var expectedSummary = "Great day! You completed 5 tasks.";

        _mockTasks.Setup(t => t.GetStatisticsAsync()).ReturnsAsync(new TaskStatistics(10, 3, 1, 5, 20));
        _mockTasks.Setup(t => t.GetTasksForAISummaryAsync()).ReturnsAsync(new List<TaskItem>
        {
            new() { Title = "Task 1" }
        });
        _mockClaude.Setup(c => c.GetSimpleResponseAsync(It.IsAny<string>())).ReturnsAsync(expectedSummary);

        // Act
        var result = await _service.GenerateDailySummaryAsync();

        // Assert
        result.Should().Be(expectedSummary);
    }

    [Fact]
    public async Task GenerateDailySummaryAsync_OnError_ShouldReturnFallbackMessage()
    {
        // Arrange
        _mockTasks.Setup(t => t.GetStatisticsAsync()).ThrowsAsync(new Exception("Error"));

        // Act
        var result = await _service.GenerateDailySummaryAsync();

        // Assert
        result.Should().Contain("unavailable");
    }

    #endregion

    #region ExtractTaskFromMessageAsync Tests

    [Fact]
    public async Task ExtractTaskFromMessageAsync_WithValidTask_ShouldReturnTaskDto()
    {
        // Arrange
        var message = "Remind me to buy groceries tomorrow";
        var taskJson = """{"title":"Buy groceries","category":"Personal","priority":"Normal"}""";

        _mockClaude.Setup(c => c.GetSimpleResponseAsync(It.IsAny<string>())).ReturnsAsync(taskJson);

        // Act
        var result = await _service.ExtractTaskFromMessageAsync(message);

        // Assert
        result.Should().NotBeNull();
        result!.Title.Should().Be("Buy groceries");
        result.Category.Should().Be(TaskCategory.Personal);
    }

    [Fact]
    public async Task ExtractTaskFromMessageAsync_WithCodeBlock_ShouldParseCorrectly()
    {
        // Arrange
        var message = "Test message";
        var taskJson = """
            ```json
            {"title":"Test Task","priority":"High"}
            ```
            """;

        _mockClaude.Setup(c => c.GetSimpleResponseAsync(It.IsAny<string>())).ReturnsAsync(taskJson);

        // Act
        var result = await _service.ExtractTaskFromMessageAsync(message);

        // Assert
        result.Should().NotBeNull();
        result!.Title.Should().Be("Test Task");
        result.Priority.Should().Be(TaskPriority.High);
    }

    [Fact]
    public async Task ExtractTaskFromMessageAsync_WithNoTask_ShouldReturnNull()
    {
        // Arrange
        var message = "Hello, how are you?";
        _mockClaude.Setup(c => c.GetSimpleResponseAsync(It.IsAny<string>())).ReturnsAsync("null");

        // Act
        var result = await _service.ExtractTaskFromMessageAsync(message);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task ExtractTaskFromMessageAsync_WithInvalidJson_ShouldReturnNull()
    {
        // Arrange
        var message = "Test message";
        _mockClaude.Setup(c => c.GetSimpleResponseAsync(It.IsAny<string>())).ReturnsAsync("not valid json");

        // Act
        var result = await _service.ExtractTaskFromMessageAsync(message);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task ExtractTaskFromMessageAsync_WithAllFields_ShouldMapCorrectly()
    {
        // Arrange
        var message = "Test message";
        var taskJson = """
            {
                "title": "Complete report",
                "description": "Finish the quarterly report",
                "category": "Work",
                "location": "Office",
                "deadline": "2025-12-20T10:00:00",
                "priority": "Critical"
            }
            """;

        _mockClaude.Setup(c => c.GetSimpleResponseAsync(It.IsAny<string>())).ReturnsAsync(taskJson);

        // Act
        var result = await _service.ExtractTaskFromMessageAsync(message);

        // Assert
        result.Should().NotBeNull();
        result!.Title.Should().Be("Complete report");
        result.Description.Should().Be("Finish the quarterly report");
        result.Category.Should().Be(TaskCategory.Work);
        result.Location.Should().Be("Office");
        result.Deadline.Should().Be(new DateTime(2025, 12, 20, 10, 0, 0));
        result.Priority.Should().Be(TaskPriority.Critical);
    }

    #endregion

    #region GenerateReminderAsync Tests

    [Fact]
    public async Task GenerateReminderAsync_ShouldReturnReminder()
    {
        // Arrange
        var task = new TaskItem
        {
            Id = 1,
            Title = "Submit report",
            Deadline = DateTime.UtcNow.AddHours(2),
            Priority = TaskPriority.High
        };
        var expectedReminder = "Don't forget: Submit report is due in 2 hours!";

        _mockClaude.Setup(c => c.GetSimpleResponseAsync(It.IsAny<string>())).ReturnsAsync(expectedReminder);

        // Act
        var result = await _service.GenerateReminderAsync(task);

        // Assert
        result.Should().Be(expectedReminder);
    }

    [Fact]
    public async Task GenerateReminderAsync_OnError_ShouldReturnFallbackReminder()
    {
        // Arrange
        var task = new TaskItem { Id = 1, Title = "Test Task" };
        _mockClaude.Setup(c => c.GetSimpleResponseAsync(It.IsAny<string>())).ThrowsAsync(new Exception("API error"));

        // Act
        var result = await _service.GenerateReminderAsync(task);

        // Assert
        result.Should().Contain("Test Task");
    }

    #endregion

    #region GetCurrentContextAsync Tests

    [Fact]
    public async Task GetCurrentContextAsync_ShouldReturnContext()
    {
        // Arrange
        _mockTasks.Setup(t => t.GetStatisticsAsync())
            .ReturnsAsync(new TaskStatistics(10, 5, 2, 3, 15));
        _mockTasks.Setup(t => t.GetUpcomingTasksAsync(It.IsAny<TimeSpan>()))
            .ReturnsAsync(new List<TaskItem>
            {
                new() { Deadline = DateTime.UtcNow.AddDays(1) }
            });
        _mockState.Setup(s => s.CurrentStatus).Returns(CompanionStatus.Awake);

        // Act
        var result = await _service.GetCurrentContextAsync();

        // Assert
        result.Status.Should().Be("Awake");
        result.PendingTaskCount.Should().Be(5);
        result.OverdueTaskCount.Should().Be(2);
        result.CompletedTodayCount.Should().Be(3);
        result.NextDeadline.Should().NotBeNull();
    }

    #endregion

    #region PromptTemplates Tests

    [Fact]
    public void FormatPersonalityPrompt_ShouldReplaceAllPlaceholders()
    {
        // Act
        var result = PromptTemplates.FormatPersonalityPrompt(
            "Awake", 5, 2, "Tomorrow", 3);

        // Assert
        result.Should().Contain("Awake");
        result.Should().Contain("5");
        result.Should().Contain("2");
        result.Should().Contain("Tomorrow");
        result.Should().Contain("3");
        result.Should().NotContain("{status}");
        result.Should().NotContain("{pendingCount}");
    }

    [Fact]
    public void FormatCheckInPrompt_ShouldReplaceAllPlaceholders()
    {
        // Act
        var result = PromptTemplates.FormatCheckInPrompt(3, 5, 10);

        // Assert
        result.Should().Contain("3");
        result.Should().Contain("5");
        result.Should().Contain("10");
        result.Should().NotContain("{overdueCount}");
    }

    [Fact]
    public void FormatDailySummaryPrompt_ShouldReplaceAllPlaceholders()
    {
        // Act
        var result = PromptTemplates.FormatDailySummaryPrompt(5, 10, 2);

        // Assert
        result.Should().Contain("5");
        result.Should().Contain("10");
        result.Should().Contain("2");
        result.Should().NotContain("{completedToday}");
    }

    [Fact]
    public void FormatReminderPrompt_ShouldReplaceAllPlaceholders()
    {
        // Act
        var result = PromptTemplates.FormatReminderPrompt(
            "Test Task", "Tomorrow 9am", "High", "Test description");

        // Assert
        result.Should().Contain("Test Task");
        result.Should().Contain("Tomorrow 9am");
        result.Should().Contain("High");
        result.Should().Contain("Test description");
        result.Should().NotContain("{title}");
    }

    #endregion

    private void SetupDefaultMocks()
    {
        _mockTasks.Setup(t => t.GetStatisticsAsync())
            .ReturnsAsync(new TaskStatistics(10, 5, 2, 3, 15));
        _mockTasks.Setup(t => t.GetUpcomingTasksAsync(It.IsAny<TimeSpan>()))
            .ReturnsAsync(new List<TaskItem>());
        _mockMessages.Setup(m => m.GetByZaloUserIdAsync(It.IsAny<string>(), It.IsAny<int>()))
            .ReturnsAsync(new List<Message>());
        _mockMessages.Setup(m => m.AddAsync(It.IsAny<Message>()))
            .ReturnsAsync((Message m) => m);
    }
}
