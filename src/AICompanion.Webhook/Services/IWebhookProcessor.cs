using AICompanion.Webhook.Models;

namespace AICompanion.Webhook.Services;

/// <summary>
/// Processes incoming Zalo webhook payloads.
/// </summary>
public interface IWebhookProcessor
{
    /// <summary>
    /// Queues a webhook payload for async processing.
    /// </summary>
    Task QueueMessageAsync(ZaloWebhookPayload payload);

    /// <summary>
    /// Handles follow event.
    /// </summary>
    Task HandleFollowAsync(string userId);

    /// <summary>
    /// Handles unfollow event.
    /// </summary>
    Task HandleUnfollowAsync(string userId);
}
