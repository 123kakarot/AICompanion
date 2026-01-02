using System.Threading.Channels;
using AICompanion.Webhook.Models;
using AICompanion.Webhook.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace AICompanion.Tests.Webhook;

public class WebhookProcessorTests
{
    private readonly Mock<ILogger<WebhookProcessor>> _mockLogger = new();
    private readonly Channel<ZaloWebhookPayload> _channel;
    private readonly WebhookProcessor _processor;

    public WebhookProcessorTests()
    {
        _channel = Channel.CreateUnbounded<ZaloWebhookPayload>();
        _processor = new WebhookProcessor(_channel, _mockLogger.Object);
    }

    [Fact]
    public async Task QueueMessageAsync_ShouldAddPayloadToQueue()
    {
        // Arrange
        var payload = new ZaloWebhookPayload
        {
            EventName = ZaloEventTypes.UserSendText,
            Sender = new ZaloSender { Id = "user123" },
            Message = new ZaloMessagePayload
            {
                MsgId = "msg123",
                Text = "Hello"
            }
        };

        // Act
        await _processor.QueueMessageAsync(payload);

        // Assert
        var queuedPayload = await _channel.Reader.ReadAsync();
        queuedPayload.Should().BeEquivalentTo(payload);
    }

    [Fact]
    public async Task QueueMessageAsync_WithMultiplePayloads_ShouldQueueAll()
    {
        // Arrange
        var payloads = Enumerable.Range(1, 5).Select(i => new ZaloWebhookPayload
        {
            EventName = ZaloEventTypes.UserSendText,
            Sender = new ZaloSender { Id = $"user{i}" },
            Message = new ZaloMessagePayload
            {
                MsgId = $"msg{i}",
                Text = $"Message {i}"
            }
        }).ToList();

        // Act
        foreach (var payload in payloads)
        {
            await _processor.QueueMessageAsync(payload);
        }

        // Assert
        var queuedPayloads = new List<ZaloWebhookPayload>();
        for (int i = 0; i < 5; i++)
        {
            queuedPayloads.Add(await _channel.Reader.ReadAsync());
        }
        queuedPayloads.Should().HaveCount(5);
    }

    [Fact]
    public async Task HandleFollowAsync_ShouldLogFollowEvent()
    {
        // Act
        await _processor.HandleFollowAsync("user123");

        // Assert - just verify it completes without exception
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("user123")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task HandleUnfollowAsync_ShouldLogUnfollowEvent()
    {
        // Act
        await _processor.HandleUnfollowAsync("user456");

        // Assert
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("user456")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}
