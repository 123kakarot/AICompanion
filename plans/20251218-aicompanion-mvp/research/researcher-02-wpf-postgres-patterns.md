# Research Report: WPF Desktop, PostgreSQL & Background Scheduling Patterns

**Date:** 2025-12-18 | **Research Duration:** Phase 2 | **Sources Analyzed:** 25+ authoritative sources

---

## Executive Summary

AICompanion MVP requires three core technical pillars. WPF + MVVM with .NET 8 provides modern desktop architecture via dependency injection and primary constructors (C# 12). PostgreSQL integration via Npgsql EF Core v10 offers async-first data access with JSON support. Quartz.NET background scheduling integrates as IHostedService, enabling cron-based tasks. System tray via H.NotifyIcon + toast notifications via Microsoft.Toolkit.Uwp.Notifications complete the desktop UX.

---

## 1. WPF/MVVM + .NET 8 Architecture

### Project Structure (YAGNI-Compliant)
```
AICompanion/
├── Models/                 # Business logic entities
├── Services/               # Business logic providers
├── ViewModels/            # UI logic (INotifyPropertyChanged)
├── Views/                 # XAML + minimal code-behind
├── Core/                  # Dependency injection setup
├── App.xaml(.cs)          # Entry point, DI composition root
└── Resources/             # Localization, themes
```

### DI Setup (Program.cs equivalent - App.xaml.cs)
```csharp
// App.xaml.cs (or separate composition root)
var services = new ServiceCollection();
services.AddSingleton<MainWindow>();
services.AddSingleton<MainWindowViewModel>();
services.AddSingleton<IYourService, YourService>();

var serviceProvider = services.BuildServiceProvider();
MainWindow window = serviceProvider.GetRequiredService<MainWindow>();
```

### ViewModel Pattern (Primary Constructor)
```csharp
public class MainWindowViewModel(IYourService service) : ViewModelBase
{
    private string _title = "AICompanion";

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public IAsyncRelayCommand LoadCommand { get; }

    public MainWindowViewModel()
    {
        LoadCommand = new AsyncRelayCommand(OnLoad);
    }

    private async Task OnLoad()
    {
        var data = await service.GetDataAsync();
        // Update properties via SetProperty
    }
}
```

### Key Best Practices (2024-2025)
- Use `INotifyPropertyChanged` for two-way binding
- Minimize code-behind (only UI lifecycle/animations)
- Use Commands for user actions (Microsoft.MVVM.Toolkit reduces boilerplate)
- Async/await for all I/O operations
- Avoid passing WPF-specific types to ViewModels for testability

---

## 2. PostgreSQL + Entity Framework Core 10 (Npgsql)

### Connection & DbContext Setup
```csharp
// Startup
services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString,
        optionsBuilder => optionsBuilder.UseNodaTime())
    .EnableSensitiveDataLogging() // Dev only
);

// DbContext
public class AppDbContext : DbContext
{
    public DbSet<Companion> Companions { get; set; }
    public DbSet<Message> Messages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Companion>()
            .Property(c => c.Metadata)
            .HasColumnType("jsonb"); // PostgreSQL JSON support
    }
}
```

### Async Data Access Pattern
```csharp
// Repository
public class CompanionRepository(AppDbContext context)
{
    public async Task<Companion?> GetByIdAsync(int id)
        => await context.Companions.FindAsync(id);

    public async Task<List<Companion>> GetAllAsync()
        => await context.Companions.ToListAsync();

    public async Task AddAsync(Companion companion)
    {
        context.Companions.Add(companion);
        await context.SaveChangesAsync();
    }

    // EF10 bulk updates (no entity loading)
    public async Task UpdateStatusBulkAsync(string newStatus)
        => await context.Companions
            .ExecuteUpdateAsync(c => c.SetProperty(x => x.Status, newStatus));
}
```

### Migration Strategy
```bash
# Create migration
dotnet ef migrations add InitialCreate

# Apply to database
dotnet ef database update

# For CI/CD: pre-apply migrations before app startup
database.Migrate(); // In Program.cs
```

### Performance Considerations
- Npgsql ~equal speed to Dapper; both 3-5x faster than EF for raw CRUD
- COPY operations dramatically faster for bulk inserts (use `ExecuteUpdateAsync`)
- Use connection pooling (default: 30 connections)
- Lazy-load only when necessary; typically use eager-load with `.Include()`

---

## 3. Background Task Scheduling (Quartz.NET)

### Setup with IHostedService
```csharp
// Program.cs
services.AddQuartz(q =>
{
    q.UseMicrosoftDependencyInjectionJobFactory();

    var jobKey = new JobKey("CompanionUpdateJob");
    q.AddJob<CompanionUpdateJob>(opts => opts.WithIdentity(jobKey));

    q.AddTrigger(opts => opts
        .ForJob(jobKey)
        .WithIdentity("CompanionUpdateTrigger")
        .WithCronSchedule("0 */5 * ? * *") // Every 5 minutes
    );
});

services.AddQuartzHostedService();
```

### Job Implementation
```csharp
[DisallowConcurrentExecution]
public class CompanionUpdateJob(ICompanionService service) : IJob
{
    private static readonly ILogger<CompanionUpdateJob> _logger =
        LoggerFactory.Create(b => b.AddConsole())
            .CreateLogger<CompanionUpdateJob>();

    public async Task Execute(IJobExecutionContext context)
    {
        try
        {
            await service.UpdateCompanionStatusAsync();
            _logger.LogInformation("Companion update completed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Job execution failed");
            // Quartz retries by default; throw to signal failure
            throw;
        }
    }
}
```

### Cron Expressions
- `0 * * ? * *` — Every minute
- `0 */5 * ? * *` — Every 5 minutes
- `0 0 9 ? * MON-FRI` — Every weekday at 9 AM
- `0 0 0 1 * ?` — First day of month, midnight

### Production Considerations
- Default: RAMJobStore (volatile, fast). For persistence: use `AdoJobStore` with PostgreSQL
- `[DisallowConcurrentExecution]` prevents duplicate runs
- Keep jobs lightweight; offload heavy work to async services
- Implement proper logging & error handling

---

## 4. System Tray Integration

### H.NotifyIcon (Recommended for .NET 8)
```xml
<!-- XAML -->
<Window xmlns:ui="using:H.NotifyIcon">
    <ui:NotifyIcon
        Text="AICompanion"
        IconSource="Resources/icon.ico"
        MenuOnLeftClick="True">
        <ui:NotifyIcon.ContextMenu>
            <ContextMenu>
                <MenuItem Header="Show" Command="{Binding ShowCommand}"/>
                <MenuItem Header="Exit" Command="{Binding ExitCommand}"/>
            </ContextMenu>
        </ui:NotifyIcon.ContextMenu>
    </ui:NotifyIcon>
</Window>
```

### Window Hide/Show Pattern
```csharp
// ViewModel
public class MainWindowViewModel
{
    public ICommand ShowCommand => new RelayCommand(() =>
    {
        Application.Current.MainWindow.Show();
        Application.Current.MainWindow.WindowState =
            WindowState.Normal;
    });

    public ICommand ExitCommand => new RelayCommand(() =>
    {
        Application.Current.Shutdown();
    });
}

// App.xaml.cs - prevent close, hide instead
protected override void OnClosing(CancelEventArgs e)
{
    e.Cancel = true;
    this.Hide();
    base.OnClosing(e);
}
```

### Installation
```bash
Install-Package H.NotifyIcon.Wpf
```

---

## 5. Toast Notifications

### Microsoft Native Approach (Recommended)
```csharp
// Setup in App.xaml.cs OnStartup
public partial class App : Application
{
    private const string APP_ID = "AICompanion";

    public override void OnStartup(StartupEventArgs e)
    {
        // Register app for notifications
        ToastNotificationManagerCompat.OnActivated += toast =>
        {
            _mainWindow?.Activate(); // Bring app to foreground
        };

        base.OnStartup(e);
    }
}

// Send notification
public static void ShowNotification(string title, string message)
{
    var content = new ToastContentBuilder()
        .AddText(title, AdaptiveTextStyle.Header)
        .AddText(message)
        .GetXml();

    var notification = new ToastNotification(content);
    ToastNotificationManager.CreateToastNotifier(APP_ID)
        .Show(notification);
}
```

### Project File Requirements
```xml
<PropertyGroup>
    <TargetFramework>net8.0-windows10.0.17763.0</TargetFramework>
    <UseWindowsDesktopSdk>true</UseWindowsDesktopSdk>
</PropertyGroup>
```

### NuGet Package
```bash
Install-Package Microsoft.Toolkit.Uwp.Notifications
```

---

## Key Architecture Decisions

| Decision | Rationale |
|----------|-----------|
| H.NotifyIcon over Hardcodet | Modern, .NET 8+ native, pure WPF (no Forms dependency) |
| EF Core + Npgsql | Type-safe, migrations, JSON support in PG; Dapper if raw speed critical |
| Quartz.NET as IHostedService | Persistent scheduling, cron support, industry standard |
| Microsoft.Toolkit for notifications | Official, no licensing issues, works on unpackaged apps |
| Dependency injection in WPF | Testability, loose coupling, aligns with modern .NET patterns |

---

## Unresolved Questions

1. Will AICompanion run always in background or user-triggered? (affects IHostedService vs manual scheduler)
2. Data persistence requirements? (determines EF AdoJobStore vs RAMJobStore)
3. Multi-window support needed? (affects MainWindow/NotifyIcon interaction pattern)
4. Notification interaction (click-to-activate)? (requires COM registration per DesktopToast docs)
5. PostgreSQL remote or local embedded? (affects connection pooling strategy)

---

## Sources

- [WPF Development Best Practices for 2024 - MESCIUS](https://developer.mescius.com/blogs/wpf-development-best-practices-for-2024)
- [PostSharp WPF Best Practices 2024](https://blog.postsharp.net/wpf-best-practices-2024)
- [Microsoft MVVM Pattern Documentation](https://learn.microsoft.com/en-us/archive/msdn-magazine/2009/february/patterns-wpf-apps-with-the-model-view-viewmodel-design-pattern)
- [Npgsql EF Core Documentation](https://www.npgsql.org/efcore/)
- [Integrating PostgreSQL with .NET 9 - Medium](https://medium.com/@vosarat1995/integrating-postgresql-with-net-9-using-ef-core-a-step-by-step-guide-a773768777f2)
- [Entity Framework Core 10 Deep Dive](https://atalupadhyay.wordpress.com/2025/11/18/entity-framework-core-10-ef10-deep-dive-concepts-hands-on-lab/)
- [Scheduling Background Jobs With Quartz.NET - Milan Jovanović](https://www.milanjovanovic.tech/blog/scheduling-background-jobs-with-quartz-net)
- [Quartz.NET ASP.NET Core Integration](https://www.quartz-scheduler.net/documentation/quartz-3.x/packages/aspnet-core-integration.html)
- [H.NotifyIcon GitHub Repository](https://github.com/HavenDV/H.NotifyIcon)
- [Hardcodet WPF NotifyIcon GitHub](https://github.com/hardcodet/wpf-notifyicon)
- [Microsoft App Notifications Documentation](https://learn.microsoft.com/en-us/windows/apps/develop/notifications/app-notifications/send-local-toast)
- [Notifications.Wpf.Core NuGet Package](https://www.nuget.org/packages/Notifications.Wpf.Core/)
- [Microsoft.Toolkit.Uwp.Notifications Documentation](https://www.nuget.org/packages/Microsoft.Toolkit.Uwp.Notifications/)
