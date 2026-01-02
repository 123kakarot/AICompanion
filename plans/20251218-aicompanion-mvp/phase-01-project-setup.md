# Phase 1: Project Setup

## Context Links
- [Main Plan](./plan.md) | [Phase 2: Database](./phase-02-database-models.md)
- [WPF Patterns Research](./research/researcher-02-wpf-postgres-patterns.md)

## Overview
| Priority | Status | Est. Hours | Dependencies | Completed |
|----------|--------|------------|--------------|-----------|
| P0 | ✅ DONE | 4-6 | None | 2025-12-18 |

Create WPF solution structure with MVVM architecture, configure DI container, add all NuGet packages for MVP.

## Key Insights (from Research)
- Use primary constructors (C# 12) for DI in ViewModels
- H.NotifyIcon over Hardcodet for .NET 8 native tray support
- Target `net8.0-windows10.0.17763.0` for toast notifications
- Microsoft.Extensions.DependencyInjection for WPF DI

## Requirements
- [x] Solution supports both WPF app and ASP.NET Core webhook
- [x] MVVM structure with clear separation
- [x] All NuGet packages installed and versioned
- [x] DI composition root in App.xaml.cs

## Architecture

```
AICompanion.sln
├── src/
│   ├── AICompanion.App/           # WPF Desktop Application
│   │   ├── App.xaml(.cs)          # Entry point, DI root
│   │   ├── Core/                  # Base classes, DI setup
│   │   ├── Models/                # Domain entities
│   │   ├── Services/              # Business logic
│   │   ├── ViewModels/            # MVVM view models
│   │   ├── Views/                 # XAML views
│   │   └── Resources/             # Icons, themes
│   └── AICompanion.Webhook/       # ASP.NET Core Minimal API
│       └── Program.cs             # Webhook endpoint
├── tests/
│   └── AICompanion.Tests/         # Unit tests
└── docs/                          # Documentation
```

## Related Code Files

### Create
| File Path | Purpose |
|-----------|---------|
| `C:\...\AICompanion\AICompanion.sln` | Solution file |
| `C:\...\AICompanion\src\AICompanion.App\AICompanion.App.csproj` | WPF project |
| `C:\...\AICompanion\src\AICompanion.App\App.xaml` | Application XAML |
| `C:\...\AICompanion\src\AICompanion.App\App.xaml.cs` | DI composition root |
| `C:\...\AICompanion\src\AICompanion.App\Core\ViewModelBase.cs` | INotifyPropertyChanged base |
| `C:\...\AICompanion\src\AICompanion.App\Core\RelayCommand.cs` | ICommand implementation |
| `C:\...\AICompanion\src\AICompanion.App\Core\ServiceCollectionExtensions.cs` | DI registration |
| `C:\...\AICompanion\src\AICompanion.Webhook\AICompanion.Webhook.csproj` | Webhook project |
| `C:\...\AICompanion\src\AICompanion.Webhook\Program.cs` | Minimal API entry |

## NuGet Packages

### AICompanion.App
```xml
<PackageReference Include="Anthropic" Version="0.*" />
<PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="10.*" />
<PackageReference Include="Quartz" Version="3.*" />
<PackageReference Include="Quartz.Extensions.DependencyInjection" Version="3.*" />
<PackageReference Include="Quartz.Extensions.Hosting" Version="3.*" />
<PackageReference Include="H.NotifyIcon.Wpf" Version="2.*" />
<PackageReference Include="Microsoft.Toolkit.Uwp.Notifications" Version="7.*" />
<PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="8.*" />
<PackageReference Include="Microsoft.Extensions.Hosting" Version="8.*" />
<PackageReference Include="CommunityToolkit.Mvvm" Version="8.*" />
<PackageReference Include="Serilog.Sinks.File" Version="5.*" />
```

### AICompanion.Webhook
```xml
<PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="8.*" />
```

## Implementation Steps

1. Create solution and project structure via `dotnet new`
2. Configure `.csproj` files with correct TFM (`net8.0-windows10.0.17763.0`)
3. Add all NuGet packages
4. Create `ViewModelBase` with `INotifyPropertyChanged`
5. Create `RelayCommand` and `AsyncRelayCommand` (or use CommunityToolkit.Mvvm)
6. Setup DI in `App.xaml.cs` - register services, viewmodels, windows
7. Create placeholder `MainWindow` and `MainWindowViewModel`
8. Configure Serilog for file logging
9. Add `.editorconfig` and code style settings
10. Test build succeeds

## Todo List
- [x] Create solution structure
- [x] Configure WPF project csproj
- [x] Configure Webhook project csproj
- [x] Add NuGet packages (minor version adjustments noted in review)
- [x] Implement ViewModelBase (using CommunityToolkit.Mvvm instead of custom)
- [x] Setup DI container
- [x] Create MainWindow placeholder
- [x] Configure Serilog logging
- [x] Verify build succeeds

## Success Criteria
- Solution builds without errors
- DI container resolves MainWindow and ViewModel
- Serilog writes to log file
- App launches and shows placeholder window

## Risk Assessment
| Risk | Likelihood | Impact | Mitigation |
|------|------------|--------|------------|
| Package version conflicts | Medium | Medium | Use explicit versions |
| TFM incompatibility | Low | High | Test on target Windows |

## Security Considerations
- Store connection strings in user secrets or env vars
- Never commit API keys to source control
- Add `.gitignore` for secrets

## Implementation Notes

### Deviations from Plan
1. **RelayCommand**: Used `CommunityToolkit.Mvvm` source generators (`[RelayCommand]` attribute) instead of custom implementation - follows modern best practices
2. **Package Versions**:
   - EF Core PostgreSQL: v9.* instead of v10.*
   - Microsoft.Extensions: v9.* instead of v8.*
   - Serilog base package added implicitly via transitive dependencies

### Code Review
- **Report**: `plans/reports/code-reviewer-251218-phase1-setup-review.md`
- **Status**: PASS - Build succeeds, tests pass (5/5), no critical issues
- **Findings**: 3 high priority, 5 medium priority, 3 low priority suggestions documented

## Completion Notes

**Completed:** 2025-12-18

**Deliverables:**
- WPF solution structure created with proper MVVM architecture
- DI container fully configured using Microsoft.Extensions.DependencyInjection
- All MVP NuGet packages installed and versioned (see versions in Implementation Notes)
- ViewModelBase implemented via CommunityToolkit.Mvvm with source generators
- DI composition root configured in App.xaml.cs
- Serilog file logging operational
- Solution builds successfully with no errors
- Placeholder MainWindow & MainWindowViewModel functional
- Code review passed with actionable recommendations captured

**Quality Gates Met:**
- Build: PASS
- Tests: PASS (5/5)
- Code Review: PASS
- Security: PASS (no secrets in source control)

**Blockers Cleared:** None

**Ready for Phase 2:** YES - Database Models phase can proceed

## Next Steps
✅ **Phase 1 COMPLETE** - Proceed to [Phase 2: Database Models](./phase-02-database-models.md)
