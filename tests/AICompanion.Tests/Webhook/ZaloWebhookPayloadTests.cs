using System.Text.Json;
using AICompanion.Webhook.Models;
using FluentAssertions;

namespace AICompanion.Tests.Webhook;

public class ZaloWebhookPayloadTests
{
    [Fact]
    public void Deserialize_UserSendTextEvent_ShouldParseCorrectly()
    {
        // Arrange
        var json = """
        {
            "app_id": "1234567890",
            "event_name": "user_send_text",
            "timestamp": 1702900000000,
            "sender": {
                "id": "user123456"
            },
            "recipient": {
                "id": "oa123456"
            },
            "message": {
                "msg_id": "msg987654",
                "text": "Hello AICompanion"
            }
        }
        """;

        // Act
        var payload = JsonSerializer.Deserialize<ZaloWebhookPayload>(json);

        // Assert
        payload.Should().NotBeNull();
        payload!.AppId.Should().Be("1234567890");
        payload.EventName.Should().Be("user_send_text");
        payload.Timestamp.Should().Be(1702900000000);
        payload.Sender.Should().NotBeNull();
        payload.Sender!.Id.Should().Be("user123456");
        payload.Recipient.Should().NotBeNull();
        payload.Recipient!.Id.Should().Be("oa123456");
        payload.Message.Should().NotBeNull();
        payload.Message!.MsgId.Should().Be("msg987654");
        payload.Message.Text.Should().Be("Hello AICompanion");
    }

    [Fact]
    public void Deserialize_FollowEvent_ShouldParseCorrectly()
    {
        // Arrange
        var json = """
        {
            "app_id": "1234567890",
            "event_name": "follow",
            "timestamp": 1702900000000,
            "follower": {
                "id": "follower123"
            }
        }
        """;

        // Act
        var payload = JsonSerializer.Deserialize<ZaloWebhookPayload>(json);

        // Assert
        payload.Should().NotBeNull();
        payload!.EventName.Should().Be("follow");
        payload.Follower.Should().NotBeNull();
        payload.Follower!.Id.Should().Be("follower123");
    }

    [Fact]
    public void Deserialize_UnfollowEvent_ShouldParseCorrectly()
    {
        // Arrange
        var json = """
        {
            "app_id": "1234567890",
            "event_name": "unfollow",
            "timestamp": 1702900000000,
            "follower": {
                "id": "unfollower456"
            }
        }
        """;

        // Act
        var payload = JsonSerializer.Deserialize<ZaloWebhookPayload>(json);

        // Assert
        payload.Should().NotBeNull();
        payload!.EventName.Should().Be("unfollow");
        payload.Follower.Should().NotBeNull();
        payload.Follower!.Id.Should().Be("unfollower456");
    }

    [Fact]
    public void Deserialize_MessageWithAttachments_ShouldParseCorrectly()
    {
        // Arrange
        var json = """
        {
            "app_id": "1234567890",
            "event_name": "user_send_image",
            "timestamp": 1702900000000,
            "sender": {
                "id": "user123"
            },
            "message": {
                "msg_id": "msg789",
                "attachments": [
                    {
                        "type": "image",
                        "payload": {
                            "url": "https://example.com/image.jpg",
                            "thumbnail": "https://example.com/thumb.jpg"
                        }
                    }
                ]
            }
        }
        """;

        // Act
        var payload = JsonSerializer.Deserialize<ZaloWebhookPayload>(json);

        // Assert
        payload.Should().NotBeNull();
        payload!.EventName.Should().Be("user_send_image");
        payload.Message.Should().NotBeNull();
        payload.Message!.Attachments.Should().HaveCount(1);
        payload.Message.Attachments![0].Type.Should().Be("image");
        payload.Message.Attachments[0].Payload.Should().NotBeNull();
        payload.Message.Attachments[0].Payload!.Url.Should().Be("https://example.com/image.jpg");
    }

    [Fact]
    public void Deserialize_MinimalPayload_ShouldNotThrow()
    {
        // Arrange
        var json = """
        {
            "event_name": "unknown_event"
        }
        """;

        // Act
        var payload = JsonSerializer.Deserialize<ZaloWebhookPayload>(json);

        // Assert
        payload.Should().NotBeNull();
        payload!.EventName.Should().Be("unknown_event");
        payload.AppId.Should().BeEmpty();
        payload.Sender.Should().BeNull();
        payload.Message.Should().BeNull();
    }

    [Fact]
    public void EventTypes_ShouldHaveCorrectValues()
    {
        // Assert
        ZaloEventTypes.UserSendText.Should().Be("user_send_text");
        ZaloEventTypes.UserSendImage.Should().Be("user_send_image");
        ZaloEventTypes.UserSendFile.Should().Be("user_send_file");
        ZaloEventTypes.Follow.Should().Be("follow");
        ZaloEventTypes.Unfollow.Should().Be("unfollow");
    }
}
