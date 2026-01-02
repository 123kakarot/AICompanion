using System.Threading.Channels;
using AICompanion.App.Services.Interfaces;
using AICompanion.Webhook.Models;

namespace AICompanion.Webhook.Services;

/// <summary>
/// Background service that processes queued webhook messages.
/// </summary>
public class MessageQueueProcessor : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly Channel<ZaloWebhookPayload> _queue;
    private readonly ILogger<MessageQueueProcessor> _logger;

    public MessageQueueProcessor(
        IServiceProvider services,
        Channel<ZaloWebhookPayload> queue,
        ILogger<MessageQueueProcessor> logger)
    {
        _services = services;
        _queue = queue;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Message queue processor started");

        await foreach (var payload in _queue.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await ProcessPayloadAsync(payload);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process webhook payload");
            }
        }

        _logger.LogInformation("Message queue processor stopped");
    }

    private async Task ProcessPayloadAsync(ZaloWebhookPayload payload)
    {
        var userId = payload.Sender?.Id;
        var messageText = payload.Message?.Text;

        if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(messageText))
        {
            _logger.LogWarning("Invalid payload: missing sender ID or message text");
            return;
        }

        _logger.LogDebug("Processing message from {UserId}: {Text}", userId, messageText);

        using var scope = _services.CreateScope();

        try
        {
            // Get AI brain service
            var brain = scope.ServiceProvider.GetRequiredService<ICompanionBrainService>();
            var stateService = scope.ServiceProvider.GetRequiredService<ICompanionStateService>();

            // Check if can send message (quiet hours, anti-spam)
            if (!await stateService.CanSendMessageAsync(userId))
            {
                _logger.LogInformation("Message processing blocked for user {UserId}", userId);
                return;
            }

            // Process through AI brain
            var response = await brain.ProcessUserMessageAsync(userId, messageText);

            if (string.IsNullOrEmpty(response))
            {
                _logger.LogWarning("Empty response from brain service");
                return;
            }

            // Send response via Zalo
            var zaloService = scope.ServiceProvider.GetRequiredService<IZaloService>();
            await zaloService.SendMessageAsync(userId, response);

            // Record message sent for anti-spam tracking
            await stateService.RecordMessageSentAsync(userId);

            _logger.LogInformation(
                "Successfully processed message from {UserId}",
                userId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error processing message from {UserId}",
                userId);
        }
    }
}
