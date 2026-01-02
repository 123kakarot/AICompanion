using AICompanion.App.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Quartz;

namespace AICompanion.App.Jobs;

/// <summary>
/// Job that refreshes Zalo OAuth token before expiry.
/// Runs every 30 minutes to ensure token stays valid.
/// </summary>
[DisallowConcurrentExecution]
public class TokenRefreshJob : IJob
{
    private readonly IZaloService _zaloService;
    private readonly ILogger<TokenRefreshJob> _logger;

    public TokenRefreshJob(
        IZaloService zaloService,
        ILogger<TokenRefreshJob> logger)
    {
        _zaloService = zaloService;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        try
        {
            _logger.LogDebug("TokenRefreshJob executing");

            // Check if token needs refresh and refresh it
            await _zaloService.RefreshTokenIfNeededAsync();

            if (_zaloService.IsTokenValid())
            {
                _logger.LogDebug("TokenRefreshJob completed - token is valid");
            }
            else
            {
                _logger.LogWarning("TokenRefreshJob completed - token is invalid or not configured");
            }
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("token not configured"))
        {
            // Expected when token is not set up yet - log as debug, not error
            _logger.LogDebug("TokenRefreshJob skipped: Zalo token not configured");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "TokenRefreshJob failed");
            // Don't rethrow - token refresh failures shouldn't crash the scheduler
        }
    }
}
