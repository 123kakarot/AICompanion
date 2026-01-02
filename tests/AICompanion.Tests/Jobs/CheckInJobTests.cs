using AICompanion.App.Jobs;
using AICompanion.App.Services.Interfaces;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Quartz;

namespace AICompanion.Tests.Jobs;

public class CheckInJobTests
{
    private readonly Mock<ICompanionStateService> _mockStateService = new();
    private readonly Mock<INotificationService> _mockNotificationService = new();
    private readonly Mock<ILogger<CheckInJob>> _mockLogger = new();
    private readonly Mock<IJobExecutionContext> _mockContext = new();

    [Fact]
    public async Task Execute_WhenNotActive_ShouldSkip()
    {
        // Arrange
        _mockStateService.Setup(s => s.IsActive).Returns(false);

        var job = new CheckInJob(_mockStateService.Object, _mockNotificationService.Object, _mockLogger.Object);

        // Act
        await job.Execute(_mockContext.Object);

        // Assert
        _mockNotificationService.Verify(
            s => s.ShowReminder(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task Execute_WhenQuietHours_ShouldSkip()
    {
        // Arrange
        _mockStateService.Setup(s => s.IsActive).Returns(true);
        _mockStateService.Setup(s => s.IsQuietHours).Returns(true);

        var job = new CheckInJob(_mockStateService.Object, _mockNotificationService.Object, _mockLogger.Object);

        // Act
        await job.Execute(_mockContext.Object);

        // Assert
        _mockNotificationService.Verify(
            s => s.ShowReminder(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task Execute_WhenThrottled_ShouldSkip()
    {
        // Arrange
        _mockStateService.Setup(s => s.IsActive).Returns(true);
        _mockStateService.Setup(s => s.IsQuietHours).Returns(false);
        _mockStateService.Setup(s => s.CanSendMessageAsync(It.IsAny<string?>()))
            .ReturnsAsync(false);

        var job = new CheckInJob(_mockStateService.Object, _mockNotificationService.Object, _mockLogger.Object);

        // Act
        await job.Execute(_mockContext.Object);

        // Assert
        _mockNotificationService.Verify(
            s => s.ShowReminder(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task Execute_WhenActiveAndNotThrottled_ShouldShowReminder()
    {
        // Arrange
        _mockStateService.Setup(s => s.IsActive).Returns(true);
        _mockStateService.Setup(s => s.IsQuietHours).Returns(false);
        _mockStateService.Setup(s => s.CanSendMessageAsync(It.IsAny<string?>()))
            .ReturnsAsync(true);

        var job = new CheckInJob(_mockStateService.Object, _mockNotificationService.Object, _mockLogger.Object);

        // Act
        await job.Execute(_mockContext.Object);

        // Assert
        _mockNotificationService.Verify(
            s => s.ShowReminder(
                It.Is<string>(t => t.Contains("Check-in")),
                It.IsAny<string>(),
                It.Is<string>(id => id == "checkin")),
            Times.Once);
    }

    [Fact]
    public async Task Execute_WhenExceptionThrown_ShouldNotRethrow()
    {
        // Arrange
        _mockStateService.Setup(s => s.IsActive).Returns(true);
        _mockStateService.Setup(s => s.IsQuietHours).Returns(false);
        _mockStateService.Setup(s => s.CanSendMessageAsync(It.IsAny<string?>()))
            .ThrowsAsync(new Exception("Test exception"));

        var job = new CheckInJob(_mockStateService.Object, _mockNotificationService.Object, _mockLogger.Object);

        // Act & Assert - should not throw
        await job.Invoking(j => j.Execute(_mockContext.Object))
            .Should().NotThrowAsync();
    }
}
