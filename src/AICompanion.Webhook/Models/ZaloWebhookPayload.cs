using System.Text.Json.Serialization;

namespace AICompanion.Webhook.Models;

/// <summary>
/// Zalo OA webhook payload.
/// </summary>
public record ZaloWebhookPayload
{
    [JsonPropertyName("app_id")]
    public string AppId { get; init; } = "";

    [JsonPropertyName("event_name")]
    public string EventName { get; init; } = "";

    [JsonPropertyName("timestamp")]
    public long Timestamp { get; init; }

    [JsonPropertyName("sender")]
    public ZaloSender? Sender { get; init; }

    [JsonPropertyName("recipient")]
    public ZaloRecipient? Recipient { get; init; }

    [JsonPropertyName("message")]
    public ZaloMessagePayload? Message { get; init; }

    [JsonPropertyName("follower")]
    public ZaloFollower? Follower { get; init; }
}

/// <summary>
/// Message sender information.
/// </summary>
public record ZaloSender
{
    [JsonPropertyName("id")]
    public string Id { get; init; } = "";
}

/// <summary>
/// Message recipient (OA) information.
/// </summary>
public record ZaloRecipient
{
    [JsonPropertyName("id")]
    public string Id { get; init; } = "";
}

/// <summary>
/// Message content payload.
/// </summary>
public record ZaloMessagePayload
{
    [JsonPropertyName("msg_id")]
    public string MsgId { get; init; } = "";

    [JsonPropertyName("text")]
    public string Text { get; init; } = "";

    [JsonPropertyName("attachments")]
    public List<ZaloAttachment>? Attachments { get; init; }
}

/// <summary>
/// Attachment in message.
/// </summary>
public record ZaloAttachment
{
    [JsonPropertyName("type")]
    public string Type { get; init; } = "";

    [JsonPropertyName("payload")]
    public ZaloAttachmentPayload? Payload { get; init; }
}

/// <summary>
/// Attachment payload details.
/// </summary>
public record ZaloAttachmentPayload
{
    [JsonPropertyName("url")]
    public string? Url { get; init; }

    [JsonPropertyName("thumbnail")]
    public string? Thumbnail { get; init; }
}

/// <summary>
/// Follower information for follow/unfollow events.
/// </summary>
public record ZaloFollower
{
    [JsonPropertyName("id")]
    public string Id { get; init; } = "";
}

/// <summary>
/// Known Zalo webhook event types.
/// </summary>
public static class ZaloEventTypes
{
    public const string UserSendText = "user_send_text";
    public const string UserSendImage = "user_send_image";
    public const string UserSendFile = "user_send_file";
    public const string UserSendAudio = "user_send_audio";
    public const string UserSendVideo = "user_send_video";
    public const string UserSendSticker = "user_send_sticker";
    public const string UserSendGif = "user_send_gif";
    public const string UserSendLocation = "user_send_location";
    public const string Follow = "follow";
    public const string Unfollow = "unfollow";
}
