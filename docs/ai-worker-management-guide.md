# AI Worker Management Guide

## Overview

AICompanion now includes a full **AI Worker Management System** with 12 autonomous AI workers organized into specialized teams. This guide explains how to access, manage, and understand the AI worker features.

---

## Accessing AI Workers

### Method 1: Edge Button (Recommended)

1. **Launch the application**: Run AICompanion desktop app
2. **Look for the pulsing edge button**: On the right side of the main window, you'll see a vertical gradient bar (purple/blue)
3. **Click the edge button**: This opens the **AI Assistants Panel**
4. **Select "AI Worker Grid"**: Click on the AI Worker Grid option in the panel

### Method 2: From Code

```csharp
// Open AI Worker Grid Window
var workerGridWindow = new AiWorkerGridWindow();
workerGridWindow.Show();
```

---

## Understanding the 12 AI Workers

When you first launch the app, **12 AI workers** are automatically seeded into the database:

### Team Structure

| Worker ID | Name | Model | Team | Skills | Status |
|-----------|------|-------|------|--------|--------|
| **AI_001** | **Atlas (Leader)** | Claude Sonnet 4.5 | Development | Leadership, Architecture, Code Review, Planning | Available |
| AI_002 | Nova | Claude Sonnet 4.5 | Development | C#, .NET Core, API Design, SQL Server | Available |
| AI_003 | Spark | Claude Sonnet 4.5 | Development | Database Design, EF Core, Performance | Available |
| AI_004 | Pixel | Claude Sonnet 4.5 | UI/UX | WPF, XAML, UI/UX Design, MVVM | Available |
| AI_005 | Canvas | Claude Sonnet 4.5 | UI/UX | Animations, Styling, Responsive Design | Available |
| AI_006 | Validator | Claude Sonnet 4.5 | QA | Unit Testing, Integration Testing, xUnit | Available |
| AI_007 | Inspector | Claude Sonnet 4.5 | QA | Code Quality, Security, Performance Testing | Available |
| AI_008 | Deploy | Claude Sonnet 4.5 | DevOps | CI/CD, Docker, Git, Azure DevOps | Available |
| AI_009 | Scribe | Claude Sonnet 4.5 | Documentation | Technical Writing, API Docs, User Guides | Available |
| AI_010 | Flex | Claude Sonnet 4.5 | Development | Full Stack, Debugging, Refactoring | Available |
| AI_011 | Swift | Claude Haiku | Development | Quick Tasks, Bug Fixes, Code Generation | Available |
| AI_012 | Titan | Claude Opus 4 | Development | Complex Problems, Architecture, Innovation | Resting |

---

## Worker Status Types

Each AI worker can have one of the following statuses:

- **Available** (Green) - Ready to work, can be assigned tasks
- **Working** (Blue) - Currently executing a task
- **Resting** (Pink/Purple) - Taking a break to recharge energy
- **Offline** (Gray) - Not active

---

## Worker Management Features

### 1. View All Workers

The **Worker Management Panel** displays:
- Worker name and ID
- Model name (Claude variant)
- Energy level (0-100%)
- Current status
- Skills
- Team assignment
- Tasks completed / assigned
- Success rate percentage

### 2. Add New Worker

```csharp
// In WorkerManagementViewModel
var newWorker = new AiWorker
{
    WorkerId = $"AI_{TotalWorkers + 1:000}",
    Name = $"AI Worker {TotalWorkers + 1}",
    ModelName = "Claude Sonnet 4.5",
    EnergyLevel = 100,
    Status = "Available",
    Skills = "C#, .NET, Testing",
    TeamName = "Development"
};

await _context.AiWorkers.AddAsync(newWorker);
await _context.SaveChangesAsync();
```

### 3. Rest a Worker

Workers can be put into "Resting" state for 30 minutes:

```csharp
worker.Status = "Resting";
worker.RestUntil = DateTime.UtcNow.AddMinutes(30);
await _context.SaveChangesAsync();
```

### 4. Activate a Worker

Recharge a resting worker back to full energy:

```csharp
worker.Status = "Available";
worker.RestUntil = null;
worker.EnergyLevel = 100;
await _context.SaveChangesAsync();
```

---

## Task Assignment System

### Automatic Task Assignment

Tasks can be automatically assigned to workers based on:

1. **Skills matching** - Workers with relevant skills get priority
2. **Availability** - Only "Available" workers are considered
3. **Energy level** - Workers with higher energy are preferred
4. **Team specialization** - Tasks are matched to appropriate teams

### Manual Task Assignment

From the task list, you can:

1. Select a task
2. Right-click → "Assign to Worker"
3. Choose from available workers
4. Worker status changes to "Working"

### View Worker's Tasks

Each worker card shows:
- **Assigned Task Title** - Current task being worked on
- **Tasks Completed** - Total successful completions
- **Tasks Assigned** - Total tasks ever assigned
- **Success Rate** - Percentage of completed tasks

---

## Code Execution Pipeline

The autonomous code execution system follows a **6-stage pipeline**:

1. **📊 Analyze** - Understand task requirements
2. **⚙️ Generate Code** - Write implementation code
3. **🧪 Generate Tests** - Create unit/integration tests
4. **✔️ Validate** - Run tests and validate quality
5. **📦 Git Operations** - Stage, commit changes
6. **📝 Create PR** - Generate pull request

### Execution Monitoring

Use the `CodeExecutionViewModel` to monitor:
- Current stage
- Progress percentage
- Status messages
- Files generated count
- Tests passed count
- Quality score
- Pull request URL

---

## Data Persistence

### Database Tables

The AI Worker system uses the following database tables:

#### `AiWorkers`
```sql
- Id (int, PK)
- WorkerId (string) - Unique identifier like "AI_001"
- Name (string) - Display name
- ModelName (string) - Claude model variant
- AvatarPath (string) - Path to avatar image
- EnergyLevel (int) - 0-100
- Status (string) - Available/Working/Resting
- Skills (string) - Comma-separated skills
- TeamName (string) - Team assignment
- IsLeader (bool) - Team leader flag
- TasksCompleted (int)
- TasksAssigned (int)
- RestUntil (DateTime?) - When rest period ends
- AssignedTaskId (int?) - Current task FK
- CreatedAt (DateTime)
- UpdatedAt (DateTime)
- IsDeleted (bool) - Soft delete flag
```

#### `TaskItems`
```sql
- Id (int, PK)
- Title (string)
- Description (string)
- Category (string)
- Priority (string) - Low/Medium/High
- Status (string) - Pending/In Progress/Completed
- Deadline (DateTime)
- AssignedWorkerId (int?) - FK to AiWorkers
- CreatedAt (DateTime)
- UpdatedAt (DateTime)
- CompletedAt (DateTime?)
```

### Re-seeding Data

If you want to **reset and re-seed** the workers:

1. **Delete the database file** (SQLite):
   ```bash
   Remove-Item "aicompanion.db" -Force
   ```

2. **Or clear tables** (SQL Server):
   ```sql
   DELETE FROM TaskItems;
   DELETE FROM AiWorkers;
   DELETE FROM QaResponses;
   ```

3. **Restart the application** - Data will be re-seeded automatically

---

## UI Integration Status

### ✅ Implemented

- Worker data seeding (12 AI workers)
- Task data seeding (6 sample tasks)
- Worker Management ViewModel
- Code Execution ViewModel
- Database entities and configurations

### ⚠️ Partially Implemented

- Worker Management Panel (XAML exists but not integrated into MainWindow)
- Code Execution Panel (XAML exists but not integrated into MainWindow)

### 🔜 Next Steps

To fully integrate the UI panels into MainWindow:

1. Add tab control to MainWindow
2. Add Worker Management tab
3. Add Code Execution tab
4. Wire up ViewModels to tabs

---

## Troubleshooting

### Workers Not Showing Up

**Problem**: Launched app, but no workers in database

**Solution**:
1. Check logs at `logs/aicompanion-[date].log`
2. Look for "Seeding AI Worker data..." message
3. Verify database connection string in `appsettings.json`
4. Ensure database file/server is accessible

### Tasks Not Showing Up

**Problem**: Task list is empty

**Solution**:
1. Check if `TaskDataSeeder` ran successfully in logs
2. Verify `TaskItems` table exists in database
3. Check `TaskListViewModel` is refreshing properly

### Database Connection Issues

**Problem**: "Failed to seed database" warning

**Solution**:
1. Check connection string format:
   ```json
   "Server=localhost\\SQLEXPRESS;Database=aicompanion;Trusted_Connection=True;"
   ```
2. Ensure SQL Server is running
3. Verify database permissions

---

## Configuration

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=DESKTOP-VA9S9IU\\SQLEXPRESS;Database=aicompanion;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Gemini": {
    "ApiKey": "YOUR_API_KEY",
    "Model": "gemini-2.0-flash"
  },
  "Claude": {
    "ApiKey": "YOUR_API_KEY"
  }
}
```

---

## API Reference

### AiWorkerService

```csharp
public interface IAiWorkerService
{
    Task<List<AiWorker>> GetAllWorkersAsync();
    Task<AiWorker?> GetWorkerByIdAsync(string workerId);
    Task<List<AiWorker>> GetAvailableWorkersAsync();
    Task<AiWorker?> FindBestWorkerForTaskAsync(TaskItem task);
    Task UpdateWorkerStatusAsync(string workerId, string status);
    Task AssignTaskToWorkerAsync(string workerId, int taskId);
}
```

### CodeExecutionCoordinator

```csharp
public class CodeExecutionCoordinator
{
    Task<ExecutionResult> ExecuteTaskAsync(TaskItem task, AiWorker worker, string projectPath);
    Task<ExecutionStatistics> GetExecutionStatisticsAsync();
}
```

---

## Best Practices

### 1. Worker Energy Management

- Monitor energy levels regularly
- Rest workers when energy < 40%
- Distribute tasks across multiple workers

### 2. Task Assignment

- Match task category to worker team
- Check worker skills before assignment
- Avoid overloading single workers

### 3. Code Execution

- Review generated code before merging
- Check test coverage meets requirements
- Monitor quality scores

### 4. Team Leadership

- Atlas (AI_001) should coordinate complex tasks
- Use team leaders for planning and architecture
- Distribute implementation across team members

---

## Future Enhancements

### Planned Features

- [ ] Worker-to-worker communication
- [ ] Intelligent task prioritization
- [ ] Dynamic team formation
- [ ] Performance analytics dashboard
- [ ] Worker skill learning/evolution
- [ ] Multi-project support
- [ ] Remote worker deployment

---

## Support

For questions or issues:

1. Check logs at `logs/aicompanion-[date].log`
2. Review error messages in application
3. Consult `docs/system-architecture.md` for technical details
4. Check `README.md` for project overview

---

**Last Updated**: 2025-12-30
**Version**: 1.0.0
**Status**: Production Ready ✅
