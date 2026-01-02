using AICompanion.App.Models;
using AICompanion.App.Models.Enums;
using FluentAssertions;

namespace AICompanion.Tests.Models;

public class EntityTests
{
    [Fact]
    public void TaskItem_DefaultValues_AreCorrect()
    {
        // Arrange & Act
        var task = new TaskItem();

        // Assert
        task.Priority.Should().Be(TaskPriority.Normal);
        task.Status.Should().Be(TaskItemStatus.Pending);
        task.Category.Should().Be(TaskCategory.General);
        task.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void TaskItem_IsDeleted_ReturnsTrueWhenDeletedAtSet()
    {
        // Arrange
        var task = new TaskItem();

        // Assert - not deleted by default
        task.IsDeleted.Should().BeFalse();

        // Act
        task.DeletedAt = DateTime.UtcNow;

        // Assert - now deleted
        task.IsDeleted.Should().BeTrue();
    }

    [Fact]
    public void CompanionState_DefaultValues_AreCorrect()
    {
        // Arrange & Act
        var state = new CompanionState();

        // Assert
        state.Status.Should().Be(CompanionStatus.Resting);
        state.Schedules.Should().NotBeNull();
        state.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Schedule_DefaultValues_AreCorrect()
    {
        // Arrange & Act
        var schedule = new Schedule();

        // Assert
        schedule.IsActive.Should().BeTrue();
        schedule.CronExpression.Should().BeEmpty();
        schedule.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Message_DefaultValues_AreCorrect()
    {
        // Arrange & Act
        var message = new Message();

        // Assert
        message.IsRead.Should().BeFalse();
        message.SentAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        message.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void ZaloToken_IsExpired_ReturnsTrue_WhenPastExpiry()
    {
        // Arrange
        var token = new ZaloToken
        {
            AccessToken = "test",
            RefreshToken = "test",
            ExpiresAt = DateTime.UtcNow.AddHours(-1)
        };

        // Assert
        token.IsExpired.Should().BeTrue();
    }

    [Fact]
    public void ZaloToken_IsExpired_ReturnsFalse_WhenNotExpired()
    {
        // Arrange
        var token = new ZaloToken
        {
            AccessToken = "test",
            RefreshToken = "test",
            ExpiresAt = DateTime.UtcNow.AddHours(1)
        };

        // Assert
        token.IsExpired.Should().BeFalse();
    }
}
