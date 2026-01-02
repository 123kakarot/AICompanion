# AICompanion Quick Start Guide

## First-Time Setup

### Prerequisites

- Windows 10/11
- .NET 8.0 SDK
- SQL Server (LocalDB or Express)
- Visual Studio 2022 or VS Code

---

## Running the Application

### Option 1: From Command Line

```bash
# Navigate to project directory
cd C:\Users\Admin\source\PJ_2025\AICompanion

# Run the application
dotnet run --project src/AICompanion.App/AICompanion.App.csproj
```

### Option 2: From Visual Studio

1. Open `AICompanion.sln`
2. Set `AICompanion.App` as startup project
3. Press F5 or click **Run**

---

## First Launch - What Happens

When you launch AICompanion for the first time:

1. **✅ Database Creation** - SQLite/SQL Server database is automatically created
2. **✅ AI Workers Seeded** - 12 AI workers are added to the database
3. **✅ Sample Tasks Seeded** - 6 sample tasks are created for demonstration
4. **✅ Q&A Data Seeded** - Conversational AI responses are loaded

### Expected Startup Logs

Check `logs/aicompanion-[date].log` for:

```
[INF] AICompanion starting up
[INF] Seeding Q&A training data...
[INF] Seeded 102 Q&A responses
[INF] Seeding AI Worker data...
[INF] Seeded 12 AI Workers
[INF] Seeding sample Task data...
[INF] Seeded 6 sample tasks
```

---

## What You Should See

### Main Window

The main window displays:

- **🤖 Robot Character** - Visual status indicator
- **Status Card** - Current companion state (Awake/Resting/Busy)
- **Task Count** - Pending and overdue tasks
- **Chat Bubble** - AI responses with TTS support
- **Task List** - Your tasks with categories and deadlines
- **Edge Button** (right side) - Access to AI assistants

### Verifying Data Was Loaded

#### Check Tasks

You should see **6 sample tasks** in the task list:

1. ✅ "Review API authentication implementation" - High priority, assigned to Atlas
2. ✅ "Optimize database queries for user dashboard" - Normal priority, assigned to Nova
3. ✅ "Implement dark mode for main window" - In Progress, assigned to Pixel
4. ✅ "Write unit tests for task service" - High priority, unassigned
5. ✅ "Update API documentation" - Low priority, unassigned
6. ✅ "Fix memory leak in background service" - Critical priority, OVERDUE

#### Check AI Workers

To see the 12 AI workers:

1. **Click the pulsing edge button** (purple/blue bar on right)
2. **Select "AI Worker Grid"** from the AI Assistants panel
3. You should see all 12 workers:
   - **Atlas (Team Leader)** - Development
   - **Nova** - Backend Developer
   - **Spark** - Database Specialist
   - **Pixel** - UI/UX Designer
   - **Canvas** - UI Specialist
   - **Validator** - QA Tester
   - **Inspector** - QA Specialist
   - **Deploy** - DevOps Engineer
   - **Scribe** - Documentation Writer
   - **Flex** - Full Stack Developer
   - **Swift** - Quick Task Specialist
   - **Titan** - Complex Problem Solver (Resting)

---

## Common Issues & Solutions

### Issue: "No tasks showing"

**Cause**: Database seeding failed

**Solution**:
```bash
# Check logs
cat logs/aicompanion-*.log | grep "Seeding"

# If no seeding logs, delete database and restart
Remove-Item aicompanion.db -Force
dotnet run --project src/AICompanion.App/AICompanion.App.csproj
```

### Issue: "AI Workers not showing"

**Cause**: Worker Grid window not implemented yet OR database connection issue

**Solution**:
1. Check `appsettings.json` for correct connection string
2. Verify SQL Server is running
3. Check logs for database errors
4. **Note**: Worker Management UI is implemented but not fully integrated into MainWindow yet

### Issue: "Database connection errors"

**Cause**: SQL Server not accessible

**Solution**:
```json
// In appsettings.json, update connection string:
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=aicompanion;Trusted_Connection=True;"
  }
}
```

### Issue: "Build succeeded but data not seeding"

**Cause**: App.xaml.cs might have exception during seeding

**Solution**:
1. Check logs at `logs/aicompanion-[date].log`
2. Look for warnings: "Failed to seed database"
3. Run with debugger to see exact exception

---

## Interacting with the AI

### Chat Examples

Try these commands in the chat input:

```
✅ "Hello" - Get greeting
✅ "How many tasks do I have?" - Get task count
✅ "What should I do today?" - Get recommendations
✅ "Show me overdue tasks" - See overdue items
✅ "I'm feeling lazy" - Get motivation
✅ "What time is it?" - Get current time
```

The AI supports **both English and Vietnamese**:

```
✅ "Chào buổi sáng" - Morning greeting (Vietnamese)
✅ "Có bao nhiêu việc?" - Task count (Vietnamese)
✅ "Tôi nên làm gì?" - What to do (Vietnamese)
```

### Text-to-Speech (TTS)

- **🔊 Speaker Icon** - Toggle TTS on/off
- AI responses are spoken aloud when TTS is enabled
- Uses Gemini API for natural voice synthesis

---

## Next Steps

### 1. Add Your Own Tasks

From the main window:
- Type task description in chat
- AI will create task for you
- Or use task list panel directly

### 2. Assign Tasks to Workers

- Select a task from the list
- Click "Assign to Worker"
- Choose from available AI workers

### 3. Monitor Worker Status

- Open AI Worker Grid
- See real-time status updates
- View energy levels and task completion rates

### 4. Execute Code Autonomously

The system includes a **6-stage autonomous code execution pipeline**:

1. 📊 Analyze task requirements
2. ⚙️ Generate implementation code
3. 🧪 Generate unit/integration tests
4. ✔️ Validate code and run tests
5. 📦 Stage and commit to Git
6. 📝 Create pull request

*(This feature is fully implemented but UI integration pending)*

---

## Configuration

### API Keys

Update `appsettings.json` with your API keys:

```json
{
  "Gemini": {
    "ApiKey": "YOUR_GEMINI_API_KEY",
    "Model": "gemini-2.0-flash"
  },
  "Claude": {
    "ApiKey": "YOUR_CLAUDE_API_KEY"
  }
}
```

### Database

Default uses SQL Server Express. To change:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "YOUR_CONNECTION_STRING"
  }
}
```

---

## Viewing the Database

### Using SQL Server Management Studio (SSMS)

```sql
-- Connect to: DESKTOP-VA9S9IU\SQLEXPRESS
-- Database: aicompanion

-- View AI Workers
SELECT * FROM AiWorkers;

-- View Tasks
SELECT * FROM Tasks;

-- View Q&A Responses
SELECT * FROM QaResponses;
```

### Using DB Browser (for SQLite)

If using SQLite:
```bash
# Install DB Browser for SQLite
# Open: aicompanion.db
```

---

## Logs

All logs are written to:
```
logs/aicompanion-YYYY-MM-DD.log
```

Log levels:
- **[DBG]** Debug - Detailed diagnostic info
- **[INF]** Information - General application flow
- **[WRN]** Warning - Non-critical issues
- **[ERR]** Error - Failures that need attention
- **[FTL]** Fatal - Critical failures

---

## Keyboard Shortcuts

| Shortcut | Action |
|----------|--------|
| `Enter` in chat | Send message |
| `Esc` | Close panels |
| Drag title bar | Move window |
| Click edge button | Open AI panel |

---

## Features Overview

### ✅ Implemented

- 🤖 12 AI Workers with team structure
- 📋 Task management with deadlines
- 💬 Intelligent chat (English + Vietnamese)
- 🔊 Text-to-speech support
- 📊 Real-time status monitoring
- 🎯 Task assignment to workers
- 📈 Success rate tracking
- ⚙️ 6-stage code execution pipeline (backend)

### 🔜 Coming Soon

- Worker Management UI integration
- Code Execution Dashboard
- Worker-to-worker communication
- Advanced analytics
- Multi-project support

---

## Support

If you encounter issues:

1. **Check logs** at `logs/aicompanion-[date].log`
2. **Read documentation**:
   - `docs/ai-worker-management-guide.md` - Full feature guide
   - `docs/system-architecture.md` - Technical details
   - `README.md` - Project overview
3. **Verify configuration** in `appsettings.json`
4. **Check database connection** via SSMS or logs

---

## Clean Reset

To completely reset the application:

```bash
# Stop application

# Delete database
Remove-Item "C:\Users\Admin\source\PJ_2025\AICompanion\aicompanion.db" -Force

# Delete logs (optional)
Remove-Item "C:\Users\Admin\source\PJ_2025\AICompanion\logs\*" -Force

# Restart application - everything will be re-seeded
dotnet run --project src/AICompanion.App/AICompanion.App.csproj
```

---

**Enjoy your AI Companion!** 🤖

For advanced features, see `docs/ai-worker-management-guide.md`
