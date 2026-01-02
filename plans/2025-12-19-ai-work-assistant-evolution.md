# AI Work Assistant Evolution Plan

**Date**: 2025-12-19
**Status**: Draft
**Scope**: Transform AICompanion from task manager to intelligent cross-platform AI development assistant

---

## Vision

Evolve AICompanion into a powerful AI work assistant that:
- Supports **multiple platforms** (Desktop, Mobile, Web)
- **Understands code** like Claude Code does
- **Learns and remembers** daily interactions and solved problems
- **Integrates with IDEs** while maintaining conversational ability

---

## Current State vs Target State

| Aspect | Current | Target |
|--------|---------|--------|
| **Platforms** | Windows WPF only | Desktop + Mobile + Web |
| **AI Capability** | Chat + Task reminders | Code understanding + Critical thinking |
| **Memory** | Session-only | Persistent learning across days |
| **IDE** | None | VS Code + JetBrains integration |
| **Code Analysis** | None | Read, parse, analyze codebases |

---

## Architecture Evolution

### New High-Level Architecture

```
┌─────────────────────────────────────────────────────────────────────┐
│                        Client Applications                          │
├─────────────────┬─────────────────┬─────────────────┬───────────────┤
│   WPF Desktop   │   MAUI Mobile   │   Blazor Web    │  IDE Plugins  │
│   (existing)    │   (iOS/Android) │   (Browser)     │  (VS Code/JB) │
└────────┬────────┴────────┬────────┴────────┬────────┴───────┬───────┘
         │                 │                 │                │
         └─────────────────┴────────┬────────┴────────────────┘
                                    │
                     ┌──────────────▼──────────────┐
                     │      AICompanion.Core       │
                     │   (Shared Business Logic)   │
                     ├─────────────────────────────┤
                     │ • Conversation Engine       │
                     │ • Code Analysis Service     │
                     │ • Memory & Learning System  │
                     │ • Tool Execution Engine     │
                     └──────────────┬──────────────┘
                                    │
                     ┌──────────────▼──────────────┐
                     │    AICompanion.API          │
                     │   (REST/gRPC Backend)       │
                     ├─────────────────────────────┤
                     │ • Authentication            │
                     │ • Session Management        │
                     │ • Real-time (SignalR)       │
                     └──────────────┬──────────────┘
                                    │
              ┌─────────────────────┼─────────────────────┐
              │                     │                     │
    ┌─────────▼─────────┐ ┌────────▼────────┐ ┌─────────▼─────────┐
    │   Claude API      │ │   PostgreSQL    │ │   Vector Store    │
    │   (Anthropic)     │ │   (Persistence) │ │   (Memory/RAG)    │
    └───────────────────┘ └─────────────────┘ └───────────────────┘
```

---

## Implementation Phases

### Phase A: Core Extraction & API Layer (Foundation)

**Objective**: Extract shared logic into `AICompanion.Core` and create REST API backend

**New Projects**:
```
src/
├── AICompanion.Core/           # Shared business logic (NEW)
│   ├── Services/
│   │   ├── IConversationEngine.cs
│   │   ├── ICodeAnalysisService.cs
│   │   ├── IMemoryService.cs
│   │   └── IToolExecutionService.cs
│   ├── Models/
│   └── Abstractions/
├── AICompanion.API/            # REST/SignalR backend (NEW)
│   ├── Controllers/
│   ├── Hubs/
│   └── Program.cs
├── AICompanion.App/            # WPF (existing, refactored)
└── AICompanion.Webhook/        # Zalo webhook (existing)
```

**Key Deliverables**:
1. Extract `ClaudeService`, `TaskService`, `CompanionBrainService` to Core
2. Create REST API endpoints for conversation, tasks, memory
3. Add SignalR hub for real-time streaming
4. Refactor WPF app to consume API (optional: direct Core usage)

---

### Phase B: Code Understanding System

**Objective**: Enable reading, parsing, and understanding codebases

**Components**:

```csharp
namespace AICompanion.Core.Services.CodeAnalysis
{
    public interface ICodeAnalysisService
    {
        // File Operations
        Task<FileContent> ReadFileAsync(string path);
        Task<IEnumerable<FileInfo>> GlobFilesAsync(string pattern);
        Task<IEnumerable<SearchResult>> SearchContentAsync(string pattern, SearchOptions options);

        // Code Understanding
        Task<CodeStructure> ParseFileAsync(string path);
        Task<ProjectStructure> AnalyzeProjectAsync(string rootPath);
        Task<IEnumerable<Symbol>> FindSymbolsAsync(string query);

        // Context Building
        Task<CodeContext> BuildContextAsync(string query, int maxTokens);
    }
}
```

**Capabilities**:
| Feature | Description |
|---------|-------------|
| **File Reading** | Read any text/code file with encoding detection |
| **Glob Search** | Find files by pattern (`**/*.cs`, `src/**/*.ts`) |
| **Content Search** | Regex search across files (like ripgrep) |
| **AST Parsing** | Parse C#, TypeScript, Python, etc. for structure |
| **Symbol Search** | Find classes, methods, functions by name |
| **Context Building** | Gather relevant code for AI context |

**Supported Languages** (Phase 1):
- C# (Roslyn)
- TypeScript/JavaScript (TypeScript Compiler API)
- Python (tree-sitter)
- JSON/YAML/Markdown

---

### Phase C: Memory & Learning System

**Objective**: Persistent memory across sessions with learning capabilities

**Architecture**:

```
┌─────────────────────────────────────────────────────────┐
│                    Memory System                         │
├───────────────┬───────────────────┬─────────────────────┤
│  Short-Term   │    Long-Term      │    Knowledge Base   │
│  (Session)    │    (PostgreSQL)   │    (Vector Store)   │
├───────────────┼───────────────────┼─────────────────────┤
│ • Current     │ • Conversations   │ • Code embeddings   │
│   context     │ • Solved problems │ • Problem patterns  │
│ • Active      │ • User prefs      │ • Solution templates│
│   files       │ • Project context │ • Learned insights  │
└───────────────┴───────────────────┴─────────────────────┘
```

**Database Schema Additions**:

```sql
-- Memory entries for solved problems
CREATE TABLE memory_entries (
    id UUID PRIMARY KEY,
    type VARCHAR(50) NOT NULL,           -- 'problem', 'solution', 'insight', 'preference'
    title VARCHAR(500) NOT NULL,
    content TEXT NOT NULL,
    context JSONB,                         -- Related files, project, tags
    embedding VECTOR(1536),               -- For semantic search
    importance_score DECIMAL(3,2),
    created_at TIMESTAMP DEFAULT NOW(),
    last_accessed_at TIMESTAMP
);

-- Daily summaries
CREATE TABLE daily_summaries (
    id UUID PRIMARY KEY,
    date DATE UNIQUE NOT NULL,
    problems_solved INTEGER DEFAULT 0,
    conversations_count INTEGER DEFAULT 0,
    key_learnings TEXT[],
    summary TEXT,
    created_at TIMESTAMP DEFAULT NOW()
);

-- Conversation threads with full history
CREATE TABLE conversation_threads (
    id UUID PRIMARY KEY,
    title VARCHAR(500),
    project_context VARCHAR(500),
    started_at TIMESTAMP DEFAULT NOW(),
    last_message_at TIMESTAMP,
    message_count INTEGER DEFAULT 0,
    status VARCHAR(20) DEFAULT 'active'
);

CREATE TABLE conversation_messages (
    id UUID PRIMARY KEY,
    thread_id UUID REFERENCES conversation_threads(id),
    role VARCHAR(20) NOT NULL,           -- 'user', 'assistant', 'system'
    content TEXT NOT NULL,
    tokens_used INTEGER,
    tool_calls JSONB,
    created_at TIMESTAMP DEFAULT NOW()
);
```

**Memory Service Interface**:

```csharp
public interface IMemoryService
{
    // Problem & Solution Tracking
    Task<Guid> RecordProblemAsync(ProblemEntry problem);
    Task<Guid> RecordSolutionAsync(Guid problemId, SolutionEntry solution);

    // Semantic Search
    Task<IEnumerable<MemoryEntry>> SearchMemoryAsync(string query, int limit = 10);
    Task<IEnumerable<MemoryEntry>> GetRelevantContextAsync(string currentTask);

    // Daily Learning
    Task<DailySummary> GenerateDailySummaryAsync(DateTime date);
    Task<IEnumerable<string>> GetRecentInsightsAsync(int days = 7);

    // Conversation History
    Task<ConversationThread> GetOrCreateThreadAsync(string? projectContext);
    Task SaveMessageAsync(Guid threadId, Message message);
    Task<IEnumerable<Message>> GetConversationHistoryAsync(Guid threadId, int limit = 50);
}
```

---

### Phase D: Cross-Platform Clients

**Objective**: Extend to Mobile and Web platforms

#### D1: MAUI Mobile App

```
src/AICompanion.Mobile/
├── Platforms/
│   ├── Android/
│   └── iOS/
├── Views/
│   ├── ChatPage.xaml
│   ├── CodeViewerPage.xaml
│   └── SettingsPage.xaml
├── ViewModels/
├── Services/
│   └── ApiClient.cs          # Connects to AICompanion.API
└── MauiProgram.cs
```

**Features**:
- Chat with AI assistant
- Voice input/output
- View code snippets (read-only)
- Push notifications
- Sync with desktop session

#### D2: Blazor Web App

```
src/AICompanion.Web/
├── Components/
│   ├── ChatComponent.razor
│   ├── CodeViewer.razor
│   └── MemoryBrowser.razor
├── Pages/
│   ├── Index.razor
│   ├── Chat.razor
│   └── Settings.razor
├── Services/
│   └── ApiClient.cs
└── Program.cs
```

**Features**:
- Full chat experience in browser
- Code viewing with syntax highlighting
- Memory/history browsing
- Real-time updates via SignalR

---

### Phase E: IDE Integration

**Objective**: Integrate with VS Code and JetBrains IDEs

#### E1: VS Code Extension

```
vscode-extension/
├── src/
│   ├── extension.ts           # Entry point
│   ├── chatPanel.ts           # Webview chat panel
│   ├── codeActions.ts         # AI-powered code actions
│   ├── completions.ts         # Inline completions
│   └── apiClient.ts           # Connect to AICompanion.API
├── package.json
└── tsconfig.json
```

**Capabilities**:
| Feature | Description |
|---------|-------------|
| **Chat Panel** | Side panel for conversation |
| **Context Menu** | "Ask AI about this code" |
| **Code Actions** | "Explain", "Refactor", "Fix" |
| **Inline Suggestions** | AI-powered completions |
| **File Context** | Auto-include relevant files |

#### E2: JetBrains Plugin

```
jetbrains-plugin/
├── src/main/kotlin/
│   ├── AICompanionPlugin.kt
│   ├── ChatToolWindow.kt
│   ├── CodeAnalysisAction.kt
│   └── ApiClient.kt
├── src/main/resources/
│   └── META-INF/plugin.xml
└── build.gradle.kts
```

**Capabilities**: Same as VS Code extension, adapted for IntelliJ platform

---

### Phase F: Advanced AI Capabilities

**Objective**: Enable critical thinking and advanced reasoning

**Enhanced System Prompts**:

```csharp
public class PromptTemplates
{
    public static string CriticalThinking => """
        You are an AI assistant with critical thinking capabilities.

        When analyzing problems:
        1. Identify assumptions and question them
        2. Consider multiple perspectives
        3. Evaluate evidence and reasoning
        4. Identify potential biases
        5. Draw logical conclusions

        When coding:
        1. Consider edge cases and error scenarios
        2. Evaluate trade-offs (performance vs readability)
        3. Suggest alternatives when appropriate
        4. Explain reasoning behind recommendations
        """;

    public static string CodeReview => """
        You are reviewing code with a critical eye.

        Check for:
        - Security vulnerabilities
        - Performance issues
        - Code maintainability
        - Best practices violations
        - Potential bugs

        Provide constructive feedback with specific suggestions.
        """;
}
```

**Tool Execution Engine**:

```csharp
public interface IToolExecutionService
{
    // File Operations
    Task<string> ReadFileAsync(string path);
    Task WriteFileAsync(string path, string content);
    Task<IEnumerable<string>> SearchFilesAsync(string pattern);

    // Terminal Operations
    Task<CommandResult> ExecuteCommandAsync(string command, string? workingDir = null);

    // Code Operations
    Task<AnalysisResult> AnalyzeCodeAsync(string code, string language);
    Task<RefactorResult> SuggestRefactorAsync(string code, string instruction);

    // Web Operations
    Task<string> FetchWebContentAsync(string url);
    Task<SearchResults> WebSearchAsync(string query);
}
```

---

## Implementation Priority

| Phase | Priority | Dependencies | Effort |
|-------|----------|--------------|--------|
| **A: Core & API** | P0 | None | High |
| **B: Code Understanding** | P0 | Phase A | High |
| **C: Memory System** | P1 | Phase A | Medium |
| **D1: Mobile App** | P2 | Phase A | Medium |
| **D2: Web App** | P2 | Phase A | Medium |
| **E1: VS Code Ext** | P1 | Phase A, B | Medium |
| **E2: JetBrains** | P3 | Phase A, B | Medium |
| **F: Advanced AI** | P1 | Phase A, B, C | Medium |

---

## Recommended Starting Point

### Immediate Next Steps (Start Today)

1. **Create `AICompanion.Core` project**
   - Extract interfaces and shared models
   - Move business logic from WPF app

2. **Create `AICompanion.API` project**
   - REST endpoints for conversation
   - SignalR hub for streaming
   - Authentication setup

3. **Implement basic Code Analysis**
   - File reading service
   - Glob/search capabilities
   - Integration with Claude for code understanding

4. **Add Memory persistence**
   - Conversation history tables
   - Basic semantic search setup

---

## Technology Decisions

| Component | Technology | Reason |
|-----------|------------|--------|
| **Shared Core** | .NET 8 Class Library | Cross-platform, type-safe |
| **API Backend** | ASP.NET Core 8 | Mature, performant |
| **Real-time** | SignalR | Built-in, supports all clients |
| **Mobile** | .NET MAUI | Single codebase for iOS/Android |
| **Web** | Blazor WebAssembly | C# everywhere, reuse models |
| **Vector Store** | pgvector (PostgreSQL) | No extra infra, good enough |
| **VS Code** | TypeScript | Standard for extensions |
| **JetBrains** | Kotlin | Standard for plugins |

---

## Success Metrics

| Metric | Target |
|--------|--------|
| Code files readable | 100% of text-based files |
| Memory recall accuracy | >90% relevant context |
| Cross-platform parity | 80% feature match |
| IDE response time | <2s for code actions |
| Daily learning entries | Auto-summarize >90% conversations |

---

## Unresolved Questions

1. **Authentication**: Should mobile/web require separate login or sync with desktop?
2. **Vector Store**: pgvector sufficient or need dedicated solution (Qdrant, Pinecone)?
3. **Code Execution**: Should AI be able to execute code/commands automatically?
4. **Offline Mode**: How much functionality should work without internet?
5. **Multi-user**: Single user or support team collaboration?

---

## Next Action

Ready to begin with **Phase A: Core Extraction & API Layer**?

This will establish the foundation for all subsequent phases and enable cross-platform development.
