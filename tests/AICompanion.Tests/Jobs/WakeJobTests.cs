using AICompanion.App.Jobs;
using AICompanion.App.Models.Enums;
using AICompanion.App.Services.Interfaces;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Quartz;

namespace AICompanion.Tests.Jobs;

public class WakeJobTests
{
    private readonly Mock<ICompanionStateService> _mockStateService = new();
    private readonly Mock<INotificationService> _mockNotificationService = new();
    private readonly Mock<ILogger<WakeJob>> _mockLogger = new();
    private readonly Mock<IJobExecutionContext> _mockContext = new();

    [Fact]
    public async Task Execute_ShouldSetStatusToAwake()
    {
        // Arrange
        _mockStateService.Setup(s => s.SetStatusAsync(It.IsAny<CompanionStatus>()))
            .Returns(Task.CompletedTask);
        _mockStateService.Setup(s => s.RecordWakeTimeAsync(It.IsAny<DateTime>()))
            .Returns(Task.CompletedTask);

        var job = new WakeJob(_mockStateService.Object, _mockNotificationService.Object, _mockLogger.Object);

        // Act
        await job.Execute(_mockContext.Object);

        // Assert
        _mockStateService.Verify(s => s.SetStatusAsync(CompanionStatus.Awake), Times.Once);
    }

    [Fact]
    public async Task Execute_ShouldRecordWakeTime()
    {
        // Arrange
        _mockStateService.Setup(s => s.SetStatusAsync(It.IsAny<CompanionStatus>()))
            .Returns(Task.CompletedTask);
        _mockStateService.Setup(s => s.RecordWakeTimeAsync(It.IsAny<DateTime>()))
            .Returns(Task.CompletedTask);

        var job = new WakeJob(_mockStateService.Object, _mockNotificationService.Object, _mockLogger.Object);

        // Act
        await job.Execute(_mockContext.Object);

        // Assert
        _mockStateService.Verify(s => s.RecordWakeTimeAsync(It.IsAny<DateTime>()), Times.Once);
    }

    [Fact]
    public async Task Execute_ShouldShowToastNotification()
    {
        // Arrange
        _mockStateService.Setup(s => s.SetStatusAsync(It.IsAny<CompanionStatus>()))
            .Returns(Task.CompletedTask);
        _mockStateService.Setup(s => s.RecordWakeTimeAsync(It.IsAny<DateTime>()))
            .Returns(Task.CompletedTask);

        var job = new WakeJob(_mockStateService.Object, _mockNotificationService.Object, _mockLogger.Object);

        // Act
        await job.Execute(_mockContext.Object);

        // Assert
        _mockNotificationService.Verify(
            s => s.ShowToast(It.Is<string>(t => t.Contains("Morning")), It.IsAny<string>()),
            Times.Once);
    }

    [Fact]
    public async Task Execute_WhenServiceFails_ShouldThrowJobExecutionException()
    {
        // Arrange
        _mockStateService.Setup(s => s.SetStatusAsync(It.IsAny<CompanionStatus>()))
            .ThrowsAsync(new Exception("Database error"));

        var job = new WakeJob(_mockStateService.Object, _mockNotificationService.Object, _mockLogger.Object);

        // Act & Assert
        await job.Invoking(j => j.Execute(_mockContext.Object))
            .Should().ThrowAsync<JobExecutionException>();
    }
}
