# AICompanion

An intelligent cross-platform AI work assistant with **project-aware responses**, real-time task tracking, and voice interaction.

## 🌟 What's New (2025-12-26)

### ✅ Project-Aware AI Responses
AI now has **full visibility** into your task data and provides **specific, actionable answers**:
- "What did I complete today?" → "You completed 3 tasks today!"
- "How many pending tasks?" → "You have 8 pending tasks remaining"
- "Am I on track?" → "You have 2 overdue tasks, let's prioritize them"

**How it works**: Dynamic system prompt includes real-time task statistics (total, pending, completed today/week, overdue) on every message.

📖 [Read more](docs/project-aware-ai-responses.md)

### ✅ Dynamic Speech Bubble Timeout
Chat bubbles now stay visible based on message length (3-30 seconds):
- Short messages: ~3-5 seconds
- Medium messages: ~10-15 seconds
- Long messages: ~20-30 seconds (capped)

**How it works**: Calculates timeout based on reading time (~250 chars/min) and TTS speaking time (~150 words/min).

📖 [Read more](docs/dynamic-speech-bubble-timeout.md)

### ✅ Scrollable Chat Bubbles
Long messages now show a scroll bar automatically (200px max height):
- Messages < 200px: No scroll bar
- Messages > 200px: Vertical scroll bar appears
- Smooth mouse wheel scrolling

📖 [Read more](docs/scrollable-chat-bubble.md)

### ✅ Single Request Optimization
**Zero wasted API calls**:
- Exactly 1 request per unique question (no retries)
- Response caching for greetings (0 requests on repeat)
- Immediate error handling (no retry loops)
- Expected usage: 50-100 calls/day (93%+ buffer under 1,500/day limit)

📖 [Read more](docs/single-request-optimization.md)

### ✅ Gemini API Integration
Switched from Claude to **Google Gemini 2.0 Flash**:
- **Free Tier**: 1,500 requests/day, 15 requests/minute
- **Cost**: $0.008 per 100 messages (~$1-2/month)
- **Google Cloud Free Trial**: $300 credit for 90 days
- **Performance**: Fast, multilingual, cost-effective

📖 [Setup Guide](docs/google-cloud-free-trial-setup.md) | [Paid Tier](docs/gemini-paid-tier-setup.md)

---

## Vision

Transform from a task manager into a powerful AI development assistant that:
- **Understands your work** - Real-time task awareness and context
- **Learns and remembers** - Persistent memory across sessions
- **Speaks to you** - Text-to-Speech with multiple voices
- **Works everywhere** - Desktop, Mobile, Web, and IDE integration
- **Provides intelligent assistance** - Programming support and critical thinking

---

## Architecture

```
┌─────────────────────────────────────────────────────────────────────┐
│                        Client Applications                          │
├─────────────────┬─────────────────┬─────────────────┬───────────────┤
│   WPF Desktop   │   MAUI Mobile   │   Blazor Web    │  IDE Plugins  │
└────────┬────────┴────────┬────────┴────────┬────────┴───────┬───────┘
         └─────────────────┴────────┬────────┴────────────────┘
                     ┌──────────────▼──────────────┐
                     │      AICompanion.Core       │
                     │   (Shared Business Logic)   │
                     └──────────────┬──────────────┘
                     ┌──────────────▼──────────────┐
                     │    AICompanion.API          │
                     │   (REST/SignalR Backend)    │
                     └──────────────┬──────────────┘
              ┌─────────────────────┼─────────────────────┐
              ▼                     ▼                     ▼
         Gemini API           PostgreSQL           Vector Store
```

---

## Projects

| Project | Description |
|---------|-------------|
| **AICompanion.Core** | Shared business logic - AI, Code Analysis, Memory, Tools |
| **AICompanion.API** | REST/SignalR backend for cross-platform clients |
| **AICompanion.App** | WPF desktop application (Windows) with TTS support |
| **AICompanion.Webhook** | Zalo integration webhook service |
| **AICompanion.Tests** | Unit and integration tests |

---

## 🎯 Core Features

### 🤖 Project-Aware AI Chat
- **Real-time task context**: AI knows your task statistics (total, pending, completed, overdue)
- **Specific answers**: "You completed 3 tasks today" instead of generic advice
- **Actionable suggestions**: Prioritization help based on actual workload
- **Multi-language support**: Detects and responds in user's language
- **Response caching**: Instant replies for common greetings

### 📊 Task Management
- **Smart tracking**: Pending, completed, overdue tasks with deadlines
- **Statistics**: Daily/weekly completion rates
- **Priority system**: High, Medium, Low with color-coded indicators
- **Category organization**: Work, Personal, Bug Fix, Feature, etc.
- **Search & filter**: Find tasks quickly

### 🎙️ Text-to-Speech (TTS)
- **Windows Speech Synthesis**: Built-in voice support
- **Voice selection**: Choose from installed voices
- **Auto-speech**: Optional TTS for all AI responses
- **Cancel control**: Stop current speech anytime
- **Emoji removal**: Clean text for better TTS quality

### 💬 Smart Chat Interface
- **Dynamic bubbles**: Timeout based on message length (3-30s)
- **Scrollable content**: Long messages show scroll bar (200px max)
- **Visual feedback**: Mood indicators (happy, thinking, worried)
- **Keyboard shortcuts**: Enter to send, Ctrl+Enter for new line
- **Message debouncing**: Prevents rapid-fire requests (1s minimum)

### 📈 Performance & Optimization
- **Single API request**: Exactly 1 call per unique question
- **Zero retries**: Immediate error handling (no wasted calls)
- **Greeting cache**: 0 requests on repeated "Hi", "Hello", etc.
- **Expected usage**: 50-100 API calls/day (93%+ quota remaining)
- **Cost-effective**: ~$1-2/month or free with Google Cloud trial

### 🧠 AI Worker Management System
Complete multi-AI worker orchestration with team hierarchy and skill-based task assignment.

**Features:**
- **12 AI Workers** across 3 specialized teams (Backend, Full-Stack, Support)
- **Team Hierarchy** with designated leaders (⭐ badges)
- **Skill Profiles** - 36 skills with proficiency levels (1-10)
- **Capability Scoring** - Automatic best worker selection (0-100 score)
- **Inter-AI Communication** - Message passing and broadcast support
- **Energy Management** - Auto-rest at <20% with real-time countdown
- **Task Assignment UI** - Grid view with one-click assignment

**Teams:**
1. **Backend Development** (Sonnet) - Backend, API, Database, Authentication
2. **Full-Stack Development** (Opus) - Frontend, Backend, UI/UX, Database
3. **Fast Tasks & Support** (Haiku) - Testing, Documentation, Bug Fixing

📖 [Documentation](plans/2025-12-25-ai-worker-management-system-complete.md)

### 🔧 Code Analysis
- File reading with language detection
- Glob pattern file search
- Content search (regex support)
- Code structure parsing (classes, methods, symbols)
- Project analysis

### 💾 Memory System
- Problem/solution tracking
- Insight recording
- Semantic search
- Daily summaries
- Persistent learning

---

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK
- SQL Server (or SQL Server Express)
- Google Gemini API key ([Get free trial](docs/google-cloud-free-trial-setup.md))

### Quick Start

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/AICompanion.git
   cd AICompanion
   ```

2. **Configure API Key**

   Edit `src/AICompanion.App/appsettings.json`:
   ```json
   {
     "Gemini": {
       "ApiKey": "your-gemini-api-key-here",
       "Model": "gemini-2.0-flash"
     },
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=AICompanion;..."
     }
   }
   ```

   Or set environment variable:
   ```bash
   set GEMINI_API_KEY=your-api-key
   ```

3. **Build**
   ```bash
   dotnet build
   ```

4. **Run Desktop App**
   ```bash
   dotnet run --project src/AICompanion.App
   ```

5. **Test the AI**
   - Send a message: "What tasks did I complete today?"
   - Expected: Specific answer with task statistics!

---

## ⚙️ Configuration

### Full Configuration Example

`src/AICompanion.App/appsettings.json`:

```json
{
  "Gemini": {
    "ApiKey": "AIza...",
    "Model": "gemini-2.0-flash"
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=AICompanion;Integrated Security=true"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "AICompanion.App.Services.GeminiService": "Debug"
    }
  }
}
```

### API Keys

**Google Gemini** (Recommended):
- **Free Tier**: 1,500 requests/day, 15 requests/minute
- **Cost**: ~$1-2/month for normal usage
- **Free Trial**: $300 credit for 90 days ([Setup guide](docs/google-cloud-free-trial-setup.md))
- **Get API Key**: https://aistudio.google.com/app/apikey

**Upgrade to Paid Tier** (Optional):
- Higher limits: 1,000 RPM, 10,000 RPD
- Cost: ~$1-2/month ([Setup guide](docs/gemini-paid-tier-setup.md))

---

## 📖 Documentation

### User Guides
- [Google Cloud Free Trial Setup](docs/google-cloud-free-trial-setup.md) - $300 free credit
- [Gemini Paid Tier Setup](docs/gemini-paid-tier-setup.md) - Upgrade guide
- [System Architecture](docs/system-architecture.md)
- [User Manual](docs/user-manual.md)

### Feature Documentation
- [Project-Aware AI Responses](docs/project-aware-ai-responses.md) - Task context integration
- [Dynamic Speech Bubble Timeout](docs/dynamic-speech-bubble-timeout.md) - Message-length-based timing
- [Scrollable Chat Bubble](docs/scrollable-chat-bubble.md) - Long message handling
- [Single Request Optimization](docs/single-request-optimization.md) - Zero wasted API calls
- [Performance Improvements](docs/performance-improvements-2025-12-25.md) - Optimization details

### Development Docs
- [AI Worker Management System](plans/2025-12-25-ai-worker-management-system-complete.md)
- [Code Standards](docs/code-standards.md)
- [Codebase Summary](docs/codebase-summary.md)

---

## 🧪 Testing

### Run Tests
```bash
dotnet test
```

### Test Scenarios

**1. Project-Aware AI**:
```
1. Complete a task
2. Ask: "What did I complete today?"
3. Expected: "You've completed 1 task today"
```

**2. Dynamic Speech Bubble**:
```
1. Send short message: "Hi"
2. Observe: Bubble disappears after ~3 seconds
3. Send long message: "Explain machine learning"
4. Observe: Bubble stays ~20-30 seconds
```

**3. Scroll Bar**:
```
1. Ask for detailed explanation (500+ chars)
2. Observe: Scroll bar appears
3. Use mouse wheel to scroll
```

**4. API Optimization**:
```
1. Send "Hi" (first time) → 1 API call
2. Send "Hi" (second time) → 0 API calls (cached)
3. Check logs: "Using cached response"
```

---

## 🎨 UI Features

### Main Window
- **iPhone-style design** with gradient backgrounds
- **Robot avatar** with mood indicators (happy, thinking, worried)
- **Speech bubble** with dynamic timeout and scroll support
- **TTS toggle** button (🔊/🔇)
- **Chat input** with Enter-to-send

### Task List
- **Color-coded priorities** (High: Red, Medium: Orange, Low: Green)
- **Category badges** (Work, Personal, Bug Fix, Feature)
- **Status display** (Pending, In Progress, Completed)
- **Overdue indicators** with count
- **Quick filters** by status and category

### AI Worker Grid
- **12 worker cards** with team colors
- **Skill badges** with proficiency levels
- **Energy bars** with auto-rest countdown
- **Leader badges** (⭐)
- **Task assignment** dropdown

---

## 📊 API Endpoints

### Chat
- `POST /api/chat/message` - Send message with history
- `POST /api/chat/ask` - Simple question

### Code Analysis
- `GET /api/code/read?path=...` - Read file
- `GET /api/code/glob?pattern=...` - Find files
- `POST /api/code/search` - Search content
- `GET /api/code/parse?path=...` - Parse file structure
- `GET /api/code/project?path=...` - Analyze project
- `POST /api/code/explain` - Get AI code explanation

### Memory
- `POST /api/memory/problem` - Record problem
- `POST /api/memory/solution` - Record solution
- `POST /api/memory/insight` - Record insight
- `GET /api/memory/search?query=...` - Search memory
- `GET /api/memory/summary/{date}` - Daily summary

### Tasks
- `GET /api/tasks` - Get all tasks
- `POST /api/tasks` - Create task
- `PUT /api/tasks/{id}` - Update task
- `DELETE /api/tasks/{id}` - Delete task
- `GET /api/tasks/statistics` - Get task statistics

---

## 💰 Cost & Usage

### Expected API Usage

**Light User** (100 messages/day):
```
Daily: $0.008
Monthly: $0.24
Annual: $2.88
```

**Normal User** (500 messages/day):
```
Daily: $0.04
Monthly: $1.20
Annual: $14.40
```

**With 50% caching**: ~$0.60/month

### Free Tier Limits

**Gemini Free Tier**:
- 1,500 requests/day
- 15 requests/minute
- 2M tokens/day
- Reset: Midnight UTC (7 AM Vietnam)

**Usage Monitor**: https://ai.dev/usage

### Cost Optimization

✅ **Single request per question** (no retries)
✅ **Response caching** for greetings (~50% reduction)
✅ **Message debouncing** (1s minimum)
✅ **Disabled AI auto-conversations** (was 1,166 calls on startup!)

**Result**: 50-100 API calls/day (93%+ buffer remaining)

---

## 🗺️ Development Roadmap

### Completed Phases ✅

- [x] **Phase A**: Core library and API backend
- [x] **Phase B**: Code analysis service
- [x] **Phase C**: Memory service foundation
- [x] **Phase D**: Project-aware AI with task context
- [x] **Phase E**: Dynamic UI with smart speech bubbles
- [x] **Phase F**: API optimization (single request, caching)
- [x] **Phase G**: Gemini integration with free tier

### Current Phase 🚧

- [ ] **Phase H**: AI-Powered Development Workflow
  - **Goal**: Transform AI workers from task managers into autonomous code contributors
  - **Timeline**: Q1 2026
  - **Features**:
    - AI workers execute coding tasks independently
    - Code generation with quality verification
    - Automated testing and bug fixing
    - Pull request creation and review
    - Performance optimization recommendations

### Future Phases 🚀

#### Phase I: AI Worker Code Execution (Q2 2026)
**Vision**: Each AI worker becomes a specialized developer capable of writing, testing, and deploying code.

**Worker-Specific Responsibilities**:

**Backend Team (Sonnet-based)**:
- **BE-DEV-01** (Leader ⭐): API architecture, microservices design
- **BE-DEV-02**: Database schema design, query optimization
- **BE-DEV-03**: Authentication/authorization implementation
- **BE-DEV-04**: Background jobs, message queues

**Full-Stack Team (Opus-based)**:
- **FS-DEV-01** (Leader ⭐): Full feature implementation (frontend + backend)
- **FS-DEV-02**: UI/UX implementation, responsive design
- **FS-DEV-03**: Data flow integration, state management
- **FS-DEV-04**: Performance optimization, bundle size

**Support Team (Haiku-based)**:
- **SUPPORT-01** (Leader ⭐): Test automation, CI/CD pipelines
- **SUPPORT-02**: Documentation generation, API docs
- **SUPPORT-03**: Bug investigation, root cause analysis
- **SUPPORT-04**: Code review, refactoring suggestions

**Implementation**:
```csharp
// Example: AI worker executes coding task
var task = new TaskItem
{
    Title = "Implement user registration API",
    Category = "Backend",
    AssignedWorkerId = "BE-DEV-03" // Auth specialist
};

// AI worker analyzes, codes, tests, and creates PR
var result = await _aiWorkerService.ExecuteTaskAsync(task);
// Returns: Code files, tests, PR URL, documentation
```

**Deliverables**:
- ✅ Code generation engine with language detection
- ✅ Automated test generation (unit + integration)
- ✅ Git integration (branch, commit, PR)
- ✅ Code quality checks (linting, security scans)
- ✅ Performance profiling and optimization

#### Phase J: AI Team Collaboration (Q3 2026)
**Vision**: AI workers collaborate on complex features with minimal human oversight.

**Collaboration Workflow**:
1. **User**: "Implement user authentication with OAuth and 2FA"
2. **FS-DEV-01** (Leader): Breaks down into subtasks:
   - Frontend: Login UI, OAuth buttons, 2FA modal
   - Backend: OAuth endpoints, 2FA logic, session management
   - Database: User table schema, token storage
   - Tests: E2E auth flow, security tests
3. **AI Workers Collaborate**:
   - **FS-DEV-02**: Builds React login components
   - **BE-DEV-03**: Implements OAuth2 + JWT auth
   - **BE-DEV-02**: Designs database schema with encryption
   - **SUPPORT-01**: Writes E2E test suite
   - **SUPPORT-02**: Generates API documentation
4. **Integration**:
   - Workers communicate via inter-AI messaging
   - Code reviews each other's work
   - Resolves conflicts automatically
   - Creates single PR with full implementation
5. **Human Review**: Final approval before merge

**AI Communication Protocol**:
```csharp
// Worker-to-worker communication
await _communicationService.SendMessageAsync(
    from: "FS-DEV-01",
    to: "BE-DEV-03",
    message: "Frontend needs OAuth callback endpoint at /auth/callback. Can you implement?",
    taskId: 123
);

// BE-DEV-03 responds with implementation plan
await _communicationService.RespondAsync(
    threadId: 456,
    message: "Implementing /auth/callback with Google/GitHub providers. ETA: 2 minutes.",
    attachments: ["api-spec.json"]
);
```

**Deliverables**:
- ✅ Task decomposition AI (breaks features into subtasks)
- ✅ Intelligent task routing (assigns to best worker)
- ✅ Code conflict resolution engine
- ✅ Automated code review with AI feedback
- ✅ Integration testing across worker outputs

#### Phase K: Autonomous Development Cycles (Q4 2026)
**Vision**: AI workers handle entire development sprints autonomously.

**Sprint Workflow**:
```
Week 1: Planning
- User defines feature requirements
- Team leader (FS-DEV-01) creates sprint plan
- Tasks distributed across workers
- Architecture designed collaboratively

Week 2-3: Implementation
- Workers code features in parallel
- Daily stand-ups via AI messaging
- Continuous integration and testing
- Performance monitoring

Week 4: Review & Deploy
- AI code review (quality, security, performance)
- Human approval checkpoint
- Automated deployment to staging
- Rollback capability if issues detected
```

**Autonomous Capabilities**:
- **Self-healing code**: Detects and fixes bugs in production
- **Performance auto-tuning**: Optimizes queries, caching, algorithms
- **Security patching**: Identifies and patches vulnerabilities
- **Refactoring suggestions**: Improves code quality over time
- **Documentation updates**: Keeps docs in sync with code changes

**Metrics & Monitoring**:
```
AI Development Dashboard:
- Tasks completed: 47/50 this sprint
- Code quality score: 94/100
- Test coverage: 87%
- Security vulnerabilities: 0 critical, 2 low
- Performance: 15% faster than baseline
- Worker efficiency: BE-DEV-03 (98%), FS-DEV-02 (96%)...
```

**Deliverables**:
- ✅ Sprint planning AI (breaks epics into sprints)
- ✅ Self-healing production monitoring
- ✅ Automated rollback on failure detection
- ✅ AI-powered performance profiling
- ✅ Security vulnerability scanning + patching

#### Phase L: Cross-Platform & IDE Integration (Q1 2027)
- MAUI Mobile app (iOS, Android)
- Blazor Web app (cross-platform)
- VS Code extension (inline AI assistance)
- JetBrains plugin (Rider, IntelliJ)
- GitHub Copilot-style code completion
- Real-time AI pair programming

#### Phase M: Advanced AI Reasoning (Q2 2027)
- Claude Opus 4 integration for complex reasoning
- Multi-model ensemble (Gemini + Claude + GPT)
- Reinforcement learning from code reviews
- Custom fine-tuned models for specific domains
- AI-to-AI knowledge transfer
- Continuous learning from production metrics

---

## 🎯 AI Worker Specializations (Future)

### Backend Development Team

| Worker | Role | Coding Specialties | Example Tasks |
|--------|------|-------------------|---------------|
| **BE-DEV-01** ⭐ | API Architect | REST/GraphQL APIs, Microservices, Event-driven | Design payment processing API, implement pub/sub messaging |
| **BE-DEV-02** | Database Expert | SQL optimization, schema design, migrations | Optimize slow queries, design multi-tenant DB schema |
| **BE-DEV-03** | Security Specialist | OAuth2, JWT, encryption, RBAC | Implement SSO with SAML, add API rate limiting |
| **BE-DEV-04** | DevOps Engineer | CI/CD, Docker, Kubernetes, monitoring | Set up GitHub Actions, configure auto-scaling |

### Full-Stack Development Team

| Worker | Role | Coding Specialties | Example Tasks |
|--------|------|-------------------|---------------|
| **FS-DEV-01** ⭐ | Feature Lead | React, Node.js, full-stack patterns | Build entire user profile feature (UI + API + DB) |
| **FS-DEV-02** | UI/UX Developer | React, Vue, responsive design, animations | Create admin dashboard with real-time charts |
| **FS-DEV-03** | Integration Specialist | API integration, state management, data flow | Connect payment gateway, implement Redux store |
| **FS-DEV-04** | Performance Engineer | Bundle optimization, lazy loading, caching | Reduce bundle size by 40%, implement service worker |

### Support & Quality Team

| Worker | Role | Coding Specialties | Example Tasks |
|--------|------|-------------------|---------------|
| **SUPPORT-01** ⭐ | QA Lead | Jest, Playwright, CI/CD, test automation | Create E2E test suite for checkout flow |
| **SUPPORT-02** | Documentation | OpenAPI, JSDoc, markdown, diagrams | Generate API docs from code comments |
| **SUPPORT-03** | Bug Hunter | Debugging, profiling, root cause analysis | Fix memory leak in WebSocket handler |
| **SUPPORT-04** | Code Reviewer | Static analysis, refactoring, best practices | Review PR for security issues, suggest improvements |

---

## 💡 Development Workflow Examples

### Example 1: User Requests New Feature

**User**: "I need a real-time chat feature with typing indicators and file uploads"

**AI Workflow**:

1. **FS-DEV-01** (Leader) analyzes requirement:
   ```
   Feature: Real-time chat
   Complexity: High
   Estimated time: 4 hours
   Required workers: 4 (Backend, Frontend, Testing, Docs)
   ```

2. **Task Decomposition**:
   - **Backend**: WebSocket server, message persistence, file storage (BE-DEV-01)
   - **Frontend**: Chat UI, typing indicators, file upload widget (FS-DEV-02)
   - **Database**: Message schema, file metadata table (BE-DEV-02)
   - **Tests**: Real-time message flow, file upload limits (SUPPORT-01)
   - **Docs**: API endpoints, WebSocket events (SUPPORT-02)

3. **Parallel Execution** (all workers code simultaneously):
   - BE-DEV-01: `ChatHub.cs` (SignalR hub with typing events)
   - FS-DEV-02: `ChatWindow.tsx` (React component with file drag-drop)
   - BE-DEV-02: `ALTER TABLE Messages...` (DB migration)
   - SUPPORT-01: `chat.spec.ts` (E2E tests with Playwright)
   - SUPPORT-02: `CHAT_API.md` (WebSocket documentation)

4. **Integration**:
   - Workers commit to feature branch: `feature/real-time-chat`
   - SUPPORT-04 reviews all code for quality/security
   - Automated tests run (unit, integration, E2E)
   - FS-DEV-01 creates PR with summary

5. **Human Approval**:
   - User reviews PR, approves
   - AI deploys to staging
   - Monitors performance for 24h
   - Auto-deploys to production if metrics pass

**Result**: Complete real-time chat feature delivered in 4 hours with full tests and documentation.

### Example 2: Bug Report

**User**: "Users are getting 500 errors when uploading files larger than 5MB"

**AI Workflow**:

1. **SUPPORT-03** (Bug Hunter) investigates:
   - Analyzes error logs
   - Identifies root cause: Missing file size validation
   - Checks related code: `FileUploadController.cs`

2. **Fix Plan**:
   - Add file size validation (max 10MB)
   - Update client-side to show error before upload
   - Add tests for edge cases
   - Update documentation with limits

3. **Execution**:
   - SUPPORT-03: Fixes backend validation
   - FS-DEV-02: Adds client-side file size check
   - SUPPORT-01: Adds regression tests
   - SUPPORT-02: Updates API docs with file limits

4. **Verification**:
   - Automated tests pass
   - Manual verification by SUPPORT-03
   - Creates hotfix PR
   - Deploys to production after approval

**Result**: Bug fixed in 30 minutes with regression tests to prevent recurrence.

### Example 3: Performance Optimization

**User**: "The dashboard is loading slowly (3+ seconds)"

**AI Workflow**:

1. **FS-DEV-04** (Performance Engineer) profiles:
   - Identifies N+1 query problem
   - Detects large bundle size (2.5MB)
   - Finds unnecessary re-renders

2. **Optimization Plan**:
   - Database: Add eager loading (BE-DEV-02)
   - Backend: Implement caching layer (BE-DEV-01)
   - Frontend: Code splitting, lazy loading (FS-DEV-04)
   - Frontend: Memoize expensive components (FS-DEV-02)

3. **Implementation**:
   - BE-DEV-02: `Include()` for related entities
   - BE-DEV-01: Redis caching for dashboard data
   - FS-DEV-04: Dynamic imports, lazy routes
   - FS-DEV-02: `React.memo()` on Dashboard widgets

4. **Results**:
   - Load time: 3.2s → 0.8s (75% faster)
   - Bundle size: 2.5MB → 1.2MB (52% smaller)
   - Database queries: 47 → 3 (94% reduction)
   - Renders: 12 → 2 (83% fewer)

**Result**: Dashboard performance improved by 75% in 2 hours.

---

## 🛠️ Technology Stack

**Frontend**:
- WPF (.NET 8)
- XAML with modern design
- Text-to-Speech (Windows.Media.SpeechSynthesis)

**Backend**:
- ASP.NET Core 8
- Entity Framework Core
- SignalR for real-time communication

**AI**:
- Google Gemini API (Gemini 2.0 Flash)
- Dynamic system prompts with task context
- Response caching and optimization

**Database**:
- SQL Server / PostgreSQL
- Entity Framework Code-First migrations

---

## 🤝 Contributing

Contributions are welcome! Please read the [Code Standards](docs/code-standards.md) before submitting PRs.

### Development Setup
1. Clone repo
2. Install .NET 8 SDK
3. Set up SQL Server
4. Get Gemini API key
5. Configure `appsettings.json`
6. Run `dotnet build`
7. Run `dotnet test`

---

## 📝 License

MIT License - see [LICENSE](LICENSE) file for details

---

## 🙏 Acknowledgments

- **Google Gemini** for cost-effective, powerful AI
- **Anthropic Claude** for inspiration and API design
- **.NET Community** for excellent frameworks and tools

---

## 📞 Support

- **Issues**: https://github.com/yourusername/AICompanion/issues
- **Discussions**: https://github.com/yourusername/AICompanion/discussions
- **Documentation**: See `docs/` folder

---

**Made with ❤️ by the AICompanion team**
