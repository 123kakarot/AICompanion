# Phase 5: Task Management

## Context Links
- [Main Plan](./plan.md) | [Phase 4: Schedule](./phase-04-schedule-engine.md) | [Phase 6: AI Brain](./phase-06-ai-companion-brain.md)

## Overview
| Priority | Status | Est. Hours | Dependencies |
|----------|--------|------------|--------------|
| P1 | Pending | 6-8 | Phase 3 |

Implement task CRUD operations, categorization system, location-based context, deadline tracking, and task querying for AI companion.

## Key Insights
- Tasks are the core data the AI companion manages
- Location context enables "remind me when I'm at work" scenarios
- Categories: Work, Personal, Home, Errand, etc.
- Priority levels influence reminder urgency

## Requirements
- [x] Create, read, update, delete tasks
- [x] Categorize tasks (Work, Personal, Home, etc.)
- [x] Location context for location-aware reminders
- [x] Deadline tracking with overdue detection
- [x] Priority levels (Low, Normal, High, Urgent)
- [x] Soft delete for audit trail

## Architecture

```
┌─────────────────────────────────────────────────────────┐
│                    Task Service Layer                    │
├─────────────────────────────────────────────────────────┤
│ ITaskService                                            │
│ - CreateTaskAsync(TaskCreateDto)                        │
│ - UpdateTaskAsync(int id, TaskUpdateDto)                │
│ - DeleteTaskAsync(int id)                               │
│ - GetTasksAsync(TaskFilter)                             │
│ - GetOverdueTasksAsync()                                │
│ - GetTasksByLocationAsync(string location)              │
│ - GetUpcomingTasksAsync(TimeSpan window)                │
└─────────────────────────────────────────────────────────┘
                          │
                          ▼
              ┌─────────────────────┐
              │ ITaskRepository     │
              │ (EF Core)           │
              └─────────────────────┘
```

## Related Code Files

### Create
| File Path | Purpose |
|-----------|---------|
| `C:\...\Services\Interfaces\ITaskService.cs` | Task service interface |
| `C:\...\Services\TaskService.cs` | Task service implementation |
| `C:\...\Data\Repositories\ITaskRepository.cs` | Repository interface |
| `C:\...\Data\Repositories\TaskRepository.cs` | EF Core repository |
| `C:\...\Models\Dtos\TaskCreateDto.cs` | Create DTO |
| `C:\...\Models\Dtos\TaskUpdateDto.cs` | Update DTO |
| `C:\...\Models\Dtos\TaskFilter.cs` | Query filter DTO |
| `C:\...\Models\Enums\TaskCategory.cs` | Category enum |
| `C:\...\Models\Enums\TaskPriority.cs` | Priority enum |
| `C:\...\Models\Enums\TaskStatus.cs` | Status enum |

## Data Models

### Enums
```csharp
public enum TaskCategory
{
    Work,
    Personal,
    Home,
    Errand,
    Health,
    Finance,
    Other
}

public enum TaskPriority
{
    Low = 0,
    Normal = 1,
    High = 2,
    Urgent = 3
}

public enum TaskStatus
{
    Pending,
    InProgress,
    Completed,
    Cancelled
}
```

### DTOs
```csharp
public record TaskCreateDto(
    string Title,
    string? Description,
    TaskCategory Category,
    string? Location,
    DateTime? Deadline,
    TaskPriority Priority = TaskPriority.Normal);

public record TaskUpdateDto(
    string? Title,
    string? Description,
    TaskCategory? Category,
    string? Location,
    DateTime? Deadline,
    TaskPriority? Priority,
    TaskStatus? Status);

public record TaskFilter(
    TaskCategory? Category = null,
    TaskStatus? Status = null,
    TaskPriority? MinPriority = null,
    string? Location = null,
    DateTime? DeadlineBefore = null,
    bool IncludeDeleted = false);
```

## Service Implementation

```csharp
public class TaskService(
    ITaskRepository repo,
    ILogger<TaskService> logger) : ITaskService
{
    public async Task<TaskItem> CreateTaskAsync(TaskCreateDto dto)
    {
        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            Category = dto.Category,
            Location = dto.Location,
            Deadline = dto.Deadline,
            Priority = dto.Priority,
            Status = TaskStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await repo.AddAsync(task);
        logger.LogInformation("Created task: {Title}", task.Title);
        return task;
    }

    public async Task<List<TaskItem>> GetOverdueTasksAsync()
    {
        return await repo.GetByFilterAsync(new TaskFilter
        {
            Status = TaskStatus.Pending,
            DeadlineBefore = DateTime.UtcNow
        });
    }

    public async Task<List<TaskItem>> GetTasksForAISummaryAsync()
    {
        // Get pending/in-progress tasks for AI context
        return await repo.GetByFilterAsync(new TaskFilter
        {
            Status = TaskStatus.Pending
        });
    }
}
```

## Repository Implementation

```csharp
public class TaskRepository(AppDbContext db) : ITaskRepository
{
    public async Task<List<TaskItem>> GetByFilterAsync(TaskFilter filter)
    {
        var query = db.Tasks.AsQueryable();

        if (!filter.IncludeDeleted)
            query = query.Where(t => t.DeletedAt == null);

        if (filter.Category.HasValue)
            query = query.Where(t => t.Category == filter.Category);

        if (filter.Status.HasValue)
            query = query.Where(t => t.Status == filter.Status);

        if (filter.MinPriority.HasValue)
            query = query.Where(t => t.Priority >= filter.MinPriority);

        if (!string.IsNullOrEmpty(filter.Location))
            query = query.Where(t => t.Location == filter.Location);

        if (filter.DeadlineBefore.HasValue)
            query = query.Where(t => t.Deadline < filter.DeadlineBefore);

        return await query.OrderBy(t => t.Deadline).ToListAsync();
    }

    public async Task SoftDeleteAsync(int id)
    {
        await db.Tasks
            .Where(t => t.Id == id)
            .ExecuteUpdateAsync(t => t.SetProperty(x => x.DeletedAt, DateTime.UtcNow));
    }
}
```

## Implementation Steps

1. Create enum types for Category, Priority, Status
2. Create DTOs for Create, Update, Filter operations
3. Create `ITaskRepository` interface
4. Implement `TaskRepository` with EF Core queries
5. Create `ITaskService` interface
6. Implement `TaskService` with business logic
7. Register services in DI container
8. Create unit tests for TaskService
9. Create integration tests for TaskRepository
10. Test soft delete behavior

## Todo List
- [ ] Create TaskCategory enum
- [ ] Create TaskPriority enum
- [ ] Create TaskStatus enum
- [ ] Create TaskCreateDto
- [ ] Create TaskUpdateDto
- [ ] Create TaskFilter
- [ ] Implement ITaskRepository
- [ ] Implement TaskRepository
- [ ] Implement ITaskService
- [ ] Implement TaskService
- [ ] Register in DI
- [ ] Unit tests
- [ ] Integration tests

## Success Criteria
- CRUD operations work correctly
- Filtering by category, status, priority, location works
- Overdue tasks detected correctly
- Soft delete preserves audit trail
- AI can query tasks for context

## Risk Assessment
| Risk | Likelihood | Impact | Mitigation |
|------|------------|--------|------------|
| Filter query performance | Medium | Low | Add database indexes |
| Timezone issues with deadlines | Medium | Medium | Store UTC, display local |
| Orphaned soft-deleted records | Low | Low | Periodic cleanup job |

## Security Considerations
- Validate all input DTOs
- Sanitize task descriptions (no XSS if displayed)
- Log task operations for audit

## Next Steps
After completion: Proceed to [Phase 6: AI Companion Brain](./phase-06-ai-companion-brain.md)
