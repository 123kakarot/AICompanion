using AICompanion.App.Jobs;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace AICompanion.App.Core;

/// <summary>
/// Quartz.NET scheduler configuration for companion scheduling.
/// </summary>
public static class QuartzConfiguration
{
    /// <summary>
    /// Adds Quartz scheduling services and jobs.
    /// </summary>
    public static IServiceCollection AddQuartzScheduling(this IServiceCollection services)
    {
        services.AddQuartz(q =>
        {
            // Note: MicrosoftDependencyInjectionJobFactory is the default for DI configuration

            // WakeJob - 9 AM weekdays by default (configurable via DB)
            var wakeKey = new JobKey("WakeJob");
            q.AddJob<WakeJob>(opts => opts.WithIdentity(wakeKey).StoreDurably());
            q.AddTrigger(opts => opts
                .ForJob(wakeKey)
                .WithIdentity("WakeJob-trigger")
                .WithCronSchedule("0 0 9 ? * MON-FRI")
                .WithDescription("Wake companion on weekday mornings"));

            // RestJob - 6 PM weekdays by default (configurable via DB)
            var restKey = new JobKey("RestJob");
            q.AddJob<RestJob>(opts => opts.WithIdentity(restKey).StoreDurably());
            q.AddTrigger(opts => opts
                .ForJob(restKey)
                .WithIdentity("RestJob-trigger")
                .WithCronSchedule("0 0 18 ? * MON-FRI")
                .WithDescription("Rest companion on weekday evenings"));

            // CheckInJob - Every 2 hours during active periods
            var checkInKey = new JobKey("CheckInJob");
            q.AddJob<CheckInJob>(opts => opts.WithIdentity(checkInKey).StoreDurably());
            q.AddTrigger(opts => opts
                .ForJob(checkInKey)
                .WithIdentity("CheckInJob-trigger")
                .WithCronSchedule("0 0 */2 ? * *")
                .WithDescription("Proactive check-in every 2 hours"));

            // DailySummaryJob - 8 PM daily
            var summaryKey = new JobKey("DailySummaryJob");
            q.AddJob<DailySummaryJob>(opts => opts.WithIdentity(summaryKey).StoreDurably());
            q.AddTrigger(opts => opts
                .ForJob(summaryKey)
                .WithIdentity("DailySummaryJob-trigger")
                .WithCronSchedule("0 0 20 ? * *")
                .WithDescription("Daily summary at 8 PM"));

            // TokenRefreshJob - Every 30 minutes
            var tokenKey = new JobKey("TokenRefreshJob");
            q.AddJob<TokenRefreshJob>(opts => opts.WithIdentity(tokenKey).StoreDurably());
            q.AddTrigger(opts => opts
                .ForJob(tokenKey)
                .WithIdentity("TokenRefreshJob-trigger")
                .WithSimpleSchedule(x => x
                    .WithIntervalInMinutes(30)
                    .RepeatForever())
                .WithDescription("Refresh Zalo token every 30 minutes"));
        });

        // Add hosted service to run scheduler in background
        services.AddQuartzHostedService(options =>
        {
            options.WaitForJobsToComplete = true;
        });

        return services;
    }
}
