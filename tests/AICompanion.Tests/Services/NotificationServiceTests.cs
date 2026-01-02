using AICompanion.App.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace AICompanion.Tests.Services;

public class NotificationServiceTests
{
    private readonly Mock<ILogger<NotificationService>> _mockLogger = new();

    [Fact]
    public void ShowToast_ShouldNotThrow()
    {
        // Arrange
        var service = new NotificationService(_mockLogger.Object);

        // Act & Assert
        var act = () => service.ShowToast("Test Title", "Test Message");
        act.Should().NotThrow();
    }

    [Fact]
    public void ShowReminder_ShouldNotThrow()
    {
        // Arrange
        var service = new NotificationService(_mockLogger.Object);

        // Act & Assert
        var act = () => service.ShowReminder("Reminder Title", "Reminder Message", "action-123");
        act.Should().NotThrow();
    }

    [Fact]
    public void ShowError_ShouldNotThrow()
    {
        // Arrange
        var service = new NotificationService(_mockLogger.Object);

        // Act & Assert
        var act = () => service.ShowError("Error Title", "Error details here");
        act.Should().NotThrow();
    }

    [Fact]
    public void ClearAll_ShouldNotThrow()
    {
        // Arrange
        var service = new NotificationService(_mockLogger.Object);

        // Act & Assert
        var act = () => service.ClearAll();
        act.Should().NotThrow();
    }

    [Theory]
    [InlineData("", "Message")]
    [InlineData("Title", "")]
    [InlineData("", "")]
    public void ShowToast_WithEmptyStrings_ShouldNotThrow(string title, string message)
    {
        // Arrange
        var service = new NotificationService(_mockLogger.Object);

        // Act & Assert
        var act = () => service.ShowToast(title, message);
        act.Should().NotThrow();
    }
}
