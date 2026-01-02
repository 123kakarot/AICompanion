# AICompanion User Manual

**Version:** 2.0 | **Last Updated:** 2025-12-19

## Table of Contents

1. [Introduction](#introduction)
2. [System Requirements](#system-requirements)
3. [Installation](#installation)
4. [Configuration](#configuration)
5. [Getting Started](#getting-started)
6. [Features](#features)
7. [API Features (NEW)](#api-features)
8. [Zalo Integration](#zalo-integration)
9. [Troubleshooting](#troubleshooting)
10. [FAQ](#faq)

---

## Introduction

AICompanion is an intelligent desktop work companion that acts as a "living entity" to help manage your tasks across locations. It features:

- **Two-way Zalo OA messaging** - Chat with your companion via Zalo
- **Claude AI integration** - Powered by Anthropic's Claude for intelligent responses
- **Proactive notifications** - Daily check-ins and smart reminders
- **Schedule-aware behavior** - Respects wake/rest times and quiet hours
- **System tray operation** - Runs quietly in background

---

## System Requirements

### Minimum Requirements

| Component | Requirement |
|-----------|-------------|
| OS | Windows 10 (build 17763+) or Windows 11 |
| Runtime | .NET 8.0 Runtime |
| RAM | 4 GB (200 MB app usage) |
| Disk | 100 MB free space |
| Network | Internet connection (for AI & Zalo) |

### External Services Required

| Service | Purpose | Required |
|---------|---------|----------|
| PostgreSQL 14+ | Data storage | Yes |
| Claude API (Anthropic) | AI responses | Yes |
| Zalo OA Account | Messaging | Optional |

---

## Installation

### Step 1: Install Prerequisites

1. **Install .NET 8.0 Runtime**
   - Download from: https://dotnet.microsoft.com/download/dotnet/8.0
   - Choose "Download .NET Runtime" (not SDK unless developing)

2. **Install PostgreSQL**
   - Download from: https://www.postgresql.org/download/windows/
   - Remember your password during installation
   - Default port: 5432

### Step 2: Create Database

Open pgAdmin or psql and run:

```sql
CREATE DATABASE aicompanion;
```

### Step 3: Build/Run Application

From source:
```bash
cd src/AICompanion.App
dotnet run
```

Or use the published executable:
```bash
AICompanion.App.exe
```

---

## Configuration

### Configuration File Location

```
src/AICompanion.App/appsettings.json
src/AICompanion.Webhook/appsettings.json
```

### Required Settings

#### Database Connection

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=aicompanion;Username=postgres;Password=YOUR_PASSWORD"
  }
}
```

| Parameter | Description |
|-----------|-------------|
| Host | PostgreSQL server (localhost or IP) |
| Database | Database name (aicompanion) |
| Username | PostgreSQL user |
| Password | User password |

#### Claude API

```json
{
  "Claude": {
    "ApiKey": "sk-ant-api03-...",
    "Model": "claude-sonnet-4-20250514",
    "MaxTokens": 1024
  }
}
```

Get your API key from: https://console.anthropic.com/

| Parameter | Description |
|-----------|-------------|
| ApiKey | Your Anthropic API key |
| Model | Claude model to use |
| MaxTokens | Max response length |

#### Companion Settings

```json
{
  "Companion": {
    "Name": "AICompanion",
    "DefaultWakeTime": "08:00",
    "DefaultRestTime": "22:00",
    "QuietStart": "22:00",
    "QuietEnd": "07:00",
    "AntiSpamMinutes": 5
  }
}
```

| Parameter | Description |
|-----------|-------------|
| Name | Your companion's display name |
| DefaultWakeTime | When companion becomes active (HH:mm) |
| DefaultRestTime | When companion goes to rest (HH:mm) |
| QuietStart | Start of quiet hours (no notifications) |
| QuietEnd | End of quiet hours |
| AntiSpamMinutes | Minimum minutes between messages to same user |

---

## Getting Started

### First Launch

1. **Start the application** - Double-click `AICompanion.App.exe`
2. **Database migration** - Runs automatically on first start
3. **Main window appears** - Shows status and task list

### Understanding the Interface

```
┌─────────────────────────────────────┐
│  AICompanion                        │
│  Status: Awake  |  5 pending  |     │
├─────────────────────────────────────┤
│  Tasks                    [Refresh] │
│  ┌─────────────────────────────────┐│
│  │ ▌ Task Title                   ││
│  │   Category  |  Due: Tomorrow   ││
│  └─────────────────────────────────┘│
│  ┌─────────────────────────────────┐│
│  │ ▌ Another Task                 ││
│  │   Work  |  Due: Dec 20         ││
│  └─────────────────────────────────┘│
├─────────────────────────────────────┤
│  [Complete] [Delete] [Settings]     │
├─────────────────────────────────────┤
│  Ready                              │
└─────────────────────────────────────┘
```

### Status Indicators

| Color | Status | Meaning |
|-------|--------|---------|
| Green | Awake | Active, will respond to messages |
| Gray | Resting | Outside work hours, limited activity |
| Blue | Busy | Processing a request |

### Task Priority Colors

| Color | Priority |
|-------|----------|
| Red | High |
| Yellow | Medium |
| Blue | Low |

---

## Features

### Task Management

#### Creating Tasks (via Zalo)

Send a message to your companion:
```
"Remind me to submit the report by Friday"
"Add task: Review PR #123, high priority"
"I need to call John tomorrow at 3pm"
```

The AI extracts task details automatically.

#### Viewing Tasks

- Main window shows pending tasks
- Check "Show Completed" to see finished tasks
- Tasks sorted by deadline

#### Completing Tasks

1. Select task in list
2. Click **[Complete]** button

#### Deleting Tasks

1. Select task in list
2. Click **[Delete]** button

### System Tray

When you close the main window, AICompanion minimizes to system tray.

**Tray Icon Actions:**
- Double-click → Show main window
- Right-click → Context menu

**Context Menu:**
- Show - Open main window
- Status - Current companion status
- Pending - Number of pending tasks
- Exit - Close application completely

### AI Companion Brain

Your companion can:

1. **Process messages** - Understand and respond to your requests
2. **Extract tasks** - Create tasks from natural language
3. **Daily check-ins** - Proactive morning summaries
4. **Smart reminders** - Contextual deadline notifications
5. **Generate summaries** - Daily task completion reports

### Schedules

#### Wake/Rest Schedule

Companion follows work hours:
- **Wake time** (default 08:00) - Becomes active
- **Rest time** (default 22:00) - Goes to sleep

During rest, companion:
- Won't send proactive messages
- Still records incoming messages
- Processes them when awake

#### Quiet Hours

During quiet hours (default 22:00-07:00):
- No notifications sent
- No sounds
- Messages queued for morning

---

## API Features

AICompanion now includes a powerful REST/SignalR API for programming support. This enables:
- **Chat with AI** - Get programming help and code explanations
- **Code Analysis** - Read, search, and analyze your codebase
- **Memory System** - Record problems, solutions, and insights
- **Real-time Streaming** - Get AI responses in real-time via SignalR

### Starting the API Server

```bash
# From project root
dotnet run --project src/AICompanion.API

# Or use the helper script
.\scripts\start-api.ps1
```

The API starts at: http://localhost:5000

### Quick Test

```bash
# Run the test script
.\scripts\test-api-features.ps1

# Or open Swagger UI
http://localhost:5000/swagger
```

### Key API Endpoints

| Feature | Endpoint | Method | Description |
|---------|----------|--------|-------------|
| Ask Question | `/api/chat/ask` | POST | Simple Q&A |
| Chat | `/api/chat/message` | POST | Chat with history |
| Read File | `/api/code/read` | GET | Read file content |
| Search Files | `/api/code/glob` | GET | Find files by pattern |
| Search Code | `/api/code/search` | POST | Search file contents |
| Explain Code | `/api/code/explain` | POST | AI code explanation |
| Record Problem | `/api/memory/problem` | POST | Save a problem |
| Record Solution | `/api/memory/solution` | POST | Save a solution |
| Search Memory | `/api/memory/search` | GET | Find past solutions |

### Example: Ask a Programming Question

```bash
curl -X POST http://localhost:5000/api/chat/ask \
  -H "Content-Type: application/json" \
  -d '{"question": "How do I implement async/await in C#?"}'
```

### Example: Search Your Codebase

```bash
curl -X POST http://localhost:5000/api/code/search \
  -H "Content-Type: application/json" \
  -d '{
    "pattern": "public class.*Service",
    "filePattern": "**/*.cs",
    "useRegex": true
  }'
```

### Example: Record a Problem and Solution

```bash
# Record the problem
curl -X POST http://localhost:5000/api/memory/problem \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Database timeout under load",
    "description": "Connection times out after 30 seconds"
  }'

# Record the solution
curl -X POST http://localhost:5000/api/memory/solution \
  -H "Content-Type: application/json" \
  -d '{
    "problemId": "returned-id-from-above",
    "solution": "Increased connection pool size and added retry logic"
  }'
```

### Real-time Chat with SignalR

```javascript
// JavaScript client
const connection = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:5000/hubs/chat")
    .build();

connection.on("ResponseChunk", chunk => console.log(chunk));
await connection.start();
await connection.invoke("SendMessage", "Explain dependency injection");
```

**For complete API documentation, see:** `docs/user-guide-api-features.md`

---

## Zalo Integration

### Setup Requirements

1. **Zalo OA Account** - Register at https://oa.zalo.me
2. **Webhook URL** - Public URL for Zalo to reach your webhook

### Configuration

Add to `appsettings.json`:

```json
{
  "Zalo": {
    "AppId": "YOUR_APP_ID",
    "OASecretKey": "YOUR_SECRET_KEY",
    "RefreshToken": "YOUR_REFRESH_TOKEN"
  }
}
```

### Running the Webhook Service

```bash
cd src/AICompanion.Webhook
dotnet run
```

Default URL: `http://localhost:5000/webhook/zalo`

### Exposing to Internet (Development)

Use ngrok for local testing:

```bash
ngrok http 5000
```

Copy the HTTPS URL (e.g., `https://abc123.ngrok.io`) and configure in Zalo Developer Console.

### Webhook Events Supported

| Event | Description |
|-------|-------------|
| user_send_text | User sends text message |
| follow | User follows your OA |
| unfollow | User unfollows your OA |

### Message Flow

```
User (Zalo) → Zalo Server → Your Webhook → AI Brain → Response → User
```

1. User sends message via Zalo
2. Zalo forwards to your webhook
3. Webhook validates signature
4. Message queued for processing
5. AI brain generates response
6. Response sent back via Zalo API

---

## Troubleshooting

### Application Won't Start

**Symptom:** Error on startup

**Solutions:**
1. Check .NET 8.0 runtime installed
2. Verify PostgreSQL running
3. Check connection string in appsettings.json
4. Review logs in `logs/` folder

### Database Connection Failed

**Symptom:** "Could not connect to database"

**Solutions:**
1. Verify PostgreSQL service running
2. Check credentials in connection string
3. Ensure database `aicompanion` exists
4. Check firewall allows port 5432

### Claude API Errors

**Symptom:** AI responses not working

**Solutions:**
1. Verify API key in appsettings.json
2. Check API key has sufficient credits
3. Ensure internet connectivity
4. Review rate limits on Anthropic console

### Zalo Webhook Not Receiving Messages

**Symptom:** Messages not arriving

**Solutions:**
1. Verify webhook URL registered in Zalo console
2. Check ngrok tunnel running (if local)
3. Verify OASecretKey matches Zalo settings
4. Check webhook service logs

### Tasks Not Saving

**Symptom:** Created tasks disappear

**Solutions:**
1. Check database connection
2. Verify migrations ran successfully
3. Review logs for database errors

### High Memory Usage

**Symptom:** App using excessive memory

**Solutions:**
1. Restart application
2. Clear old log files
3. Check for orphaned background tasks

---

## FAQ

### Q: Can I use a different AI model?

A: Yes, change the `Claude.Model` setting. Supported models:
- `claude-sonnet-4-20250514` (default)
- `claude-3-5-sonnet-20241022`
- `claude-3-opus-20240229`

### Q: How do I change the companion's personality?

A: Edit `src/AICompanion.App/Services/PromptTemplates.cs` and modify the `CompanionPersonality` constant.

### Q: Can multiple users share one companion?

A: Current MVP is single-user. Multi-user support planned for future versions.

### Q: Where are logs stored?

A: Logs are in the `logs/` directory:
- `aicompanion-YYYYMMDD.log` (app logs)
- `webhook-YYYYMMDD.log` (webhook logs)

Logs rotate daily, 7-day retention.

### Q: How do I backup my data?

A: Backup the PostgreSQL database:
```bash
pg_dump -U postgres aicompanion > backup.sql
```

### Q: Can I run without Zalo?

A: Yes, the WPF application works standalone. Zalo integration is optional for two-way messaging.

### Q: How do I update the application?

A:
1. Stop the running application
2. Replace files with new version
3. Run database migrations if needed
4. Restart application

### Q: What ports does AICompanion use?

| Service | Default Port |
|---------|--------------|
| Webhook API | 5000 |
| PostgreSQL | 5432 |

---

## Support

- **Issues:** Report at project repository
- **Logs:** Include `logs/` content when reporting issues
- **Config:** Never share API keys in issues

---

## Appendix: Keyboard Shortcuts

| Shortcut | Action |
|----------|--------|
| F5 | Refresh task list |
| Ctrl+Q | Exit application |
| Esc | Close current dialog |

---

## Appendix: Task Categories

| Category | Description |
|----------|-------------|
| General | Default category |
| Work | Work-related tasks |
| Personal | Personal errands |
| Urgent | Time-sensitive items |

---

## Appendix: API Endpoints (Webhook)

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | / | Health check |
| GET | /health | Detailed health status |
| POST | /webhook/zalo | Zalo webhook receiver |
