# AICompanion Documentation Index

**Version:** 2.0 | **Last Updated:** 2025-12-19

Welcome to the AICompanion documentation. This index helps you find the right manual for your needs.

---

## Quick Navigation

| I want to... | Read this manual |
|--------------|------------------|
| Use the desktop app | [Desktop App Manual](manual-desktop-app.md) |
| Chat with AI via API | [Chat API Manual](manual-chat-api.md) |
| Analyze code | [Code Analysis Manual](manual-code-analysis.md) |
| Store problems/solutions | [Memory System Manual](manual-memory-system.md) |
| Use real-time streaming | [SignalR Manual](manual-realtime-signalr.md) |
| Set up Zalo messaging | [Zalo Integration Manual](manual-zalo-integration.md) |
| Get started quickly | [User Manual](user-manual.md) |

---

## Documentation Overview

### Core Manuals

#### [Desktop App Manual](manual-desktop-app.md)
The WPF desktop application for Windows.

**Topics covered:**
- Main interface walkthrough
- Chat with AI (text & voice)
- Task management
- Robot companion features
- Settings configuration
- System tray operation
- Keyboard shortcuts
- Q&A fallback system

**Best for:** End users who want to use the desktop application.

---

#### [Chat API Manual](manual-chat-api.md)
REST API for AI-powered conversations.

**Topics covered:**
- Quick start guide
- `/api/chat/ask` - Simple Q&A
- `/api/chat/message` - Conversation with history
- System prompts for customization
- Error handling
- PowerShell helper functions
- Token usage optimization

**Best for:** Developers integrating chat into their applications.

---

#### [Code Analysis Manual](manual-code-analysis.md)
API for reading, searching, and parsing codebases.

**Topics covered:**
- File reading (`/api/code/read`)
- Glob patterns (`/api/code/glob`)
- Content search (`/api/code/search`)
- Code parsing (`/api/code/parse`)
- Project analysis (`/api/code/project`)
- Symbol search (`/api/code/symbols`)
- Context building for AI
- Code explanation

**Best for:** Developers building code analysis tools or IDE integrations.

---

#### [Memory System Manual](manual-memory-system.md)
API for storing and retrieving knowledge.

**Topics covered:**
- Recording problems
- Recording solutions
- Recording insights
- Searching memory
- Getting context for tasks
- Daily summaries
- Workflow examples
- Best practices

**Best for:** Users who want AI to learn from their experiences.

---

#### [SignalR Manual](manual-realtime-signalr.md)
Real-time streaming communication.

**Topics covered:**
- ChatHub reference
- CodeHub reference
- JavaScript client setup
- C# client setup
- Connection management
- Event handling
- Complete HTML example
- CORS configuration

**Best for:** Developers building real-time chat interfaces.

---

#### [Zalo Integration Manual](manual-zalo-integration.md)
Two-way messaging via Zalo Official Account.

**Topics covered:**
- Zalo OA setup
- Webhook configuration
- Token management
- Message flow
- Proactive messaging
- Event handling
- Security best practices
- Production deployment

**Best for:** Users wanting to chat with AI via Zalo mobile app.

---

### Reference Documents

#### [User Manual](user-manual.md)
Comprehensive overview of all features.

**Topics covered:**
- System requirements
- Installation guide
- Configuration
- All features overview
- Troubleshooting
- FAQ

**Best for:** New users getting started with AICompanion.

---

#### [API Features Guide](user-guide-api-features.md)
Practical guide with examples.

**Topics covered:**
- Starting the API
- Testing endpoints
- Code examples
- Integration tips

**Best for:** Quick reference for API usage.

---

## Feature Matrix

| Feature | Desktop | REST API | SignalR | Zalo |
|---------|---------|----------|---------|------|
| Chat with AI | Yes | Yes | Yes | Yes |
| Stream responses | - | - | Yes | - |
| Task management | Yes | - | - | Yes |
| Code analysis | - | Yes | Yes | - |
| Memory system | - | Yes | - | - |
| Voice input | Yes | - | - | - |
| Text-to-speech | Yes | - | - | - |
| Proactive messages | Yes | - | - | Yes |

---

## Getting Started Paths

### Path 1: Desktop User

1. Read [User Manual](user-manual.md) for installation
2. Read [Desktop App Manual](manual-desktop-app.md) for usage
3. Optionally set up [Zalo Integration](manual-zalo-integration.md)

### Path 2: API Developer

1. Read [User Manual](user-manual.md) for setup
2. Choose your API:
   - [Chat API](manual-chat-api.md) for conversations
   - [Code Analysis](manual-code-analysis.md) for codebase tools
   - [Memory System](manual-memory-system.md) for knowledge storage
3. For real-time, add [SignalR](manual-realtime-signalr.md)

### Path 3: Full Integration

1. Read all manuals in order
2. Start with desktop app
3. Add API integrations
4. Configure Zalo for mobile access

---

## API Endpoint Summary

### Chat API
| Endpoint | Method | Purpose |
|----------|--------|---------|
| `/api/chat/ask` | POST | Simple Q&A |
| `/api/chat/message` | POST | Chat with history |

### Code Analysis API
| Endpoint | Method | Purpose |
|----------|--------|---------|
| `/api/code/read` | GET | Read file |
| `/api/code/glob` | GET | Find files |
| `/api/code/search` | POST | Search content |
| `/api/code/parse` | GET | Parse file structure |
| `/api/code/project` | GET | Analyze project |
| `/api/code/symbols` | GET | Find symbols |
| `/api/code/context` | POST | Build AI context |
| `/api/code/explain` | POST | Explain code |

### Memory API
| Endpoint | Method | Purpose |
|----------|--------|---------|
| `/api/memory/problem` | POST | Record problem |
| `/api/memory/solution` | POST | Record solution |
| `/api/memory/insight` | POST | Record insight |
| `/api/memory/search` | GET | Search memory |
| `/api/memory/context` | GET | Get task context |
| `/api/memory/summary/{date}` | GET | Daily summary |
| `/api/memory/insights` | GET | Recent insights |
| `/api/memory/{id}` | GET | Get by ID |

### SignalR Hubs
| Hub | URL | Purpose |
|-----|-----|---------|
| ChatHub | `/hubs/chat` | Real-time chat |
| CodeHub | `/hubs/code` | Real-time code analysis |

### Webhook
| Endpoint | Method | Purpose |
|----------|--------|---------|
| `/webhook/zalo` | POST | Zalo events |
| `/health` | GET | Health check |

---

## Troubleshooting Quick Reference

| Issue | Likely Cause | Manual |
|-------|--------------|--------|
| App won't start | .NET runtime missing | [Desktop](manual-desktop-app.md#troubleshooting) |
| No AI response | API key invalid | [Chat API](manual-chat-api.md#error-handling) |
| API returns 500 | Server error | [User Manual](user-manual.md#troubleshooting) |
| SignalR won't connect | CORS issue | [SignalR](manual-realtime-signalr.md#cors-configuration) |
| Zalo not receiving | Webhook URL wrong | [Zalo](manual-zalo-integration.md#troubleshooting) |
| Voice not working | Permissions | [Desktop](manual-desktop-app.md#troubleshooting) |
| Memory not saving | In-memory storage | [Memory](manual-memory-system.md#data-persistence) |

---

## Configuration Files

| File | Purpose | Manual |
|------|---------|--------|
| `src/AICompanion.App/appsettings.json` | Desktop app config | [Desktop](manual-desktop-app.md#configuration-file) |
| `src/AICompanion.API/appsettings.json` | API config | [User Manual](user-manual.md#configuration) |
| `src/AICompanion.Webhook/appsettings.json` | Webhook config | [Zalo](manual-zalo-integration.md#configuration-reference) |

---

## Helper Scripts

| Script | Purpose |
|--------|---------|
| `scripts/start-api.ps1` | Start API server |
| `scripts/test-api-features.ps1` | Test API endpoints |

---

## Version History

| Version | Date | Changes |
|---------|------|---------|
| 2.0 | 2025-12-19 | Added API, code analysis, memory system, SignalR |
| 1.0 | 2025-12-01 | Initial release with desktop app and Zalo |

---

## Feedback

Found an issue or have a suggestion? Report it at the project repository.

When reporting issues:
- Specify which manual
- Include log files if applicable
- Describe expected vs actual behavior
