using AICompanion.App.Jobs;
using AICompanion.App.Services.Interfaces;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Quartz;

namespace AICompanion.Tests.Jobs;

public class TokenRefreshJobTests
{
    private readonly Mock<IZaloService> _mockZaloService = new();
    private readonly Mock<ILogger<TokenRefreshJob>> _mockLogger = new();
    private readonly Mock<IJobExecutionContext> _mockContext = new();

    [Fact]
    public async Task Execute_ShouldCallRefreshTokenIfNeeded()
    {
        // Arrange
        _mockZaloService.Setup(s => s.RefreshTokenIfNeededAsync())
            .Returns(Task.CompletedTask);
        _mockZaloService.Setup(s => s.IsTokenValid()).Returns(true);

        var job = new TokenRefreshJob(_mockZaloService.Object, _mockLogger.Object);

        // Act
        await job.Execute(_mockContext.Object);

        // Assert
        _mockZaloService.Verify(s => s.RefreshTokenIfNeededAsync(), Times.Once);
    }

    [Fact]
    public async Task Execute_WhenTokenValid_ShouldNotThrow()
    {
        // Arrange
        _mockZaloService.Setup(s => s.RefreshTokenIfNeededAsync())
            .Returns(Task.CompletedTask);
        _mockZaloService.Setup(s => s.IsTokenValid()).Returns(true);

        var job = new TokenRefreshJob(_mockZaloService.Object, _mockLogger.Object);

        // Act & Assert
        await job.Invoking(j => j.Execute(_mockContext.Object))
            .Should().NotThrowAsync();
    }

    [Fact]
    public async Task Execute_WhenTokenNotConfigured_ShouldNotThrow()
    {
        // Arrange
        _mockZaloService.Setup(s => s.RefreshTokenIfNeededAsync())
            .ThrowsAsync(new InvalidOperationException("Zalo token not configured"));

        var job = new TokenRefreshJob(_mockZaloService.Object, _mockLogger.Object);

        // Act & Assert
        await job.Invoking(j => j.Execute(_mockContext.Object))
            .Should().NotThrowAsync();
    }

    [Fact]
    public async Task Execute_WhenOtherExceptionThrown_ShouldNotThrow()
    {
        // Arrange
        _mockZaloService.Setup(s => s.RefreshTokenIfNeededAsync())
            .ThrowsAsync(new Exception("Network error"));

        var job = new TokenRefreshJob(_mockZaloService.Object, _mockLogger.Object);

        // Act & Assert
        await job.Invoking(j => j.Execute(_mockContext.Object))
            .Should().NotThrowAsync();
    }

    [Fact]
    public async Task Execute_ShouldCheckTokenValidity()
    {
        // Arrange
        _mockZaloService.Setup(s => s.RefreshTokenIfNeededAsync())
            .Returns(Task.CompletedTask);
        _mockZaloService.Setup(s => s.IsTokenValid()).Returns(false);

        var job = new TokenRefreshJob(_mockZaloService.Object, _mockLogger.Object);

        // Act
        await job.Execute(_mockContext.Object);

        // Assert
        _mockZaloService.Verify(s => s.IsTokenValid(), Times.Once);
    }
}
