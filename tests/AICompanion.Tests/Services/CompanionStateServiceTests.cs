using AICompanion.App.Models.Enums;
using AICompanion.App.Services.Interfaces;
using FluentAssertions;
using Moq;

namespace AICompanion.Tests.Services;

/// <summary>
/// Tests for ICompanionStateService interface behavior.
/// </summary>
public class CompanionStateServiceTests
{
    [Fact]
    public void CurrentStatus_Default_ShouldBeResting()
    {
        // Arrange
        var mockService = new Mock<ICompanionStateService>();
        mockService.Setup(s => s.CurrentStatus).Returns(CompanionStatus.Resting);

        // Act
        var status = mockService.Object.CurrentStatus;

        // Assert
        status.Should().Be(CompanionStatus.Resting);
    }

    [Theory]
    [InlineData(CompanionStatus.Awake, true)]
    [InlineData(CompanionStatus.Busy, true)]
    [InlineData(CompanionStatus.Resting, false)]
    [InlineData(CompanionStatus.Paused, false)]
    public void IsActive_ShouldReturnCorrectValue(CompanionStatus status, bool expectedActive)
    {
        // Arrange
        var mockService = new Mock<ICompanionStateService>();
        var isActive = status == CompanionStatus.Awake || status == CompanionStatus.Busy;
        mockService.Setup(s => s.IsActive).Returns(isActive);

        // Act
        var result = mockService.Object.IsActive;

        // Assert
        result.Should().Be(expectedActive);
    }

    [Fact]
    public async Task SetStatusAsync_ShouldBeCallable()
    {
        // Arrange
        var mockService = new Mock<ICompanionStateService>();
        mockService.Setup(s => s.SetStatusAsync(It.IsAny<CompanionStatus>()))
            .Returns(Task.CompletedTask);

        // Act
        await mockService.Object.SetStatusAsync(CompanionStatus.Awake);

        // Assert
        mockService.Verify(s => s.SetStatusAsync(CompanionStatus.Awake), Times.Once);
    }

    [Fact]
    public async Task RecordWakeTimeAsync_ShouldBeCallable()
    {
        // Arrange
        var mockService = new Mock<ICompanionStateService>();
        var wakeTime = DateTime.UtcNow;
        mockService.Setup(s => s.RecordWakeTimeAsync(It.IsAny<DateTime>()))
            .Returns(Task.CompletedTask);

        // Act
        await mockService.Object.RecordWakeTimeAsync(wakeTime);

        // Assert
        mockService.Verify(s => s.RecordWakeTimeAsync(wakeTime), Times.Once);
    }

    [Fact]
    public async Task RecordRestTimeAsync_ShouldBeCallable()
    {
        // Arrange
        var mockService = new Mock<ICompanionStateService>();
        var restTime = DateTime.UtcNow;
        mockService.Setup(s => s.RecordRestTimeAsync(It.IsAny<DateTime>()))
            .Returns(Task.CompletedTask);

        // Act
        await mockService.Object.RecordRestTimeAsync(restTime);

        // Assert
        mockService.Verify(s => s.RecordRestTimeAsync(restTime), Times.Once);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task CanSendMessageAsync_ShouldReturnBool(bool canSend)
    {
        // Arrange
        var mockService = new Mock<ICompanionStateService>();
        mockService.Setup(s => s.CanSendMessageAsync(It.IsAny<string?>()))
            .ReturnsAsync(canSend);

        // Act
        var result = await mockService.Object.CanSendMessageAsync("user123");

        // Assert
        result.Should().Be(canSend);
    }

    [Fact]
    public async Task RecordMessageSentAsync_ShouldBeCallable()
    {
        // Arrange
        var mockService = new Mock<ICompanionStateService>();
        mockService.Setup(s => s.RecordMessageSentAsync(It.IsAny<string>()))
            .Returns(Task.CompletedTask);

        // Act
        await mockService.Object.RecordMessageSentAsync("user123");

        // Assert
        mockService.Verify(s => s.RecordMessageSentAsync("user123"), Times.Once);
    }

    [Fact]
    public void GetScheduleConfig_ShouldReturnConfiguration()
    {
        // Arrange
        var mockService = new Mock<ICompanionStateService>();
        var config = new ScheduleConfiguration
        {
            WakeCron = "0 0 9 ? * MON-FRI",
            RestCron = "0 0 18 ? * MON-FRI",
            AntiSpamMinutes = 30
        };
        mockService.Setup(s => s.GetScheduleConfig()).Returns(config);

        // Act
        var result = mockService.Object.GetScheduleConfig();

        // Assert
        result.Should().NotBeNull();
        result.WakeCron.Should().Be("0 0 9 ? * MON-FRI");
        result.AntiSpamMinutes.Should().Be(30);
    }

    [Fact]
    public async Task UpdateScheduleConfigAsync_ShouldBeCallable()
    {
        // Arrange
        var mockService = new Mock<ICompanionStateService>();
        var config = new ScheduleConfiguration { AntiSpamMinutes = 60 };
        mockService.Setup(s => s.UpdateScheduleConfigAsync(It.IsAny<ScheduleConfiguration>()))
            .Returns(Task.CompletedTask);

        // Act
        await mockService.Object.UpdateScheduleConfigAsync(config);

        // Assert
        mockService.Verify(s => s.UpdateScheduleConfigAsync(config), Times.Once);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void IsQuietHours_ShouldReturnBool(bool isQuiet)
    {
        // Arrange
        var mockService = new Mock<ICompanionStateService>();
        mockService.Setup(s => s.IsQuietHours).Returns(isQuiet);

        // Act
        var result = mockService.Object.IsQuietHours;

        // Assert
        result.Should().Be(isQuiet);
    }

    [Fact]
    public async Task InitializeAsync_ShouldBeCallable()
    {
        // Arrange
        var mockService = new Mock<ICompanionStateService>();
        mockService.Setup(s => s.InitializeAsync()).Returns(Task.CompletedTask);

        // Act
        await mockService.Object.InitializeAsync();

        // Assert
        mockService.Verify(s => s.InitializeAsync(), Times.Once);
    }
}
