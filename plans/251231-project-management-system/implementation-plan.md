# Project Management System Implementation Plan

**Created**: 2025-12-31
**Status**: Planning
**Priority**: High
**Estimated Effort**: 8-12 hours

---

## Executive Summary

Add a Project Management System to AICompanion that enables organizing AI workers, tasks, and code repositories into project contexts. Projects will have team assignments, code access URLs, and can serve as containers for related tasks.

---

## 1. Requirements Analysis

### 1.1 Core Entities

**Project Entity**:
- Identification: `Id` (int PK), `Name`, `Description`
- Code Access: `RepositoryUrl` (GitHub/GitLab), `LocalCodePath` (optional)
- Team Assignment: `TeamName` (string, references existing team names)
- Status: `ProjectStatus` enum (Active, OnHold, Completed, Archived)
- Priority: `ProjectPriority` enum (Critical, High, Normal, Low)
- Timestamps: `CreatedAt`, `UpdatedAt`, `DeletedAt` (soft delete)

### 1.2 Relationships

```
┌─────────────┐         ┌─────────────┐
│   Project   │ 1----N  │  TaskItem   │
│ (TeamName)  │         │ (ProjectId) │
└─────────────┘         └─────────────┘
       │
       │ N-to-1 (conceptual via TeamName)
       ▼
┌─────────────┐
│  AiWorker   │
│ (TeamName)  │
└─────────────┘
```

- Project -> TeamName (string): Many projects can share team name
- TaskItem -> ProjectId (optional FK): Tasks can belong to a project
- AiWorker -> TeamName (string): Workers belong to teams; projects have team assignments

### 1.3 Existing Architecture Constraints

From codebase analysis:
- `AiWorker.TeamName`: String property (not foreign key to a Team table)
- Team names are currently: "Backend Development", "Full-Stack Development", "Fast Tasks & Support"
- Database uses EF Core with `AppDbContext`
- All entities inherit from `SoftDeleteEntity` (supports `DeletedAt`)
- Entity configurations use Fluent API in `Data/Configurations/`

---

## 2. Database Schema

### 2.1 New Table: `Projects`

```sql
CREATE TABLE Projects (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(2000) NULL,
    RepositoryUrl NVARCHAR(500) NULL,
    LocalCodePath NVARCHAR(500) NULL,
    TeamName NVARCHAR(100) NULL,
    Status INT NOT NULL DEFAULT 0,      -- ProjectStatus enum
    Priority INT NOT NULL DEFAULT 2,    -- ProjectPriority enum
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NOT NULL,
    DeletedAt DATETIME2 NULL
);

-- Indexes
CREATE INDEX IX_Projects_Status ON Projects(Status);
CREATE INDEX IX_Projects_TeamName ON Projects(TeamName);
CREATE INDEX IX_Projects_Priority ON Projects(Priority);
CREATE INDEX IX_Projects_DeletedAt ON Projects(DeletedAt);
```

### 2.2 Modify Existing Table: `tasks`

```sql
-- Add ProjectId column to tasks table
ALTER TABLE tasks ADD ProjectId INT NULL;

-- Foreign key constraint
ALTER TABLE tasks
ADD CONSTRAINT FK_Tasks_Projects
FOREIGN KEY (ProjectId) REFERENCES Projects(Id)
ON DELETE SET NULL;

-- Index for queries by project
CREATE INDEX IX_Tasks_ProjectId ON tasks(ProjectId);
```

---

## 3. Implementation Steps

### Phase 1: Data Layer (Models & Configurations)

| # | Task | File Path | Priority |
|---|------|-----------|----------|
| 1.1 | Create ProjectStatus enum | `src/AICompanion.App/Models/Enums/ProjectStatus.cs` | High |
| 1.2 | Create ProjectPriority enum | `src/AICompanion.App/Models/Enums/ProjectPriority.cs` | High |
| 1.3 | Create Project model class | `src/AICompanion.App/Models/Project.cs` | High |
| 1.4 | Update TaskItem model (add ProjectId) | `src/AICompanion.App/Models/TaskItem.cs` | High |
| 1.5 | Create ProjectConfiguration | `src/AICompanion.App/Data/Configurations/ProjectConfiguration.cs` | High |
| 1.6 | Update TaskItemConfiguration | `src/AICompanion.App/Data/Configurations/TaskItemConfiguration.cs` | High |
| 1.7 | Update AppDbContext | `src/AICompanion.App/Data/AppDbContext.cs` | High |
| 1.8 | Create EF Migration | `dotnet ef migrations add AddProjectManagement` | High |

### Phase 2: Service Layer

| # | Task | File Path | Priority |
|---|------|-----------|----------|
| 2.1 | Create IProjectService interface | `src/AICompanion.App/Services/Interfaces/IProjectService.cs` | High |
| 2.2 | Create ProjectService implementation | `src/AICompanion.App/Services/ProjectService.cs` | High |
| 2.3 | Register service in DI | `src/AICompanion.App/Core/ServiceCollectionExtensions.cs` | High |

### Phase 3: ViewModel Layer

| # | Task | File Path | Priority |
|---|------|-----------|----------|
| 3.1 | Create ProjectViewModel | `src/AICompanion.App/ViewModels/ProjectViewModel.cs` | High |
| 3.2 | Create ProjectListViewModel | `src/AICompanion.App/ViewModels/ProjectListViewModel.cs` | High |
| 3.3 | Create ProjectFormViewModel | `src/AICompanion.App/ViewModels/ProjectFormViewModel.cs` | Medium |

### Phase 4: UI Layer (XAML Views)

| # | Task | File Path | Priority |
|---|------|-----------|----------|
| 4.1 | Create ProjectListView.xaml | `src/AICompanion.App/Views/ProjectListView.xaml` | High |
| 4.2 | Create ProjectListView.xaml.cs | `src/AICompanion.App/Views/ProjectListView.xaml.cs` | High |
| 4.3 | Create ProjectFormWindow.xaml | `src/AICompanion.App/Views/ProjectFormWindow.xaml` | High |
| 4.4 | Create ProjectFormWindow.xaml.cs | `src/AICompanion.App/Views/ProjectFormWindow.xaml.cs` | High |
| 4.5 | Create ProjectDetailsView.xaml | `src/AICompanion.App/Views/ProjectDetailsView.xaml` | Medium |

### Phase 5: Integration

| # | Task | File Path | Priority |
|---|------|-----------|----------|
| 5.1 | Update TaskItem UI for project assignment | Update existing task views | Medium |
| 5.2 | Add project context to AI prompts | `src/AICompanion.App/Services/PromptTemplates.cs` | Medium |
| 5.3 | Create code access helper | `src/AICompanion.App/Services/ProjectCodeAccessService.cs` | Medium |

---

## 4. Detailed File Specifications

### 4.1 ProjectStatus.cs

```csharp
namespace AICompanion.App.Models.Enums;

/// <summary>
/// Status of a project in the system.
/// </summary>
public enum ProjectStatus
{
    /// <summary>Project is actively being worked on.</summary>
    Active = 0,

    /// <summary>Project is temporarily paused.</summary>
    OnHold = 1,

    /// <summary>Project has been completed.</summary>
    Completed = 2,

    /// <summary>Project is archived (historical).</summary>
    Archived = 3
}
```

### 4.2 ProjectPriority.cs

```csharp
namespace AICompanion.App.Models.Enums;

/// <summary>
/// Priority level of a project.
/// </summary>
public enum ProjectPriority
{
    Low = 0,
    Normal = 1,
    High = 2,
    Critical = 3
}
```

### 4.3 Project.cs

```csharp
using AICompanion.App.Models.Enums;

namespace AICompanion.App.Models;

/// <summary>
/// Represents a software project that can be assigned to a team.
/// Contains code repository information for AI worker access.
/// </summary>
public class Project : SoftDeleteEntity
{
    /// <summary>Project display name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Detailed project description.</summary>
    public string? Description { get; set; }

    /// <summary>URL to code repository (GitHub, GitLab, etc.).</summary>
    public string? RepositoryUrl { get; set; }

    /// <summary>Local file system path to code (optional).</summary>
    public string? LocalCodePath { get; set; }

    /// <summary>Team assigned to this project.</summary>
    public string? TeamName { get; set; }

    /// <summary>Current project status.</summary>
    public ProjectStatus Status { get; set; } = ProjectStatus.Active;

    /// <summary>Project priority level.</summary>
    public ProjectPriority Priority { get; set; } = ProjectPriority.Normal;

    /// <summary>Navigation: Tasks belonging to this project.</summary>
    public virtual ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();

    /// <summary>Check if project has code access configured.</summary>
    public bool HasCodeAccess => !string.IsNullOrEmpty(RepositoryUrl)
                                  || !string.IsNullOrEmpty(LocalCodePath);
}
```

### 4.4 TaskItem.cs Update

Add to existing `TaskItem.cs`:

```csharp
// Add property
/// <summary>ID of the project this task belongs to (optional).</summary>
public int? ProjectId { get; set; }

/// <summary>Navigation property to the project.</summary>
public virtual Project? Project { get; set; }
```

### 4.5 ProjectConfiguration.cs

```csharp
using AICompanion.App.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AICompanion.App.Data.Configurations;

/// <summary>
/// Entity Framework configuration for the Project entity.
/// </summary>
public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("Projects");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Description)
            .HasMaxLength(2000);

        builder.Property(p => p.RepositoryUrl)
            .HasMaxLength(500);

        builder.Property(p => p.LocalCodePath)
            .HasMaxLength(500);

        builder.Property(p => p.TeamName)
            .HasMaxLength(100);

        builder.Property(p => p.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(p => p.Priority)
            .HasConversion<int>()
            .IsRequired();

        // Soft delete query filter
        builder.HasQueryFilter(p => p.DeletedAt == null);

        // One-to-many: Project has many Tasks
        builder.HasMany(p => p.Tasks)
            .WithOne(t => t.Project)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.SetNull);

        // Indexes
        builder.HasIndex(p => p.Status);
        builder.HasIndex(p => p.TeamName);
        builder.HasIndex(p => p.Priority);
        builder.HasIndex(p => p.DeletedAt);
    }
}
```

### 4.6 IProjectService.cs

```csharp
using AICompanion.App.Models;
using AICompanion.App.Models.Enums;

namespace AICompanion.App.Services.Interfaces;

/// <summary>
/// Service for managing projects.
/// </summary>
public interface IProjectService
{
    Task<IEnumerable<Project>> GetAllProjectsAsync();
    Task<IEnumerable<Project>> GetProjectsByStatusAsync(ProjectStatus status);
    Task<IEnumerable<Project>> GetProjectsByTeamAsync(string teamName);
    Task<Project?> GetProjectByIdAsync(int id);
    Task<Project> CreateProjectAsync(Project project);
    Task<Project> UpdateProjectAsync(Project project);
    Task<bool> DeleteProjectAsync(int id);
    Task<bool> AssignTaskToProjectAsync(int taskId, int projectId);
    Task<bool> RemoveTaskFromProjectAsync(int taskId);
    Task<IEnumerable<TaskItem>> GetProjectTasksAsync(int projectId);
    Task<string?> GetProjectCodePathAsync(int projectId);
}
```

### 4.7 ProjectService.cs (Outline)

```csharp
using AICompanion.App.Data;
using AICompanion.App.Models;
using AICompanion.App.Models.Enums;
using AICompanion.App.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Services;

/// <summary>
/// Service for managing projects and their relationships.
/// </summary>
public class ProjectService : IProjectService
{
    private readonly AppDbContext _context;
    private readonly ILogger<ProjectService> _logger;

    public ProjectService(AppDbContext context, ILogger<ProjectService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // Implementation of all interface methods...
    // Follow patterns from AiWorkerService.cs
}
```

### 4.8 ProjectViewModel.cs (Outline)

```csharp
using AICompanion.App.Core;
using AICompanion.App.Models;
using AICompanion.App.Models.Enums;

namespace AICompanion.App.ViewModels;

/// <summary>
/// ViewModel for displaying a single project.
/// </summary>
public class ProjectViewModel : ViewModelBase
{
    private readonly Project _project;

    public ProjectViewModel(Project project)
    {
        _project = project;
    }

    public int Id => _project.Id;
    public string Name => _project.Name;
    public string? Description => _project.Description;
    public string? RepositoryUrl => _project.RepositoryUrl;
    public string? LocalCodePath => _project.LocalCodePath;
    public string? TeamName => _project.TeamName;
    public ProjectStatus Status => _project.Status;
    public ProjectPriority Priority => _project.Priority;
    public bool HasCodeAccess => _project.HasCodeAccess;
    public int TaskCount => _project.Tasks?.Count ?? 0;

    // Display helpers
    public string StatusDisplay => Status.ToString();
    public string PriorityDisplay => Priority.ToString();
    public string StatusColor => Status switch
    {
        ProjectStatus.Active => "#4CAF50",
        ProjectStatus.OnHold => "#FF9800",
        ProjectStatus.Completed => "#2196F3",
        ProjectStatus.Archived => "#9E9E9E",
        _ => "#757575"
    };
    public string PriorityColor => Priority switch
    {
        ProjectPriority.Critical => "#F44336",
        ProjectPriority.High => "#FF5722",
        ProjectPriority.Normal => "#2196F3",
        ProjectPriority.Low => "#4CAF50",
        _ => "#757575"
    };
}
```

### 4.9 ProjectListViewModel.cs (Outline)

```csharp
using System.Collections.ObjectModel;
using System.Windows.Input;
using AICompanion.App.Core;
using AICompanion.App.Models.Enums;
using AICompanion.App.Services.Interfaces;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.ViewModels;

/// <summary>
/// ViewModel for managing the project list view.
/// </summary>
public class ProjectListViewModel : ViewModelBase
{
    private readonly IProjectService _projectService;
    private readonly ILogger<ProjectListViewModel> _logger;

    public ProjectListViewModel(
        IProjectService projectService,
        ILogger<ProjectListViewModel> logger)
    {
        _projectService = projectService;
        _logger = logger;

        Projects = new ObservableCollection<ProjectViewModel>();

        // Commands
        RefreshCommand = new AsyncRelayCommand(LoadProjectsAsync);
        CreateProjectCommand = new RelayCommand(ShowCreateForm);
        EditProjectCommand = new RelayCommand<ProjectViewModel>(ShowEditForm);
        DeleteProjectCommand = new AsyncRelayCommand<ProjectViewModel>(DeleteProjectAsync);
        ViewDetailsCommand = new RelayCommand<ProjectViewModel>(ShowDetails);
    }

    public ObservableCollection<ProjectViewModel> Projects { get; }

    public ICommand RefreshCommand { get; }
    public ICommand CreateProjectCommand { get; }
    public ICommand EditProjectCommand { get; }
    public ICommand DeleteProjectCommand { get; }
    public ICommand ViewDetailsCommand { get; }

    // Selected filters
    public ProjectStatus? StatusFilter { get; set; }
    public string? TeamFilter { get; set; }
    public ProjectPriority? PriorityFilter { get; set; }

    // Implementation methods...
}
```

---

## 5. UI Mockup

### ProjectListView Layout

```
┌──────────────────────────────────────────────────────────────────┐
│  Project Management                          [+ New Project]     │
├──────────────────────────────────────────────────────────────────┤
│ Filters: [All Status ▼] [All Teams ▼] [All Priority ▼] [Refresh]│
├──────────────────────────────────────────────────────────────────┤
│ ┌────────────────────────────────────────────────────────────┐   │
│ │ [Active]  AICompanion                              [High]  │   │
│ │ Backend Development | 5 tasks | GitHub: github.com/...    │   │
│ │ [View] [Edit] [Delete]                                     │   │
│ └────────────────────────────────────────────────────────────┘   │
│ ┌────────────────────────────────────────────────────────────┐   │
│ │ [Active]  SchoolDB Project                       [Normal]  │   │
│ │ Full-Stack Development | 12 tasks | Local: C:\Projects\.. │   │
│ │ [View] [Edit] [Delete]                                     │   │
│ └────────────────────────────────────────────────────────────┘   │
│ ...                                                              │
└──────────────────────────────────────────────────────────────────┘
```

### ProjectFormWindow Layout

```
┌─────────────────────────────────────────────────────┐
│  Create/Edit Project                           [X]  │
├─────────────────────────────────────────────────────┤
│ Name:          [________________________]           │
│                                                     │
│ Description:   [________________________]           │
│                [________________________]           │
│                [________________________]           │
│                                                     │
│ Repository URL:[________________________] [Validate]│
│                                                     │
│ Local Path:    [________________________] [Browse]  │
│                                                     │
│ Team:          [Backend Development     ▼]          │
│                                                     │
│ Status:        [Active ▼]                           │
│                                                     │
│ Priority:      [Normal ▼]                           │
│                                                     │
├─────────────────────────────────────────────────────┤
│                        [Cancel]  [Save]             │
└─────────────────────────────────────────────────────┘
```

---

## 6. Code Access Integration

### 6.1 ProjectCodeAccessService.cs

```csharp
namespace AICompanion.App.Services;

/// <summary>
/// Service for accessing project code from repositories or local paths.
/// </summary>
public interface IProjectCodeAccessService
{
    /// <summary>Resolve code path for a project (local or cloned repo).</summary>
    Task<string?> ResolveCodePathAsync(int projectId);

    /// <summary>Check if repository URL is accessible.</summary>
    Task<bool> ValidateRepositoryUrlAsync(string url);

    /// <summary>Check if local path exists and is valid.</summary>
    bool ValidateLocalPath(string path);
}
```

### 6.2 Integration with AI Workers

When AI workers work on tasks linked to a project:
1. System prompt includes project context (name, description)
2. Code analysis service uses `ResolveCodePathAsync()` for file access
3. AI can reference `RepositoryUrl` for context

---

## 7. Files to Create/Modify

### New Files (11 files)

| Path | Description |
|------|-------------|
| `Models/Enums/ProjectStatus.cs` | Project status enum |
| `Models/Enums/ProjectPriority.cs` | Project priority enum |
| `Models/Project.cs` | Project entity model |
| `Data/Configurations/ProjectConfiguration.cs` | EF configuration |
| `Services/Interfaces/IProjectService.cs` | Service interface |
| `Services/ProjectService.cs` | Service implementation |
| `Services/ProjectCodeAccessService.cs` | Code access helper |
| `ViewModels/ProjectViewModel.cs` | Single project VM |
| `ViewModels/ProjectListViewModel.cs` | List view VM |
| `Views/ProjectListView.xaml` + `.cs` | List view (2 files) |
| `Views/ProjectFormWindow.xaml` + `.cs` | Form view (2 files) |

### Modify Existing Files (5 files)

| Path | Changes |
|------|---------|
| `Models/TaskItem.cs` | Add `ProjectId`, `Project` nav property |
| `Data/Configurations/TaskItemConfiguration.cs` | Add FK configuration |
| `Data/AppDbContext.cs` | Add `DbSet<Project>` |
| `Core/ServiceCollectionExtensions.cs` | Register new services/VMs |
| `Views/MainWindow.xaml` | Add navigation to projects |

### EF Migration

```bash
cd src/AICompanion.App
dotnet ef migrations add AddProjectManagement --context AppDbContext
dotnet ef database update
```

---

## 8. Implementation Order (Dependency Graph)

```
Phase 1 (Data Layer) - Must complete first
├── 1.1 ProjectStatus.cs
├── 1.2 ProjectPriority.cs
├── 1.3 Project.cs (depends on 1.1, 1.2)
├── 1.4 TaskItem.cs update
├── 1.5 ProjectConfiguration.cs (depends on 1.3)
├── 1.6 TaskItemConfiguration.cs update
├── 1.7 AppDbContext.cs update
└── 1.8 EF Migration (depends on all above)

Phase 2 (Service Layer) - After Phase 1
├── 2.1 IProjectService.cs
├── 2.2 ProjectService.cs (depends on 2.1)
└── 2.3 DI registration (depends on 2.2)

Phase 3 (ViewModel) - After Phase 2
├── 3.1 ProjectViewModel.cs
├── 3.2 ProjectListViewModel.cs (depends on 3.1)
└── 3.3 ProjectFormViewModel.cs

Phase 4 (UI) - After Phase 3
├── 4.1-4.2 ProjectListView (depends on 3.2)
├── 4.3-4.4 ProjectFormWindow (depends on 3.3)
└── 4.5 ProjectDetailsView

Phase 5 (Integration) - After Phase 4
├── 5.1 Task UI updates
├── 5.2 AI prompt integration
└── 5.3 Code access service
```

---

## 9. Testing Requirements

### Unit Tests

- `ProjectServiceTests.cs`: CRUD operations, team filtering, task assignment
- `ProjectViewModelTests.cs`: Property display, color mappings
- `ProjectListViewModelTests.cs`: Commands, filtering, refresh

### Integration Tests

- Database migration verification
- Foreign key constraint testing
- Soft delete cascade behavior

---

## 10. Risk Assessment

| Risk | Impact | Mitigation |
|------|--------|------------|
| Migration fails on existing DB | High | Backup DB before migration; test on copy |
| Team names don't match | Medium | Document valid team names; add validation |
| Breaking existing TaskItem usage | Medium | Make ProjectId nullable; test existing flows |
| Performance with many projects | Low | Add pagination if >100 projects |

---

## 11. Unresolved Questions

1. **Team Table**: Should we formalize teams into a separate `Teams` table for better integrity, or continue using string TeamName? (Recommendation: Keep string for now, refactor later)

2. **Code Cloning**: Should the system automatically clone repositories, or just reference URLs? (Recommendation: Start with reference-only, add cloning later)

3. **Project Archiving**: When archiving a project, should linked tasks also be archived? (Recommendation: Keep tasks independent with SetNull behavior)

4. **Multi-team Projects**: Can a project have multiple teams? (Recommendation: Single team per project for simplicity; can extend later)

---

## 12. Acceptance Criteria

- [ ] Projects can be created with name, description, code URLs, team assignment
- [ ] Projects display in grid/list view with status and priority indicators
- [ ] Tasks can be assigned to projects
- [ ] Filtering by status, team, and priority works correctly
- [ ] Soft delete preserves project data with DeletedAt timestamp
- [ ] AI workers can access project context when working on linked tasks
- [ ] Code analysis can use project's local path or repository URL
- [ ] All existing functionality remains intact (no regressions)

---

## Summary

This plan adds a comprehensive Project Management System to AICompanion with:
- 11 new files, 5 modified files
- Clean architecture following existing patterns (MVVM, Service Layer, EF Core)
- Integration with existing AI worker and task systems
- Code access capability for AI-assisted development

Estimated implementation time: 8-12 hours across 5 phases.
