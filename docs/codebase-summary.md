# AICompanion - Codebase Summary

## Project Overview

AICompanion is a comprehensive multi-project .NET 8 ecosystem delivering an intelligent desktop work companion with AI-powered task management, real-time communication, and extensible integration capabilities. The architecture supports cross-platform deployment with shared business logic, REST/SignalR backend, and multiple client applications.

**Current Status**: Phase H - AI-Powered Development Workflow (Active Development)
**Last Updated**: 2025-12-30
**Total Projects**: 5 (Core, API, App, Webhook, Tests)
**Codebase Size**: 858 files, ~1.9M tokens

## Technology Stack

### Core Framework & Runtime
- **.NET 8.0**: Target framework across all projects
- **C# 12**: Language features (file-scoped namespaces, primary constructors, pattern matching)
- **Windows Presentation Foundation (WPF)**: Desktop UI framework (.NET 8 with Windows 10.0.19041.0 support)
- **ASP.NET Core 8.0**: Backend API and webhook services

### AI & LLM Integration
- **Google Gemini 2.0 Flash**: Primary AI model integration via HttpClient
- **Anthropic Claude**: Legacy support (prepared for future phases)
- **Custom system prompts**: Task-context-aware responses with dynamic generation

### Data & Persistence
- **Entity Framework Core 9.x**: ORM for database operations
- **SQL Server / PostgreSQL**: Multi-database support
  - Default: SQL Server (SQLEXPRESS local development)
  - Alternative: PostgreSQL 14+ (configured via connection string)
- **EF Core Migrations**: Code-first database schema management

### UI & Presentation
- **XAML**: Declarative UI definitions for WPF
- **CommunityToolkit.Mvvm 8.x**: MVVM framework with ObservableObject, RelayCommand
- **H.NotifyIcon.Wpf 2.x**: System tray integration
- **Microsoft.Toolkit.Uwp.Notifications 7.x**: Toast notifications
- **Windows.Media.SpeechSynthesis**: Native TTS (Text-to-Speech)

### Background & Scheduling
- **Quartz 3.x**: Job scheduling framework
- **Quartz.Extensions.DependencyInjection**: DI integration
- **Quartz.Extensions.Hosting**: Hosted service support
- **Cron expressions**: Scheduled task definitions

### Real-Time Communication
- **SignalR**: WebSocket-based real-time hub communication
- **SignalR Hubs**: ChatHub and CodeHub for live message streaming

### Logging & Diagnostics
- **Serilog 4.x**: Structured logging library
- **Serilog.Sinks.File 6.x**: File-based log output with daily rotation
- **Serilog.Extensions.Hosting**: ASP.NET Core integration
- **Daily log rotation**: 7-day retention in `logs/` directory

### Dependency Injection & Configuration
- **Microsoft.Extensions.DependencyInjection 9.x**: Service container
- **Microsoft.Extensions.Configuration 9.x**: Config from JSON, environment variables
- **Microsoft.Extensions.Hosting 9.x**: Generic host for app lifecycle
- **Microsoft.Extensions.Http 9.x**: HttpClient factory

### Testing & Quality
- **xUnit 2.x**: Unit testing framework
- **Moq 4.x**: Mocking and test doubles
- **FluentAssertions 6.x**: Fluent assertion API
- **Microsoft.NET.Test.Sdk 17.x**: Test discovery and execution

### Code Quality & Consistency
- **EditorConfig**: Enforces C# style conventions (.editorconfig file)
- **Nullable Reference Types**: C# 8+ nullable annotations enabled globally
- **Implicit Usings**: Reduced boilerplate via auto-included namespaces

## Project Structure

```
AICompanion/
├── .claude/                                # Claude Code configuration & agent definitions
│   ├── agents/                            # Agent profiles (docs-manager, fullstack-developer, etc.)
│   ├── commands/                          # Slash command definitions
│   ├── skills/                            # Skills library for extended capabilities
│   ├── workflows/                         # Development workflow definitions
│   ├── hooks/                             # Git hooks and session initialization
│   ├── .ck.json                          # Claude Code configuration
│   ├── .env.example                      # Environment variable template
│   └── metadata.json                      # Project metadata
│
├── src/
│   ├── AICompanion.Core/                 # Shared business logic library
│   │   ├── Extensions/
│   │   │   └── ServiceCollectionExtensions.cs    # DI service registration
│   │   ├── Interfaces/
│   │   │   ├── IAIService.cs             # AI service abstraction
│   │   │   ├── ICodeAnalysisService.cs   # Code analysis service
│   │   │   ├── IConversationService.cs   # Conversation management
│   │   │   ├── IMemoryService.cs         # Memory/learning service
│   │   │   └── IToolExecutionService.cs  # Tool execution abstraction
│   │   ├── Models/
│   │   │   ├── BaseEntity.cs             # Base entity with Id, CreatedAt, UpdatedAt
│   │   │   ├── ChatMessage.cs            # Conversation message model
│   │   │   ├── CodeAnalysis.cs           # Code structure analysis results
│   │   │   └── MemoryEntry.cs            # Memory/learning entries
│   │   └── Services/
│   │       ├── AI/
│   │       │   └── ClaudeAIService.cs    # Claude AI implementation (legacy)
│   │       ├── CodeAnalysis/
│   │       │   └── CodeAnalysisService.cs # Static code analysis
│   │       ├── Memory/
│   │       │   └── InMemoryMemoryService.cs # In-memory memory storage
│   │       └── ToolExecutionService.cs   # Tool/function execution engine
│   │
│   ├── AICompanion.API/                  # REST/SignalR backend (ASP.NET Core)
│   │   ├── Controllers/
│   │   │   ├── ChatController.cs         # /api/chat endpoints
│   │   │   ├── CodeController.cs         # /api/code endpoints
│   │   │   └── MemoryController.cs       # /api/memory endpoints
│   │   ├── Hubs/
│   │   │   ├── ChatHub.cs                # Real-time chat via SignalR
│   │   │   └── CodeHub.cs                # Real-time code streaming
│   │   ├── Program.cs                    # Middleware and service configuration
│   │   └── AICompanion.API.csproj        # API project file
│   │
│   ├── AICompanion.App/                  # WPF desktop application
│   │   ├── Core/
│   │   │   ├── ServiceCollectionExtensions.cs    # DI registration (desktop)
│   │   │   ├── ViewModelBase.cs          # Base MVVM ViewModel
│   │   │   └── QuartzConfiguration.cs    # Background job scheduling
│   │   │
│   │   ├── Data/
│   │   │   ├── AppDbContext.cs           # Entity Framework DbContext
│   │   │   ├── Configurations/           # EF entity configurations
│   │   │   │   ├── TaskItemConfiguration.cs
│   │   │   │   ├── MessageConfiguration.cs
│   │   │   │   ├── AiWorkerConfiguration.cs
│   │   │   │   ├── ConversationThreadConfiguration.cs
│   │   │   │   └── ... (12+ configurations)
│   │   │   ├── Repositories/
│   │   │   │   ├── TaskRepository.cs     # Task data access
│   │   │   │   └── CompanionStateRepository.cs
│   │   │   └── QaDataSeeder.cs           # Test data initialization
│   │   │
│   │   ├── Models/
│   │   │   ├── BaseEntity.cs             # Base with soft delete support
│   │   │   ├── TaskItem.cs               # Task model with priority, status
│   │   │   ├── Message.cs                # Zalo message model
│   │   │   ├── AiWorker.cs               # AI worker agent model
│   │   │   ├── AiSkill.cs                # AI worker skills/capabilities
│   │   │   ├── ConversationThread.cs     # Conversation context
│   │   │   ├── ConversationMessage.cs    # Individual messages in thread
│   │   │   ├── CompanionState.cs         # Application state persistence
│   │   │   ├── ZaloToken.cs              # Zalo integration tokens
│   │   │   ├── AiCommunication.cs        # AI-to-AI messaging
│   │   │   ├── QaResponse.cs             # Q&A system responses
│   │   │   ├── Schedule.cs                # Scheduling/reminder model
│   │   │   └── Enums/                    # Enum definitions
│   │   │       ├── TaskPriority.cs       # High, Normal, Low
│   │   │       ├── TaskItemStatus.cs     # Pending, InProgress, Completed
│   │   │       ├── TaskCategory.cs       # Work, Personal, BugFix, Feature, etc.
│   │   │       └── ... (5+ enums)
│   │   │
│   │   ├── Services/
│   │   │   ├── Interfaces/
│   │   │   │   ├── IGeminiService.cs     # Gemini API abstraction
│   │   │   │   ├── IAiWorkerService.cs   # AI worker management
│   │   │   │   ├── IAiConversationEngine.cs
│   │   │   │   └── IAiCommunicationService.cs
│   │   │   ├── GeminiService.cs          # Google Gemini integration
│   │   │   ├── AiWorkerService.cs        # AI worker orchestration
│   │   │   ├── AiConversationEngine.cs   # Conversation flow engine
│   │   │   ├── AiCommunicationService.cs # Inter-AI messaging
│   │   │   └── QaService.cs              # Q&A response service
│   │   │
│   │   ├── ViewModels/
│   │   │   ├── MainWindowViewModel.cs    # Main window logic
│   │   │   ├── TaskItemViewModel.cs      # Task item presentation
│   │   │   ├── TaskListViewModel.cs      # Task list management
│   │   │   ├── AiWorkerViewModel.cs      # AI worker display model
│   │   │   └── AiWorkerGridViewModel.cs  # Grid view for workers
│   │   │
│   │   ├── Views/
│   │   │   ├── MainWindow.xaml           # Main application window
│   │   │   ├── MainWindow.xaml.cs        # Window code-behind
│   │   │   ├── AiConversationWindow.xaml # AI chat interface
│   │   │   ├── AiWorkerGridWindow.xaml   # AI worker management
│   │   │   └── AiWorkerGridView.xaml     # Grid view component
│   │   │
│   │   ├── App.xaml                      # Application resources
│   │   ├── App.xaml.cs                   # Application entry point & DI setup
│   │   ├── appsettings.json              # Configuration file
│   │   ├── AssemblyInfo.cs               # Assembly metadata
│   │   └── AICompanion.App.csproj        # WPF project file
│   │
│   └── AICompanion.Webhook/              # Zalo webhook service (ASP.NET Core)
│       ├── Program.cs                    # Webhook service bootstrap
│       └── AICompanion.Webhook.csproj    # Webhook project file
│
├── tests/
│   └── AICompanion.Tests/                # Unit & integration tests
│       ├── ViewModels/
│       │   └── MainWindowViewModelTests.cs # ViewModel tests
│       └── AICompanion.Tests.csproj      # Test project file
│
├── docs/                                 # Documentation (primary source of truth)
│   ├── project-overview-pdr.md          # Vision, requirements, roadmap
│   ├── codebase-summary.md              # THIS FILE - structure & organization
│   ├── code-standards.md                # Coding conventions & guidelines
│   ├── system-architecture.md           # Component design & interactions
│   ├── user-manual.md                   # End-user documentation
│   ├── project-roadmap.md               # Development phases & timeline
│   ├── google-cloud-free-trial-setup.md # API setup guides
│   ├── gemini-paid-tier-setup.md        # Paid tier configuration
│   └── ... (20+ feature documentation files)
│
├── plans/                                # Development plans & reports
│   ├── reports/                         # Completion reports by phase
│   └── *.md                             # Phase planning documents
│
├── .editorconfig                        # Code style enforcement
├── .gitignore                           # Git ignore patterns
├── AICompanion.sln                      # Visual Studio solution
├── CLAUDE.md                            # Claude Code guidance
├── README.md                            # Quick start documentation
└── repomix-output.xml                   # Full codebase snapshot (auto-generated)
```

## Key Architecture Patterns

### Dependency Injection (DI)
- **Composition Root**: `App.xaml.cs` configures ServiceProvider at startup
- **Extension Methods**: `ServiceCollectionExtensions` centralizes service registration
- **Scope**: Primarily Singletons for desktop application lifecycle
- **Lifetime Management**: Services registered once, reused throughout app lifetime
- **Logger Integration**: Serilog configured before DI setup

### MVVM Architecture
- **Base Class**: All ViewModels inherit from `ViewModelBase`
- **Property Binding**: Two-way XAML binding via `SetProperty` pattern
- **Commands**: `RelayCommand` attributes for declarative command definitions
- **Notifications**: `INotifyPropertyChanged` via CommunityToolkit.Mvvm
- **Busy State**: Global `IsBusy` property for operation indicators

### Entity Framework & Database
- **Code-First Approach**: EF migrations define schema evolution
- **Entity Configurations**: Fluent API configurations in dedicated classes
- **Soft Delete Pattern**: `SoftDeleteEntity` base class with `IsDeleted` flag
- **Audit Trail**: `CreatedAt`, `UpdatedAt` timestamps on all entities
- **Relationships**: Foreign keys and navigation properties for data integrity

### Service Layer Pattern
- **Interface Abstraction**: All services implement interfaces (e.g., `IGeminiService`)
- **Async/Await**: Non-blocking operations via Task-based APIs
- **Error Handling**: Structured exception handling with logging
- **Configuration**: Settings from `appsettings.json` and environment variables

### AI Integration Design
- **Google Gemini API**: Current production AI via HttpClient
- **System Prompts**: Dynamic context-aware prompts with task statistics
- **Message History**: Conversation state maintained for context
- **Single Request Optimization**: Exactly 1 API call per unique question (no retries)
- **Response Caching**: Common greetings cached to reduce API calls

### Logging Strategy
- **File Output**: `logs/aicompanion-{date}.log` (desktop), `logs/webhook-{date}.log` (API)
- **Rotation**: Daily log files with 7-day retention
- **Structured Logging**: Semantic logging with named parameters
- **Log Template**: Timestamp, level, message, exception details
- **Initialization**: Configured before DI setup for bootstrap diagnostics

## Data Models & Relationships

### Core Entities
- **TaskItem**: Work/personal tasks with priority, status, deadlines
- **Message**: Zalo OA messages (inbound/outbound with metadata)
- **CompanionState**: Application state persistence
- **ConversationThread**: Conversation context and history
- **ConversationMessage**: Individual messages within threads

### AI Worker System
- **AiWorker**: Agent definition with name, role, energy level
- **AiSkill**: Skill proficiency levels (1-10 scale)
- **AiCommunication**: Message passing between AI agents
- **TaskRequirement**: Task-specific requirements/constraints

### Configuration & State
- **Schedule**: Reminder/scheduling definitions
- **ZaloToken**: OAuth tokens for Zalo integration
- **QaResponse**: Q&A system cached responses

## Code Standards & Conventions

### Naming
- **Pascal Case**: Classes, Methods, Properties, Namespaces, Enums
- **camelCase**: Private fields, parameters, local variables
- **Underscore Prefix**: Private instance fields (`_logger`, `_repository`)
- **Async Suffix**: Methods returning Task (e.g., `ProcessAsync()`)

### File Organization
- **File-Scoped Namespaces**: Required (C# 11+)
- **Convention**: `namespace [RootNamespace].[FolderPath.DotSeparated];`
- **Single Responsibility**: One public class per file
- **Folder Structure**: Models/, Services/, ViewModels/, Views/, Data/, etc.

### C# Language Features
- **Nullable Reference Types**: Enabled globally; `?` for optional, `!` for certainty
- **Pattern Matching**: `is not null`, `is Type variable` preferred
- **Expression-Bodied**: Single-line properties/methods use `=>` syntax
- **Var Keyword**: Used when type obvious from assignment
- **Primary Constructors**: C# 12 feature for parameter-to-field assignments

### Documentation
- **XML Comments**: Required on all public types and members
- **Comment Style**: Explain "why", not "what"
- **Summary Tags**: `<summary>`, `<param>`, `<returns>`, `<exception>`
- **TODO Comments**: Used sparingly with context and issue reference

## Testing Approach

### Unit Testing Framework
- **Test Framework**: xUnit with FluentAssertions
- **Mocking**: Moq for service isolation
- **Naming Pattern**: `MethodName_Scenario_ExpectedResult`
- **AAA Pattern**: Arrange-Act-Assert structure required

### Test Coverage
- **Target**: >80% code coverage
- **Focus**: ViewModel logic, service behavior, data access
- **Example**: `MainWindowViewModelTests.cs` demonstrates patterns

## Configuration & Environment

### appsettings.json
- **Gemini**: API key (environment variable override available)
- **ConnectionStrings**: Database connection (SQL Server, PostgreSQL)
- **Claude**: Legacy AI model configuration
- **Zalo**: Chat OA integration credentials
- **Companion**: Application name, wake/rest times
- **Conversation**: Message history limits, auto-continue behavior

### Environment Variables
- `GEMINI_API_KEY`: Override config file setting
- `.env.example`: Template for local configuration
- `SQLEXPRESS` or PostgreSQL connection string

## Build & Runtime

### Project Files
- **WPF App**: .NET 8.0 Windows 10.0.19041.0 (ensures compatibility)
- **API Service**: Standard .NET 8.0
- **Core Library**: Multi-targeting ready (net8.0)
- **Tests**: .NET 8.0 with test runner

### NuGet Dependencies
- **Major versions pinned**: 8.x, 9.x, 3.x, 4.x
- **Patch flexibility**: 4.* allows point releases
- **Framework compatibility**: Net8.0 across solution

### Build Targets
- **Output Type**: WinExe (desktop), Exe (console/API), Library (Core)
- **Runtime Identifiers**: Windows-specific (wpf requirement)
- **Nullable**: Enabled for type safety

## Recent Development Activity

### Latest Commits (2025-12-26 onwards)
- TTS improvements with emoji removal
- AI worker grid implementation
- Multi-AI communication system
- Task assignment functionality
- Gemini integration refinement

### Current Focus Areas
1. **AI Worker Orchestration**: 12 specialized agents with skill profiles
2. **Real-Time Chat**: SignalR-based messaging
3. **Task Context**: Dynamic system prompts with work statistics
4. **Performance**: Single-request optimization, response caching

## Next Development Phases

### Phase H (Current): AI-Powered Development Workflow
- AI workers execute coding tasks autonomously
- Code generation with quality verification
- Automated testing and bug fixing
- Pull request creation and review

### Phase I: AI Worker Code Execution (Q2 2026)
- Specialized developer roles per AI worker
- Git integration for automated commits
- Code quality checks and performance profiling

### Phase J: AI Team Collaboration (Q3 2026)
- Multi-worker project decomposition
- Inter-AI negotiation and conflict resolution
- Autonomous feature implementation

### Phase K: Autonomous Development Cycles (Q4 2026)
- Full sprint planning and execution
- Self-healing code and auto-optimization
- Production monitoring with rollback

## File Location Reference

**Critical Configuration**:
- appsettings.json: `src/AICompanion.App/`
- .editorconfig: Root directory
- CLAUDE.md: Root directory
- Workflows: `.claude/workflows/`

**Primary Codebase**:
- Core Logic: `src/AICompanion.Core/`
- Desktop App: `src/AICompanion.App/`
- Backend API: `src/AICompanion.API/`
- Webhooks: `src/AICompanion.Webhook/`

**Documentation Hub**:
- All docs: `docs/` directory
- Plans & Reports: `plans/` directory
- Code Snapshot: `repomix-output.xml`

## Related Documentation

- [Project Overview & PDR](./project-overview-pdr.md) - Vision, requirements, phases
- [Code Standards](./code-standards.md) - Development guidelines
- [System Architecture](./system-architecture.md) - Component design & interactions
- [User Manual](./user-manual.md) - End-user features and usage
- [Development Roadmap](./project-roadmap.md) - Phase timeline and deliverables
