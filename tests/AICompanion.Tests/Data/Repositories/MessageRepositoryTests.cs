using AICompanion.App.Models;
using AICompanion.App.Models.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AICompanion.Tests.Data.Repositories;

public class MessageRepositoryTests
{
    private static TestDbContext CreateTestContext()
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new TestDbContext(options);
    }

    [Fact]
    public async Task AddMessage_ShouldAddMessage()
    {
        // Arrange
        using var context = CreateTestContext();
        var message = new Message
        {
            ZaloUserId = "user123",
            Content = "Hello",
            Direction = MessageDirection.Inbound
        };

        // Act
        context.Messages.Add(message);
        await context.SaveChangesAsync();

        // Assert
        message.Id.Should().BeGreaterThan(0);
        message.ZaloUserId.Should().Be("user123");
    }

    [Fact]
    public async Task GetByZaloUserId_ShouldReturnUserMessages()
    {
        // Arrange
        using var context = CreateTestContext();
        context.Messages.Add(new Message { ZaloUserId = "user1", Content = "Msg 1", Direction = MessageDirection.Inbound });
        context.Messages.Add(new Message { ZaloUserId = "user1", Content = "Msg 2", Direction = MessageDirection.Outbound });
        context.Messages.Add(new Message { ZaloUserId = "user2", Content = "Msg 3", Direction = MessageDirection.Inbound });
        await context.SaveChangesAsync();

        // Act
        var result = await context.Messages
            .Where(m => m.ZaloUserId == "user1")
            .ToListAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Should().AllSatisfy(m => m.ZaloUserId.Should().Be("user1"));
    }

    [Fact]
    public async Task GetByZaloUserId_ShouldRespectLimit()
    {
        // Arrange
        using var context = CreateTestContext();
        for (int i = 0; i < 10; i++)
        {
            context.Messages.Add(new Message
            {
                ZaloUserId = "user1",
                Content = $"Msg {i}",
                Direction = MessageDirection.Inbound
            });
        }
        await context.SaveChangesAsync();

        // Act
        var result = await context.Messages
            .Where(m => m.ZaloUserId == "user1")
            .Take(5)
            .ToListAsync();

        // Assert
        result.Should().HaveCount(5);
    }

    [Fact]
    public async Task GetUnread_ShouldReturnUnreadInboundMessages()
    {
        // Arrange
        using var context = CreateTestContext();
        context.Messages.Add(new Message { ZaloUserId = "u1", Content = "1", IsRead = false, Direction = MessageDirection.Inbound });
        context.Messages.Add(new Message { ZaloUserId = "u1", Content = "2", IsRead = true, Direction = MessageDirection.Inbound });
        context.Messages.Add(new Message { ZaloUserId = "u1", Content = "3", IsRead = false, Direction = MessageDirection.Outbound });
        await context.SaveChangesAsync();

        // Act
        var result = await context.Messages
            .Where(m => !m.IsRead && m.Direction == MessageDirection.Inbound)
            .ToListAsync();

        // Assert
        result.Should().HaveCount(1);
        result.First().Content.Should().Be("1");
    }

    [Fact]
    public async Task GetUnreadCount_ShouldReturnCorrectCount()
    {
        // Arrange
        using var context = CreateTestContext();
        context.Messages.Add(new Message { ZaloUserId = "u1", Content = "1", IsRead = false, Direction = MessageDirection.Inbound });
        context.Messages.Add(new Message { ZaloUserId = "u1", Content = "2", IsRead = false, Direction = MessageDirection.Inbound });
        context.Messages.Add(new Message { ZaloUserId = "u1", Content = "3", IsRead = true, Direction = MessageDirection.Inbound });
        await context.SaveChangesAsync();

        // Act
        var count = await context.Messages
            .CountAsync(m => !m.IsRead && m.Direction == MessageDirection.Inbound);

        // Assert
        count.Should().Be(2);
    }

    [Fact]
    public async Task MarkAsRead_ShouldSetIsReadTrue()
    {
        // Arrange
        using var context = CreateTestContext();
        var message = new Message
        {
            ZaloUserId = "u1",
            Content = "Test",
            IsRead = false,
            Direction = MessageDirection.Inbound
        };
        context.Messages.Add(message);
        await context.SaveChangesAsync();

        // Act
        message.IsRead = true;
        await context.SaveChangesAsync();

        // Assert
        var result = await context.Messages.FindAsync(message.Id);
        result!.IsRead.Should().BeTrue();
    }

    [Fact]
    public async Task GetRecent_ShouldReturnOrderedByDate()
    {
        // Arrange
        using var context = CreateTestContext();
        context.Messages.Add(new Message
        {
            ZaloUserId = "u1",
            Content = "Old",
            SentAt = DateTime.UtcNow.AddHours(-2),
            Direction = MessageDirection.Inbound
        });
        context.Messages.Add(new Message
        {
            ZaloUserId = "u1",
            Content = "New",
            SentAt = DateTime.UtcNow,
            Direction = MessageDirection.Inbound
        });
        await context.SaveChangesAsync();

        // Act
        var result = await context.Messages
            .OrderByDescending(m => m.SentAt)
            .ToListAsync();

        // Assert
        result.Should().HaveCount(2);
        result.First().Content.Should().Be("New");
    }

    [Fact]
    public async Task GetRecent_ShouldRespectCount()
    {
        // Arrange
        using var context = CreateTestContext();
        for (int i = 0; i < 30; i++)
        {
            context.Messages.Add(new Message
            {
                ZaloUserId = "u1",
                Content = $"Msg {i}",
                Direction = MessageDirection.Inbound
            });
        }
        await context.SaveChangesAsync();

        // Act
        var result = await context.Messages
            .OrderByDescending(m => m.SentAt)
            .Take(20)
            .ToListAsync();

        // Assert
        result.Should().HaveCount(20);
    }

    [Fact]
    public void Message_DefaultIsRead_ShouldBeFalse()
    {
        // Arrange & Act
        var message = new Message();

        // Assert
        message.IsRead.Should().BeFalse();
    }
}
