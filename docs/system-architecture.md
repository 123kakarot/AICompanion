# AICompanion - System Architecture

## Architecture Overview

AICompanion follows a **Layered Architecture** pattern with clear separation of concerns across multiple application tiers. The system is designed for extensibility, with a shared Core library providing reusable business logic, a REST/SignalR API backend enabling cross-platform access, and multiple client applications (desktop, mobile, web).

**Last Updated**: 2025-12-30
**Architecture Pattern**: Layered Architecture with Clean Architecture principles
**Communication**: REST API, SignalR WebSockets, direct desktop integration

## High-Level System Diagram

```
┌─────────────────────────────────────────────────────────────────────────┐
│                        Client Applications                              │
├──────────────────┬──────────────────┬──────────────────┬────────────────┤
│   WPF Desktop    │   MAUI Mobile    │   Blazor Web     │  IDE Plugins   │
│   (Windows)      │  (iOS/Android)   │   (Browser)      │(VS Code/JetBrains)
└────────┬─────────┴────────┬─────────┴────────┬─────────┴────────┬──────┘
         │                  │                  │                 │
         └──────────────────┴────────┬─────────┴─────────────────┘
                                    │
                   ┌────────────────▼─────────────────┐
                   │      AICompanion.Core            │
                   │   (Shared Business Logic)        │
                   ├──────────────────────────────────┤
                   │  • IAIService Interface          │
                   │  • IMemoryService Interface      │
                   │  • IConversationService          │
                   │  • ICodeAnalysisService          │
                   │  • IToolExecutionService         │
                   │  • Base models & entities        │
                   └────────────────┬──────────────────┘
                                    │
                   ┌────────────────▼─────────────────┐
                   │    AICompanion.API               │
                   │ (REST/SignalR Backend)           │
                   ├──────────────────────────────────┤
                   │  REST Endpoints:                 │
                   │    /api/chat                     │
                   │    /api/code                     │
                   │    /api/memory                   │
                   │    /api/tasks                    │
                   │  SignalR Hubs:                   │
                   │    /hubs/chat                    │
                   │    /hubs/code                    │
                   └────────────────┬──────────────────┘
                                    │
              ┌─────────────────────┼─────────────────────┐
              │                     │                     │
    ┌─────────▼────────┐  ┌────────▼────────┐  ┌────────▼────────┐
    │  Google Gemini   │  │   SQL Server    │  │   Vector Store  │
    │  API (Production)│  │   / PostgreSQL  │  │   (Memory/RAG)  │
    │                 │  │ (Persistence)   │  │  (Semantic Srch)│
    └──────────────────┘  └─────────────────┘  └─────────────────┘

                  ┌──────────────────────────┐
                  │  Webhook Service         │
                  │  (Zalo Integration)      │
                  ├──────────────────────────┤
                  │  /webhook/zalo           │
                  │  Health Check Endpoint   │
                  └──────────────────────────┘
```

## Architecture Layers

### 1. Presentation Layer (Client Applications)

#### Desktop Application (WPF)
**Project**: `AICompanion.App`
**Technology**: Windows Presentation Foundation (.NET 8)
**Responsibilities**:
- User interface rendering
- User input capture and validation
- Window lifecycle management
- System tray integration
- Audio output (TTS) control

**Key Components**:
- **Views**: XAML-defined UI layouts
  - `MainWindow.xaml`: Primary application window with chat interface
  - `AiConversationWindow.xaml`: AI conversation view
  - `AiWorkerGridWindow.xaml`: AI worker management UI
  - `AiWorkerGridView.xaml`: Reusable grid component

- **Code-Behind**: Event handlers and UI-specific logic
  - `MainWindow.xaml.cs`: Window events, lifecycle
  - Minimal business logic (deferred to ViewModels)

#### Mobile Application (MAUI) - Planned
**Project**: `AICompanion.Mobile` (future)
**Technology**: .NET MAUI
**Target Platforms**: iOS, Android

#### Web Application (Blazor) - Planned
**Project**: `AICompanion.Web` (future)
**Technology**: Blazor Server/WebAssembly
**Target Platforms**: Browser (Chrome, Edge, Firefox)

### 2. Application/Presentation Logic Layer

#### ViewModels (MVVM Pattern)

**Base Class**: `ViewModelBase` (inherits CommunityToolkit.Mvvm.ComponentModel.ObservableObject)
- Provides: `IsBusy` property for UI activity indicators
- Provides: `SetProperty(ref field, value)` for automatic PropertyChanged notifications
- Implements: `INotifyPropertyChanged` for two-way binding

**Key ViewModels**:

| ViewModel | Purpose | Key Properties | Key Commands |
|-----------|---------|-----------------|---|
| `MainWindowViewModel` | Main window logic | Title, StatusMessage, IsBusy | ShowAboutCommand, ExitCommand |
| `TaskListViewModel` | Task list management | Tasks, SelectedTask, Filter | AddTask, EditTask, DeleteTask, CompleteTask |
| `AiWorkerGridViewModel` | AI worker display | Workers, SelectedWorker, Teams | AssignTask, UpdateEnergy |
| `ConversationViewModel` | Chat interface | Messages, CurrentMessage | SendMessage, ClearHistory |
| `TaskItemViewModel` | Individual task display | Title, Priority, Status | ToggleStatus, Edit |

**Binding Strategy**:
- Two-way XAML binding via property setters
- Commands via `RelayCommand` attributes
- CollectionChanged notifications via `ObservableCollection<T>`

### 3. Business Logic Layer

#### Service Layer

**Core Services** (Implemented across projects):

| Service Interface | Implementation | Purpose |
|------------------|-----------------|---------|
| `IGeminiService` | `GeminiService` | Google Gemini API integration for AI responses |
| `IAiWorkerService` | `AiWorkerService` | AI worker management and orchestration |
| `IAiConversationEngine` | `AiConversationEngine` | Conversation flow management |
| `IAiCommunicationService` | `AiCommunicationService` | Inter-AI message passing |
| `IQaService` | `QaService` | Q&A system with cached responses |

**Service Responsibilities**:

**GeminiService**:
- HTTP communication with Gemini API
- Request building from system prompt + message history
- Response parsing and caching
- Rate limit handling (no retries)
- Temperature and token configuration

**AiWorkerService**:
- Worker profile management (name, role, energy)
- Skill proficiency level tracking
- Capability scoring based on task requirements
- Auto-rest functionality at <20% energy
- Assignment and scheduling

**AiConversationEngine**:
- Message history management
- System prompt generation with task context
- Conversation thread tracking
- Language detection for multilingual support
- Conversation state persistence

**AiCommunicationService**:
- Direct AI-to-AI messaging
- Message broadcasting to multiple workers
- Response aggregation
- Message threading and context preservation

**QaService**:
- Cached response retrieval
- Response generation for known patterns
- Cache invalidation and refresh

#### Domain Models

**Entity Framework Data Models**:

```
BaseEntity (abstract)
├── Id (int PK)
├── CreatedAt (DateTime)
├── UpdatedAt (DateTime)

SoftDeleteEntity (abstract, extends BaseEntity)
└── IsDeleted (bool)

TaskItem (extends SoftDeleteEntity)
├── Title (string)
├── Description (string?)
├── Category (TaskCategory enum)
├── Location (string?)
├── Deadline (DateTime?)
├── Priority (TaskPriority enum)
├── Status (TaskItemStatus enum)
├── LastReminderAt (DateTime?)
├── Notes (string?)
├── AssignedWorkerId (int?)
└── AssignedWorker (AiWorker FK)

Message
├── CompanionId (int FK)
├── ZaloUserId (string)
├── Direction (MessageDirection enum)
├── Content (string)
├── SentAt (DateTime)
├── IsRead (bool)
├── Metadata (string JSON)
└── Companion (CompanionState FK)

AiWorker
├── Name (string)
├── Role (string)
├── Team (string)
├── EnergyLevel (int 0-100)
├── IsActive (bool)
├── Skills (List<AiSkill>)
└── Assignments (List<TaskItem>)

AiSkill
├── WorkerId (int FK)
├── SkillName (string)
├── ProficiencyLevel (int 1-10)
└── Worker (AiWorker FK)

ConversationThread
├── UserId (string)
├── Topic (string)
├── CreatedAt (DateTime)
├── LastActivityAt (DateTime)
├── Messages (List<ConversationMessage>)

ConversationMessage
├── ThreadId (int FK)
├── Content (string)
├── IsUser (bool)
├── CreatedAt (DateTime)
└── Thread (ConversationThread FK)

CompanionState
├── Name (string)
├── CurrentMood (string)
├── LastActivityAt (DateTime)
├── Settings (JSON)
└── Messages (List<Message>)
```

### 4. Data Access Layer

#### Entity Framework Core (EF Core 9.x)

**DbContext**: `AppDbContext`
- **Location**: `src/AICompanion.App/Data/AppDbContext.cs`
- **Responsibility**: Database connection, entity mapping, migrations
- **Databases Supported**: SQL Server (primary), PostgreSQL (alternative)

**Entity Configurations**:
- Fluent API configurations in `Data/Configurations/` folder
- Each entity has dedicated configuration class
- Defines: relationships, constraints, indexing, seeding

**Repositories**:
- `TaskRepository`: Task CRUD and search
- `CompanionStateRepository`: State persistence
- Repository pattern for data access abstraction

**Database Features**:
- **Migrations**: Code-first schema management
- **Soft Delete**: Logical deletion via `IsDeleted` flag
- **Timestamps**: Automatic `CreatedAt`, `UpdatedAt` tracking
- **Relationships**: Foreign keys and navigation properties
- **Indexing**: Performance optimization on frequently queried columns

### 5. External Integration Layer

#### AI Service Integration

**Google Gemini 2.0 Flash**:
- **Endpoint**: `https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent`
- **Authentication**: API key (environment or config file)
- **Request Format**: JSON with roles/parts/contents structure
- **Response Format**: Parsed to `GeminiResponse` object
- **Rate Limits**:
  - Free tier: 1,500 requests/day, 15 requests/minute
  - Paid tier: Higher limits with cost

**API Interaction Flow**:
```
1. Build system prompt with task context
2. Append conversation history
3. Create request body with generation config
4. POST to Gemini API with API key
5. Handle rate limiting (429 errors)
6. Parse response or throw HttpRequestException
7. Cache response for identical queries
8. Return completion string to caller
```

**System Prompt Structure**:
```
System Instructions: [Dynamic context]
- Total tasks: X
- Pending tasks: Y
- Completed today: Z
- Overdue tasks: W
- [Task statistics by category]

[User message]
```

#### Real-Time Communication (SignalR)

**ChatHub**: `/hubs/chat`
- **Methods**: `SendMessageAsync(message)`, `ReceiveMessage`, `UserConnected`, `UserDisconnected`
- **Purpose**: Real-time chat with multiple clients
- **Scalability**: SignalR handles reconnection, grouping

**CodeHub**: `/hubs/code`
- **Methods**: `StreamCodeAsync(code)`, `ReceiveCode`, `SyntaxHighlight`
- **Purpose**: Real-time code sharing and analysis

### 6. Background Job Processing

**Framework**: Quartz 3.x
**Location**: `src/AICompanion.App/Core/QuartzConfiguration.cs`

**Scheduled Jobs**:
- **DailyReminderJob**: Remind users of pending tasks (8 AM daily)
- **CompletionSummaryJob**: Daily task completion summary (5 PM)
- **MemoryCleanupJob**: Archive old conversations (weekly)
- **ZaloSyncJob**: Sync Zalo messages (every 5 minutes)

**Configuration**:
```csharp
// Example job registration
services.Configure<QuartzOptions>(options =>
{
    options.Scheduling.IgnoreMisfires = true;
});

// Cron expressions for scheduling
"0 0 8 * * ?" // 8 AM daily
"0 0 17 * * ?" // 5 PM daily
"0 0 0 ? * SUN" // Midnight Sunday
```

### 7. Webhook Service (Zalo Integration)

**Project**: `AICompanion.Webhook`
**Technology**: ASP.NET Core 8.0 minimal API
**Endpoints**:
- `POST /webhook/zalo`: Receive Zalo OA messages
- `GET /health`: Health check

**Message Flow**:
```
1. Zalo OA sends webhook event
2. Service validates signature (HMAC)
3. Parses event (text message, image, etc.)
4. Stores in database via Entity Framework
5. Triggers AI processing if applicable
6. Responds with 200 OK to Zalo
```

## Component Interaction Diagrams

### Desktop Application Flow

```
User Input (View)
    ↓
Command Handler (ViewModel)
    ↓
Service Call (BusinessLogic)
    ↓
GeminiService / DataRepository
    ↓
API / Database
    ↓
Response Processing
    ↓
Property Update (ViewModel)
    ↓
View Update (XAML Binding)
    ↓
Display to User
```

### Chat Message Processing

```
User types message in ChatBox
    ↓
MainWindowViewModel.SendMessageCommand
    ↓
Add to ConversationThread (DB)
    ↓
Build system prompt with task context
    ↓
Call GeminiService.GetCompletionAsync()
    ↓
Gemini API (HTTP POST)
    ↓
Parse response
    ↓
Cache response (if greeting)
    ↓
Store AI reply in ConversationMessage
    ↓
UpdateUI with response
    ↓
Optionally trigger TTS
```

### AI Worker Assignment Flow

```
TaskItem created
    ↓
AiWorkerService.FindBestWorkerAsync()
    ↓
Score workers based on:
  - Skill match (0-100)
  - Energy level (>20% required)
  - Current workload
    ↓
Select highest-scoring worker
    ↓
Update TaskItem.AssignedWorkerId
    ↓
Send notification to worker
    ↓
Update UI (AiWorkerGridViewModel)
```

## Cross-Cutting Concerns

### Logging (Serilog)

**Configuration**:
```csharp
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.File("logs/aicompanion-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 7,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();
```

**Log Levels**:
- **Debug**: Development diagnostics
- **Information**: Normal operation milestones
- **Warning**: Recoverable errors (rate limits, retries)
- **Error**: Service failures
- **Fatal**: Application shutdown events

### Error Handling

**Strategy**:
1. Exceptions bubble up with context
2. Services log exceptions before throwing
3. ViewModels catch and display user-friendly messages
4. No retry loops (single request per question)

**Example**:
```csharp
try
{
    var response = await _geminiService.GetCompletionAsync(prompt, messages);
}
catch (HttpRequestException ex)
{
    _logger.LogError(ex, "Gemini API failed");
    StatusMessage = "Failed to get response. Check API quota.";
}
```

### Configuration Management

**appsettings.json Structure**:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=...;Database=aicompanion;..."
  },
  "Gemini": {
    "ApiKey": "AIza...",
    "Model": "gemini-2.0-flash"
  },
  "Claude": {
    "ApiKey": "sk-...",
    "Model": "claude-sonnet-4-20250514"
  },
  "Zalo": {
    "AppId": "...",
    "SecretKey": "..."
  },
  "Companion": {
    "Name": "AICompanion",
    "DefaultWakeTime": "08:00",
    "DefaultRestTime": "22:00"
  },
  "Conversation": {
    "DefaultMaxTurns": 6,
    "AutoContinueDelay": 500
  }
}
```

**Environment Variables**:
- `GEMINI_API_KEY`: Overrides config for Gemini API key
- `ConnectionString`: Database connection override
- Standard .NET Core configuration hierarchy

## Security Architecture

### API Key Management
- **Storage**: `appsettings.json` (development) or environment variables (production)
- **Not Logged**: Sanitized before logging
- **Rotation**: Supported via environment variable change

### Data Protection
- **Sensitive Data**: Encrypted at rest via SQL Server TDE (optional)
- **Connection String**: Windows authentication or encrypted passwords
- **Validation**: Input validation on all public endpoints

### Authentication (Planned - Phase 6+)
- **OAuth2**: For Zalo integration
- **JWT**: For API authentication
- **RBAC**: Role-based access control for multi-user scenarios

## Performance Optimization

### Caching Strategy
- **Response Cache**: Common greetings cached (0 API calls on repeat)
- **Query Optimization**: EF Core eager loading with `.Include()`
- **Lazy Loading**: Off by default (explicit loading preferred)

### Request Optimization
- **Single Request**: Exactly 1 API call per unique question (no retries)
- **Timeout**: 30-second HTTP timeout for Gemini requests
- **Batch Operations**: Task loading in single query with related entities

### Database Performance
- **Indexing**: Indexes on frequently queried columns
- **Migration**: Proper schema design from code-first approach
- **Connection Pooling**: Built into EF Core and Npgsql

## Scalability Considerations

### Current (Phase H)
- **Single Desktop Instance**: Per-user installation
- **Local Database**: SQL Server Express on user machine
- **API Backend**: ASP.NET Core stateless (horizontal scalable)

### Future (Phase I-K)
- **Multi-tenant Support**: Planned for web/mobile clients
- **Database Sharding**: Task data partitioned by user/date
- **Caching Layer**: Redis for response caching
- **Message Queue**: RabbitMQ for async job processing

## Integration Points

### Zalo Messaging Platform
- **Webhook Receiver**: Dedicated webhook service
- **Token Storage**: OAuth tokens in ZaloToken entity
- **Message Sync**: Bidirectional message synchronization
- **Rate Limits**: Managed via Zalo API quotas

### GitHub Integration (Planned - Phase I)
- **Code Submission**: AI workers push code changes
- **PR Creation**: Automated pull request generation
- **Code Review**: AI-to-AI code review before merge

### VS Code / JetBrains IDEs (Planned - Phase L)
- **LSP Integration**: Language Server Protocol support
- **Inline Assistance**: AI suggestions in editor
- **Command Palette**: Quick access to AI features

## Deployment Architecture

### Desktop Application
- **Installer**: MSI (Windows Installer)
- **Update Mechanism**: Auto-update via version check + download
- **Configuration**: Local `appsettings.json` in user directory
- **Database**: Local SQL Server or attached MDF file

### Backend Services
- **Hosting**: Azure App Service, AWS Elastic Beanstalk, or self-hosted
- **Database**: Cloud-based PostgreSQL or SQL Server
- **Scaling**: Horizontal scaling via load balancer

## Related Architecture Decisions

### Why Layered Architecture?
- Clear separation of concerns
- Testability (mock layers independently)
- Maintainability (changes localized)
- Flexibility (swap implementations)

### Why EF Core over Dapper?
- LINQ support for complex queries
- Change tracking (audit trail)
- Migration support (schema versioning)
- Lazy loading and navigation properties

### Why Gemini over Claude?
- **Cost**: $0.008 per 100 messages (vs Claude premium)
- **Free Tier**: 1,500 requests/day (sufficient for testing)
- **Performance**: Gemini 2.0 Flash is extremely fast
- **Multilingual**: Superior non-English support

### Why SignalR for Real-Time?
- WebSocket abstraction
- Automatic reconnection
- Transport fallback (Server-Sent Events, Long Polling)
- Built-in grouping and broadcasting

## Related Documentation

- [Codebase Summary](./codebase-summary.md) - Project structure and file organization
- [Code Standards](./code-standards.md) - Development guidelines
- [Project Overview & PDR](./project-overview-pdr.md) - Vision and requirements
- [User Manual](./user-manual.md) - End-user features
