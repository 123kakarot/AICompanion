using System.Windows;
using AICompanion.App.Core;
using AICompanion.App.Data;
using AICompanion.App.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;

namespace AICompanion.App;

/// <summary>
/// Application entry point with DI composition root.
/// </summary>
public partial class App : Application
{
    private ServiceProvider? _serviceProvider;

    /// <summary>
    /// Gets the service provider for dependency injection.
    /// </summary>
    public static ServiceProvider Services => ((App)Current)._serviceProvider!;

    private async void OnStartup(object sender, StartupEventArgs e)
    {
        // Configure Serilog
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.File(
                path: "logs/aicompanion-.log",
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 7,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            .CreateLogger();

        Log.Information("AICompanion starting up");

        // Configure DI
        var services = new ServiceCollection();

        // Register Serilog
        services.AddSingleton(Log.Logger);

        // Register application services
        services.AddAICompanionServices();

        _serviceProvider = services.BuildServiceProvider();

        // Initialize theme
        await InitializeThemeAsync();

        // Seed Q&A data
        await SeedDatabaseAsync();

        // Show main window
        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    private async Task InitializeThemeAsync()
    {
        try
        {
            var themeService = _serviceProvider!.GetRequiredService<Services.Interfaces.IThemeService>();
            await themeService.LoadThemePreferenceAsync();
            Log.Information("Theme initialized: {Theme}", themeService.CurrentTheme);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "Failed to initialize theme - using default");
        }
    }

    private async Task SeedDatabaseAsync()
    {
        try
        {
            using var scope = _serviceProvider!.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<App>>();

            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Seed Q&A data
            await QaDataSeeder.SeedAsync(context, logger);

            // Seed AI Workers
            await AiWorkerDataSeeder.SeedAsync(context, logger);

            // Seed sample tasks
            await TaskDataSeeder.SeedAsync(context, logger);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "Failed to seed database - some features may not work correctly");
        }
    }

    private void OnExit(object sender, ExitEventArgs e)
    {
        Log.Information("AICompanion shutting down");
        Log.CloseAndFlush();

        _serviceProvider?.Dispose();
    }
}
