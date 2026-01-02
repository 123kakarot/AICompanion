using System.Threading.Channels;
using AICompanion.Webhook.Models;

namespace AICompanion.Webhook.Services;

/// <summary>
/// Processes incoming Zalo webhooks by queueing them for async handling.
/// </summary>
public class WebhookProcessor : IWebhookProcessor
{
    private readonly Channel<ZaloWebhookPayload> _messageQueue;
    private readonly ILogger<WebhookProcessor> _logger;

    public WebhookProcessor(
        Channel<ZaloWebhookPayload> messageQueue,
        ILogger<WebhookProcessor> logger)
    {
        _messageQueue = messageQueue;
        _logger = logger;
    }

    public async Task QueueMessageAsync(ZaloWebhookPayload payload)
    {
        var userId = payload.Sender?.Id ?? "unknown";
        var msgId = payload.Message?.MsgId ?? "unknown";

        if (await _messageQueue.Writer.WaitToWriteAsync())
        {
            await _messageQueue.Writer.WriteAsync(payload);
            _logger.LogInformation(
                "Queued message {MsgId} from user {UserId}",
                msgId, userId);
        }
        else
        {
            _logger.LogWarning(
                "Failed to queue message {MsgId} - queue full or closed",
                msgId);
        }
    }

    public Task HandleFollowAsync(string userId)
    {
        _logger.LogInformation("User {UserId} followed the OA", userId);
        // Could send welcome message here
        return Task.CompletedTask;
    }

    public Task HandleUnfollowAsync(string userId)
    {
        _logger.LogInformation("User {UserId} unfollowed the OA", userId);
        return Task.CompletedTask;
    }
}
