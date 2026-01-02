# AICompanion Desktop App - User Manual

The AICompanion Desktop App is a Windows WPF application that provides an interactive AI assistant with task management, voice support, and intelligent responses.

---

## Starting the App

### Method 1: From Source
```bash
cd C:\Users\Admin\source\PJ_2025\AICompanion
dotnet run --project src/AICompanion.App
```

### Method 2: From Build
```bash
.\src\AICompanion.App\bin\Debug\net8.0-windows10.0.19041.0\AICompanion.exe
```

---

## Main Interface

```
┌─────────────────────────────────────────────────────────────────┐
│  AICompanion                                              [─][□][×]
├─────────────────────────────────────────────────────────────────┤
│  ┌─────────┐                                                    │
│  │  😊     │  Status: Awake                                     │
│  │ Robot   │  Mood: Happy                                       │
│  └─────────┘                                                    │
├─────────────────────────────────────────────────────────────────┤
│  CHAT AREA                                                      │
│  ┌─────────────────────────────────────────────────────────────┐│
│  │ [Robot]: Hello! How can I help you today?                   ││
│  │ [You]: What tasks do I have?                                ││
│  │ [Robot]: You have 5 pending tasks. 2 are due today.         ││
│  └─────────────────────────────────────────────────────────────┘│
├─────────────────────────────────────────────────────────────────┤
│  [Type your message here...                    ] [Send] [🎤]    │
├─────────────────────────────────────────────────────────────────┤
│  TASKS                                          [⚙️ Settings]   │
│  ┌─────────────────────────────────────────────────────────────┐│
│  │ ☐ Complete project report          Due: Today    [!] High   ││
│  │ ☐ Review pull request #123         Due: Tomorrow            ││
│  │ ☐ Team meeting preparation         Due: Dec 20              ││
│  └─────────────────────────────────────────────────────────────┘│
│  [+ Add Task]  [✓ Complete]  [🗑️ Delete]  [Show Completed ☐]   │
├─────────────────────────────────────────────────────────────────┤
│  Ready | Pending: 5 | Overdue: 1                                │
└─────────────────────────────────────────────────────────────────┘
```

---

## Feature 1: Chat with AI

### Text Input
1. Type your message in the input box
2. Press **Enter** or click **Send**
3. The robot responds with helpful information

### Voice Input
1. Click the **🎤 microphone** button
2. Speak your message
3. The app transcribes and sends it automatically

### Text-to-Speech
- The robot's responses are automatically spoken aloud
- Each new message cancels the previous speech
- Uses Windows Speech API

### Example Conversations

**Ask about tasks:**
```
You: What tasks do I have today?
Robot: You have 3 tasks due today:
1. Complete project report (High priority)
2. Review PR #123
3. Send weekly update email
```

**Get programming help:**
```
You: How do I use async/await in C#?
Robot: async/await is used for asynchronous programming in C#...
```

**Create a task via chat:**
```
You: Remind me to call John tomorrow at 3pm
Robot: I've created a task "Call John" for tomorrow at 3:00 PM.
```

---

## Feature 2: Task Management

### Creating Tasks

**Method 1: Via Chat**
```
"Add a task to review the code"
"Remind me to submit the report by Friday"
"I need to call the client tomorrow"
```

**Method 2: Via Add Button**
1. Click **[+ Add Task]**
2. Fill in the details:
   - Title (required)
   - Description
   - Category
   - Priority
   - Deadline
   - Location

### Task Properties

| Property | Options | Description |
|----------|---------|-------------|
| **Title** | Text | Task name (required) |
| **Description** | Text | Additional details |
| **Category** | General, Work, Personal, Urgent, Routine | Task type |
| **Priority** | Low, Normal, High, Critical | Importance level |
| **Deadline** | Date/Time | When task is due |
| **Location** | Text | Where task occurs |
| **Status** | Pending, InProgress, Completed, Cancelled | Current state |

### Priority Colors

| Priority | Color | Visual |
|----------|-------|--------|
| Critical | Red | 🔴 |
| High | Orange | 🟠 |
| Normal | Blue | 🔵 |
| Low | Gray | ⚪ |

### Completing Tasks
1. Select the task from the list
2. Click **[✓ Complete]**
3. Task moves to completed section

### Deleting Tasks
1. Select the task
2. Click **[🗑️ Delete]**
3. Task is soft-deleted (can be recovered)

### Viewing Completed Tasks
- Check the **[Show Completed ☐]** checkbox
- Completed tasks appear with strikethrough

### Task Statistics
Shown in the status bar:
- **Pending**: Number of incomplete tasks
- **Overdue**: Tasks past their deadline

---

## Feature 3: Robot Companion

### Status Indicators

| Status | Color | Meaning |
|--------|-------|---------|
| **Awake** | Green | Active and responsive |
| **Busy** | Blue | Processing request |
| **Resting** | Gray | Outside work hours |
| **Thinking** | Yellow | Generating response |

### Mood Indicators

| Mood | Avatar | Triggered By |
|------|--------|--------------|
| Happy | 😊 | Task completed, positive interaction |
| Thinking | 🤔 | Processing complex request |
| Worried | 😟 | Overdue tasks detected |
| Sleeping | 😴 | Rest hours |

### Proactive Behaviors

The robot automatically:
- **Morning greeting** - Says hello when you start the app
- **Overdue warnings** - Alerts about overdue tasks (every 5 minutes)
- **Daily summary** - Provides end-of-day task summary
- **Random tips** - Occasionally shares helpful tips (20% chance)

---

## Feature 4: Settings

Click **[⚙️ Settings]** to access:

### Schedule Settings
```
Wake Time:  [08:00]  - When robot becomes active
Rest Time:  [22:00]  - When robot goes to sleep
Quiet Start: [22:00] - No notifications after this
Quiet End:   [07:00] - Notifications resume
```

### Notification Settings
```
☑ Enable notifications
☑ Play sounds
☑ Show in system tray
```

### API Settings
```
Claude API Key: [sk-ant-...     ]  [Test]
Model: [claude-sonnet-4-20250514 ▼]
```

### Applying Settings
1. Modify values
2. Click **[Save Settings]**
3. Changes take effect immediately

---

## Feature 5: System Tray

When you close the main window, the app minimizes to the system tray.

### Tray Icon Location
Look for the AICompanion icon in the Windows system tray (bottom-right corner).

### Tray Actions

| Action | Result |
|--------|--------|
| Double-click | Open main window |
| Right-click | Show context menu |

### Context Menu Options
- **Show** - Open main window
- **Status** - View current status
- **Pending Tasks** - See task count
- **Exit** - Close application completely

---

## Feature 6: Keyboard Shortcuts

| Shortcut | Action |
|----------|--------|
| **Enter** | Send message |
| **F5** | Refresh task list |
| **Ctrl+Q** | Exit application |
| **Esc** | Close dialog/settings |

---

## Feature 7: Q&A Fallback

When the Claude API is unavailable or fails, the app uses a local Q&A database:

### Built-in Responses

| Question Pattern | Response |
|-----------------|----------|
| "hello", "hi" | Friendly greeting |
| "help" | List of available commands |
| "what can you do" | Feature overview |
| "tasks", "todo" | Task summary |

### Adding Custom Q&A
Administrators can add entries to the `QaResponse` database table.

---

## Troubleshooting

### App Won't Start
1. Check .NET 8.0 runtime installed
2. Verify database connection in `appsettings.json`
3. Review logs in `logs/` folder

### No AI Response
1. Check `ANTHROPIC_API_KEY` is set
2. Verify internet connection
3. Check API key has credits

### Voice Not Working
1. Ensure microphone permissions granted
2. Check Windows Speech settings
3. Speak clearly near microphone

### Tasks Not Saving
1. Verify database connection
2. Check logs for errors
3. Ensure database exists

---

## Configuration File

Location: `src/AICompanion.App/appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=aicompanion;..."
  },
  "Claude": {
    "ApiKey": "your-api-key",
    "Model": "claude-sonnet-4-20250514",
    "MaxTokens": 1024
  },
  "Companion": {
    "Name": "AICompanion",
    "DefaultWakeTime": "08:00",
    "DefaultRestTime": "22:00"
  }
}
```

---

## Logs

Location: `logs/aicompanion-YYYYMMDD.log`

Log entries include:
- Application startup/shutdown
- API calls and responses
- Errors and exceptions
- Task operations

Logs rotate daily with 7-day retention.
