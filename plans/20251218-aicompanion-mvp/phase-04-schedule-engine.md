# Phase 4: Schedule Engine

## Context Links
- [Main Plan](./plan.md) | [Phase 3: Services](./phase-03-core-services.md) | [Phase 5: Tasks](./phase-05-task-management.md)
- [Quartz.NET Research](./research/researcher-02-wpf-postgres-patterns.md)

## Overview
| Priority | Status | Est. Hours | Dependencies |
|----------|--------|------------|--------------|
| P1 | Pending | 6-8 | Phase 3 |

Implement Quartz.NET scheduling for companion wake/rest cycles, quiet hours enforcement, and proactive check-in triggers.

## Key Insights (from Research)
- Use `IHostedService` integration for Quartz.NET
- RAMJobStore sufficient for MVP (no persistence)
- `[DisallowConcurrentExecution]` prevents job overlap
- Cron expressions: `0 0 9 ? * MON-FRI` = weekdays 9AM

## Requirements
- [x] Companion wakes/rests on configurable schedule
- [x] Quiet hours prevent notifications
- [x] Daily summary job at configurable time
- [x] Anti-spam: no duplicate messages within X minutes
- [x] Jobs survive app restart (schedule config in DB)

## Architecture

```
┌─────────────────────────────────────────────────────────┐
│                    Quartz.NET Scheduler                  │
├───────────────┬──────────────────┬──────────────────────┤
│ WakeJob       │ RestJob          │ CheckInJob           │
│ (Cron: 9AM)   │ (Cron: 6PM)      │ (Every 2hrs active)  │
├───────────────┼──────────────────┼──────────────────────┤
│ DailySummary  │ QuietHoursJob    │ TokenRefreshJob      │
│ (Cron: 8PM)   │ (Enforce quiet)  │ (Every 30min)        │
└───────────────┴──────────────────┴──────────────────────┘
                          │
                          ▼
              ┌─────────────────────┐
              │ ICompanionStateService│
              │ - SetStatus()        │
              │ - IsQuietHours()     │
              │ - CanSendMessage()   │
              └─────────────────────┘
```

## Related Code Files

### Create
| File Path | Purpose |
|-----------|---------|
| `C:\...\Services\Interfaces\IScheduleService.cs` | Schedule management |
| `C:\...\Services\Interfaces\ICompanionStateService.cs` | State management |
| `C:\...\Services\ScheduleService.cs` | Schedule implementation |
| `C:\...\Services\CompanionStateService.cs` | State implementation |
| `C:\...\Jobs\WakeJob.cs` | Morning wake trigger |
| `C:\...\Jobs\RestJob.cs` | Evening rest trigger |
| `C:\...\Jobs\CheckInJob.cs` | Proactive check-in |
| `C:\...\Jobs\DailySummaryJob.cs` | End-of-day summary |
| `C:\...\Jobs\TokenRefreshJob.cs` | Zalo token refresh |
| `C:\...\Core\QuartzConfiguration.cs` | Quartz DI setup |

## Job Implementations

### WakeJob
```csharp
[DisallowConcurrentExecution]
public class WakeJob(ICompanionStateService state, ILogger<WakeJob> logger) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        logger.LogInformation("Companion waking up");
        await state.SetStatusAsync(CompanionStatus.Active);
        await state.RecordWakeTimeAsync(DateTime.UtcNow);
    }
}
```

### CheckInJob
```csharp
[DisallowConcurrentExecution]
public class CheckInJob(
    ICompanionStateService state,
    ICompanionBrainService brain,
    ILogger<CheckInJob> logger) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        if (!state.IsActive || state.IsQuietHours)
        {
            logger.LogDebug("Skipping check-in: not active or quiet hours");
            return;
        }

        if (!await state.CanSendMessageAsync())
        {
            logger.LogDebug("Skipping check-in: anti-spam throttle");
            return;
        }

        await brain.PerformProactiveCheckInAsync();
    }
}
```

### QuartzConfiguration
```csharp
public static class QuartzConfiguration
{
    public static IServiceCollection AddQuartzScheduling(this IServiceCollection services)
    {
        services.AddQuartz(q =>
        {
            q.UseMicrosoftDependencyInjectionJobFactory();

            // Wake Job - 9 AM weekdays
            var wakeKey = new JobKey("WakeJob");
            q.AddJob<WakeJob>(opts => opts.WithIdentity(wakeKey));
            q.AddTrigger(opts => opts
                .ForJob(wakeKey)
                .WithCronSchedule("0 0 9 ? * MON-FRI"));

            // Rest Job - 6 PM weekdays
            var restKey = new JobKey("RestJob");
            q.AddJob<RestJob>(opts => opts.WithIdentity(restKey));
            q.AddTrigger(opts => opts
                .ForJob(restKey)
                .WithCronSchedule("0 0 18 ? * MON-FRI"));

            // Check-in - Every 2 hours during active
            var checkInKey = new JobKey("CheckInJob");
            q.AddJob<CheckInJob>(opts => opts.WithIdentity(checkInKey));
            q.AddTrigger(opts => opts
                .ForJob(checkInKey)
                .WithCronSchedule("0 0 */2 ? * *"));

            // Token refresh - Every 30 minutes
            var tokenKey = new JobKey("TokenRefreshJob");
            q.AddJob<TokenRefreshJob>(opts => opts.WithIdentity(tokenKey));
            q.AddTrigger(opts => opts
                .ForJob(tokenKey)
                .WithSimpleSchedule(x => x.WithIntervalInMinutes(30).RepeatForever()));
        });

        services.AddQuartzHostedService();
        return services;
    }
}
```

## Schedule Configuration (DB)

```csharp
// Default schedules stored in DB, loaded on startup
public record ScheduleConfig
{
    public string WakeCron { get; set; } = "0 0 9 ? * MON-FRI";
    public string RestCron { get; set; } = "0 0 18 ? * MON-FRI";
    public TimeOnly QuietStart { get; set; } = new(22, 0); // 10 PM
    public TimeOnly QuietEnd { get; set; } = new(7, 0);    // 7 AM
    public int AntiSpamMinutes { get; set; } = 30;
}
```

## Implementation Steps

1. Create `ICompanionStateService` interface
2. Implement `CompanionStateService` with status management
3. Implement quiet hours logic
4. Implement anti-spam throttling
5. Create Quartz job classes
6. Create `QuartzConfiguration` for DI registration
7. Load schedule config from database on startup
8. Allow runtime schedule modification
9. Unit test each job in isolation
10. Integration test full wake/rest cycle

## Todo List
- [ ] Create ICompanionStateService
- [ ] Implement CompanionStateService
- [ ] Implement quiet hours logic
- [ ] Implement anti-spam throttle
- [ ] Create WakeJob
- [ ] Create RestJob
- [ ] Create CheckInJob
- [ ] Create DailySummaryJob
- [ ] Create TokenRefreshJob
- [ ] Configure Quartz DI
- [ ] Load schedules from DB
- [ ] Test wake/rest cycle

## Success Criteria
- Companion status changes on schedule
- Quiet hours block notifications
- Anti-spam prevents message flooding
- Jobs execute reliably via Quartz
- Schedule changes apply without restart

## Risk Assessment
| Risk | Likelihood | Impact | Mitigation |
|------|------------|--------|------------|
| Missed job executions | Low | Medium | Quartz misfire handling |
| Timezone confusion | Medium | Medium | Use UTC internally |
| Job exceptions crash scheduler | Low | High | Wrap in try-catch |

## Security Considerations
- Jobs should not expose sensitive data in logs
- Rate limit Zalo API calls in jobs
- Validate cron expressions before storing

## Next Steps
After completion: Proceed to [Phase 5: Task Management](./phase-05-task-management.md)
