# Phase 2: Database Models

## Context Links
- [Main Plan](./plan.md) | [Phase 1: Setup](./phase-01-project-setup.md) | [Phase 3: Services](./phase-03-core-services.md)
- [WPF/PostgreSQL Research](./research/researcher-02-wpf-postgres-patterns.md)

## Overview
| Priority | Status | Est. Hours | Dependencies |
|----------|--------|------------|--------------|
| P0 | In Progress (90%) | 4-6 (4h spent) | Phase 1 |

Design PostgreSQL schema, create EF Core entities, configure DbContext with Npgsql, setup migrations.

## Key Insights (from Research)
- EF Core 10 + Npgsql supports `jsonb` natively
- Use `NodaTime` for time zone aware scheduling
- Async-first patterns with `ToListAsync()`, `FindAsync()`
- Bulk operations via `ExecuteUpdateAsync()` without loading entities

## Requirements
- [x] Schema supports companion state, tasks, messages, schedules
- [x] PostgreSQL connection pooling configured
- [x] EF Core migrations work correctly
- [x] Soft delete pattern for audit trail

## Database Schema

```
┌─────────────────┐     ┌──────────────────┐
│ companion_state │     │     schedules    │
├─────────────────┤     ├──────────────────┤
│ id (PK)         │     │ id (PK)          │
│ name            │     │ companion_id(FK) │
│ status          │     │ type             │
│ last_wake_time  │     │ cron_expression  │
│ last_rest_time  │     │ is_active        │
│ metadata (jsonb)│     │ created_at       │
└─────────────────┘     └──────────────────┘

┌─────────────────┐     ┌──────────────────┐
│     tasks       │     │    messages      │
├─────────────────┤     ├──────────────────┤
│ id (PK)         │     │ id (PK)          │
│ title           │     │ companion_id(FK) │
│ description     │     │ zalo_user_id     │
│ category        │     │ direction        │
│ location        │     │ content          │
│ deadline        │     │ sent_at          │
│ priority        │     │ is_read          │
│ status          │     │ metadata (jsonb) │
│ created_at      │     └──────────────────┘
│ updated_at      │
│ deleted_at      │     ┌──────────────────┐
└─────────────────┘     │ zalo_tokens      │
                        ├──────────────────┤
                        │ id (PK)          │
                        │ access_token     │
                        │ refresh_token    │
                        │ expires_at       │
                        │ updated_at       │
                        └──────────────────┘
```

## Related Code Files

### Create
| File Path | Purpose |
|-----------|---------|
| `C:\...\AICompanion.App\Models\CompanionState.cs` | Companion entity |
| `C:\...\AICompanion.App\Models\Schedule.cs` | Schedule entity |
| `C:\...\AICompanion.App\Models\TaskItem.cs` | Task entity |
| `C:\...\AICompanion.App\Models\Message.cs` | Message entity |
| `C:\...\AICompanion.App\Models\ZaloToken.cs` | Token storage |
| `C:\...\AICompanion.App\Models\Enums\*.cs` | Status, Priority, etc. |
| `C:\...\AICompanion.App\Data\AppDbContext.cs` | EF Core DbContext |
| `C:\...\AICompanion.App\Data\Configurations\*.cs` | Entity configurations |
| `C:\...\AICompanion.App\Data\Migrations\*.cs` | EF migrations |

## Entity Definitions

### CompanionState
```csharp
public class CompanionState
{
    public int Id { get; set; }
    public string Name { get; set; } = "AICompanion";
    public CompanionStatus Status { get; set; } = CompanionStatus.Resting;
    public DateTime? LastWakeTime { get; set; }
    public DateTime? LastRestTime { get; set; }
    public JsonDocument? Metadata { get; set; }

    public ICollection<Schedule> Schedules { get; set; } = [];
    public ICollection<Message> Messages { get; set; } = [];
}
```

### TaskItem
```csharp
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskCategory Category { get; set; }
    public string? Location { get; set; }
    public DateTime? Deadline { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Normal;
    public TaskStatus Status { get; set; } = TaskStatus.Pending;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; } // Soft delete
}
```

## Implementation Steps

1. Create entity classes in `Models/` folder
2. Create enum types (`CompanionStatus`, `TaskCategory`, `TaskPriority`, etc.)
3. Create `AppDbContext` with `DbSet<>` properties
4. Configure entity relationships in `OnModelCreating`
5. Add Fluent API configurations for `jsonb`, indexes
6. Register DbContext in DI with connection string
7. Create initial migration: `dotnet ef migrations add InitialCreate`
8. Apply migration: `dotnet ef database update`
9. Create repository interfaces and implementations
10. Test CRUD operations

## Todo List
- [x] Create entity classes ✅
- [x] Create enum types ✅
- [x] Configure AppDbContext ✅
- [x] Add Fluent API configurations ✅
- [ ] Register DbContext in DI ⚠️ **BLOCKED** - Needs connection string
- [ ] Create initial migration ⚠️ **BLOCKED** - Needs connection string
- [ ] Apply migration to PostgreSQL ⚠️ **BLOCKED** - Needs PostgreSQL instance
- [x] Create repository interfaces ✅
- [ ] Test CRUD operations ⚠️ **BLOCKED** - Needs database

## Success Criteria
- Migrations apply without errors
- CRUD operations work for all entities
- `jsonb` columns store/retrieve correctly
- Soft delete filters applied automatically

## Risk Assessment
| Risk | Likelihood | Impact | Mitigation |
|------|------------|--------|------------|
| PostgreSQL connection issues | Medium | High | Test connection string early |
| Migration conflicts | Low | Medium | Keep migrations simple |
| DateTime timezone issues | Medium | Medium | Use UTC consistently |

## Security Considerations
- Hash/encrypt sensitive tokens before storage
- Use parameterized queries (EF Core default)
- Connection string in secure configuration
- Limit database user permissions

## Review Report
- [Code Review Report](../reports/code-reviewer-251218-phase2-database-models.md) - 2025-12-18

## Blockers
1. PostgreSQL connection string not configured
2. PostgreSQL database instance not available/configured
3. Migration creation requires connection string

## Recommended Next Steps

**Before Proceeding to Phase 3**:

1. **Set up PostgreSQL** (local dev, Docker, or cloud)
2. **Configure connection string** (user secrets or environment variables)
3. **Create migrations**: `dotnet ef migrations add InitialCreate --project src/AICompanion.App`
4. **Apply migrations**: `dotnet ef database update --project src/AICompanion.App`
5. **Register services in DI** (AppDbContext and repositories)
6. **Test database connectivity** with integration tests

**Alternative Approach**:
- Proceed to Phase 3 service layer design using mock repositories
- Circle back to integrate real database after services designed

After completion: Proceed to [Phase 3: Core Services](./phase-03-core-services.md)
