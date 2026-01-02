using AICompanion.App.Configuration;
using AICompanion.App.Data;
using AICompanion.App.Data.Repositories;
using AICompanion.App.Services;
using AICompanion.App.Services.Interfaces;
using AICompanion.App.Services.TaskExecutor;
using AICompanion.App.Services.TaskExecutor.Executors;
using AICompanion.App.ViewModels;
using AICompanion.App.Views;
using AICompanion.Core.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;

namespace AICompanion.App.Core;

/// <summary>
/// Extension methods for configuring DI container with application services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers all application services, viewmodels, and views.
    /// </summary>
    public static IServiceCollection AddAICompanionServices(this IServiceCollection services)
    {
        // Register Configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables()
            .Build();
        services.AddSingleton<IConfiguration>(configuration);

        // Register Database
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Server=localhost;Database=aicompanion;User Id=sa;Password=YourPassword;TrustServerCertificate=True;";
        services.AddDatabase(connectionString);

        // Register Logging with Serilog
        services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.AddSerilog(Log.Logger, dispose: false);
        });

        // Register HttpClient for API services
        services.AddHttpClient();

        // Register CodeGen services (autonomous code execution)
        services.AddCodeGenServices(configuration);

        // Register AICompanion.Core services (shared across all platforms)
        services.AddAICompanionCore(configuration);

        // Register App-specific Core Services
        services.AddSingleton<IClaudeService, ClaudeService>();
        services.AddSingleton<IGeminiService, GeminiService>();
        services.AddSingleton<INotificationService, NotificationService>();
        services.AddSingleton<IThemeService, ThemeService>();
        services.AddScoped<IZaloTokenManager, ZaloTokenManager>();
        services.AddScoped<IZaloService, ZaloService>();
        services.AddScoped<ICompanionStateService, CompanionStateService>();
        services.AddScoped<ITaskService, TaskService>();
        services.AddScoped<IQaService, QaService>();
        services.AddScoped<ICompanionBrainService, CompanionBrainService>();
        services.AddScoped<IAiWorkerService, AiWorkerService>();
        services.AddScoped<IAiCommunicationService, AiCommunicationService>();
        services.AddScoped<IAiConversationEngine, AiConversationEngine>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<ConversationResponseFilter>();
        services.AddScoped<IExportService, ExportService>();
        services.AddScoped<IEnhancedVoiceService, EnhancedVoiceService>();

        // Register Task Executor Services
        services.AddTaskExecutorServices(configuration);

        // Register Quartz Scheduling
        services.AddQuartzScheduling();

        // Register ViewModels
        services.AddSingleton<TaskListViewModel>();
        services.AddSingleton<SettingsViewModel>();
        services.AddSingleton<AiWorkerGridViewModel>();
        services.AddSingleton<EnhancedLiveMonitorViewModel>();
        services.AddSingleton<MainWindowViewModel>();
        services.AddSingleton<CodeExecutionViewModel>();
        services.AddSingleton<WorkerManagementViewModel>();
        services.AddSingleton<ProjectListViewModel>();
        services.AddSingleton<DashboardViewModel>();
        services.AddTransient<ConversationHistoryViewModel>();
        services.AddTransient<TaskBacklogViewModel>();

        // Register Views
        services.AddSingleton<MainWindow>();
        services.AddSingleton<ProjectListView>();
        services.AddSingleton<DashboardWindow>();
        services.AddSingleton<ProjectManagementView>();
        services.AddSingleton<AiWorkerListView>();
        services.AddSingleton<LiveMonitorView>();
        services.AddSingleton<EnhancedLiveMonitorView>();
        services.AddSingleton<Views.Dashboard.EnhancedDashboardView>();
        services.AddTransient<TaskBacklogWindow>();

        // Register Repositories
        services.AddScoped<ITaskRepository, TaskRepository>();
        services.AddScoped<ICompanionStateRepository, CompanionStateRepository>();
        services.AddScoped<IMessageRepository, MessageRepository>();

        return services;
    }

    /// <summary>
    /// Registers database services with SQL Server connection.
    /// </summary>
    public static IServiceCollection AddDatabase(this IServiceCollection services, string connectionString)
    {
        // Use DbContextFactory for thread-safe DbContext creation in Singleton ViewModels
        services.AddDbContextFactory<AppDbContext>(options =>
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorNumbersToAdd: null);
            }));

        // Also register DbContext for scoped services
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorNumbersToAdd: null);
            }));

        return services;
    }

    /// <summary>
    /// Registers Task Executor services for autonomous task execution.
    /// </summary>
    private static IServiceCollection AddTaskExecutorServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Register configuration options
        services.Configure<TaskExecutorOptions>(configuration.GetSection("TaskExecutor"));

        // Register interpreter and executors
        services.AddScoped<ITaskInterpreter, TaskInterpreter>();
        services.AddScoped<IProgressReporter, LiveMonitorProgressReporter>();
        services.AddScoped<ITaskExecutor, ExcelTaskExecutor>();
        services.AddScoped<ITaskExecutor, FileTaskExecutor>();
        services.AddScoped<ITaskExecutor, ShellTaskExecutor>();
        services.AddScoped<ITaskExecutor, CodeTaskExecutor>();
        services.AddScoped<ITaskExecutor, UniversalAiTaskExecutor>(); // Handles ANY task type

        // Register main orchestration service
        services.AddScoped<ITaskExecutorService, TaskExecutorService>();

        return services;
    }
}
