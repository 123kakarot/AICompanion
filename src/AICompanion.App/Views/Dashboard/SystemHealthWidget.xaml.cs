using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using AICompanion.App.Data;

namespace AICompanion.App.Views.Dashboard;

/// <summary>
/// Widget displaying system health status.
/// </summary>
public partial class SystemHealthWidget : UserControl
{
    private readonly AppDbContext _dbContext;
    private readonly ILogger<SystemHealthWidget> _logger;

    public SystemHealthWidget()
    {
        InitializeComponent();

        _dbContext = App.Services.GetRequiredService<AppDbContext>();
        _logger = App.Services.GetRequiredService<ILogger<SystemHealthWidget>>();

        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        await CheckSystemHealthAsync();
    }

    private async Task CheckSystemHealthAsync()
    {
        try
        {
            // Check Database
            var dbHealthy = await CheckDatabaseHealthAsync();
            UpdateHealthIndicator(DatabaseStatusIndicator, DatabaseStatusText, DatabaseResponseTime,
                dbHealthy, "Connected", "Disconnected", "< 1ms");

            // Check AI Service (simulated)
            var aiHealthy = CheckAiServiceHealth();
            UpdateHealthIndicator(AiServiceStatusIndicator, AiServiceStatusText, AiServiceResponseTime,
                aiHealthy, "Operational", "Degraded", "< 50ms");

            // Check Memory Usage
            var memoryHealthy = CheckMemoryHealth(out var memoryUsageMB);
            MemoryUsageValue.Text = $"{memoryUsageMB} MB";
            UpdateHealthIndicator(MemoryStatusIndicator, MemoryStatusText, null,
                memoryHealthy, "Normal", "High", null);

            // Check API Status (simulated)
            var apiHealthy = CheckApiHealth();
            UpdateHealthIndicator(ApiStatusIndicator, ApiStatusText, null,
                apiHealthy, "All systems operational", "Some endpoints unavailable", null);

            // Update last check time
            LastCheckText.Text = DateTime.Now.ToString("HH:mm:ss");

            _logger.LogInformation("System health check completed: DB={DbHealth}, AI={AiHealth}, Memory={MemHealth}, API={ApiHealth}",
                dbHealthy, aiHealthy, memoryHealthy, apiHealthy);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking system health");
        }
    }

    private async Task<bool> CheckDatabaseHealthAsync()
    {
        try
        {
            return await _dbContext.Database.CanConnectAsync();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Database health check failed");
            return false;
        }
    }

    private bool CheckAiServiceHealth()
    {
        // In a real implementation, this would check actual AI service availability
        // For now, assume healthy
        return true;
    }

    private bool CheckMemoryHealth(out long memoryUsageMB)
    {
        try
        {
            var currentProcess = Process.GetCurrentProcess();
            var workingSet = currentProcess.WorkingSet64;
            memoryUsageMB = workingSet / (1024 * 1024);

            // Consider memory healthy if under 500MB
            return memoryUsageMB < 500;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Memory health check failed");
            memoryUsageMB = 0;
            return false;
        }
    }

    private bool CheckApiHealth()
    {
        // In a real implementation, this would check actual API endpoints
        // For now, assume healthy
        return true;
    }

    private void UpdateHealthIndicator(
        System.Windows.Shapes.Ellipse indicator,
        TextBlock statusText,
        TextBlock? responseTimeText,
        bool isHealthy,
        string healthyText,
        string unhealthyText,
        string? responseTime)
    {
        if (isHealthy)
        {
            indicator.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#10B981")); // Green
            statusText.Text = healthyText;
        }
        else
        {
            indicator.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EF4444")); // Red
            statusText.Text = unhealthyText;
        }

        if (responseTimeText != null && responseTime != null)
        {
            responseTimeText.Text = responseTime;
        }
    }
}
