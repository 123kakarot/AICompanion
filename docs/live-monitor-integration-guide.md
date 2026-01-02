# Live Monitor Integration Guide

This document shows how to integrate the Live Monitor with real AI worker activities (code execution, conversations, API calls, etc.).

## Architecture Overview

```
┌─────────────────────────────────────────────────────┐
│  Live Monitor Grid (EnhancedLiveMonitorView)       │
│  - Shows 4 workers in 2x2 grid                     │
│  - Updates every 3 seconds                          │
│  - Click worker → Opens detailed monitor            │
└─────────────────────────────────────────────────────┘
                          ↓ Click
┌─────────────────────────────────────────────────────┐
│  Detailed Monitor (WorkerDetailedMonitorWindow)     │
│  - Terminal-style real-time output                  │
│  - Updates every 2 seconds                          │
│  - Color-coded output types                         │
│  - Auto-scrolling, 500 line buffer                  │
└─────────────────────────────────────────────────────┘
```

## Integration Points

### 1. Access the Monitor Instance

From any service or component, you can get the detailed monitor for a worker:

```csharp
// Get all open detailed monitor windows
var monitorWindows = Application.Current.Windows
    .OfType<WorkerDetailedMonitorWindow>()
    .ToList();

// Find monitor for specific worker ID
var workerMonitor = monitorWindows
    .FirstOrDefault(w => w.DataContext is WorkerDetailedMonitorViewModel vm &&
                        vm.Worker?.Id == workerId);
```

### 2. Log Code Being Written

**When AI writes code, stream it to the monitor:**

```csharp
// Example: In your AI Code Generation Service
public class AiCodeGenerationService
{
    private readonly WorkerDetailedMonitorViewModel? _monitor;

    public async Task GenerateCodeAsync(int workerId, string prompt)
    {
        // Get monitor for this worker
        var monitor = GetMonitorForWorker(workerId);

        monitor?.LogMessage("Thinking", "Analyzing code requirements...");
        monitor?.LogMessage("Info", $"Prompt: {prompt}");

        // Generate code using Claude/Gemini API
        var response = await _claudeService.GenerateCodeAsync(prompt);

        // Stream the code line-by-line
        foreach (var line in response.Content.Split('\n'))
        {
            monitor?.LogCode(line);
            await Task.Delay(50); // Simulate typing effect
        }

        monitor?.LogMessage("Success", "✓ Code generation complete");
    }
}
```

### 3. Log AI Conversations

**When AI workers chat, stream messages:**

```csharp
// Example: In AiConversationEngine
public class AiConversationEngine : IAiConversationEngine
{
    public async Task<ConversationMessage> SendMessageAsync(
        int workerId,
        string message)
    {
        var monitor = GetMonitorForWorker(workerId);

        // Log outgoing message
        monitor?.LogMessage("Message", $"[Sending] {message}");

        // Call AI API
        var stopwatch = Stopwatch.StartNew();
        var response = await _apiClient.SendAsync(message);
        stopwatch.Stop();

        // Log API call
        monitor?.LogApiCall("POST", "/v1/messages", 200, stopwatch.ElapsedMilliseconds);

        // Log AI response (stream character by character for effect)
        monitor?.LogMessage("Message", $"[Received] {response.Content}");

        return response;
    }
}
```

### 4. Log Database Operations

**When AI queries database:**

```csharp
// Example: In AiWorkerService
public async Task<List<TaskItem>> AssignTaskToWorkerAsync(int workerId, int taskId)
{
    var monitor = GetMonitorForWorker(workerId);

    var query = $"UPDATE AiWorkers SET AssignedTaskId = {taskId} WHERE Id = {workerId}";
    monitor?.LogMessage("Database", query);

    var stopwatch = Stopwatch.StartNew();
    var result = await _dbContext.SaveChangesAsync();
    stopwatch.Stop();

    monitor?.LogDatabaseQuery(query, stopwatch.ElapsedMilliseconds);
    monitor?.LogMessage("Success", $"✓ Task {taskId} assigned to worker");

    return result;
}
```

### 5. Log Task Processing

**When AI processes a task:**

```csharp
public async Task ProcessTaskAsync(int workerId, TaskItem task)
{
    var monitor = GetMonitorForWorker(workerId);

    monitor?.LogMessage("Task", $"📋 Starting task: {task.Title}");
    monitor?.LogMessage("Info", $"Category: {task.Category} | Priority: {task.Priority}");

    // Step 1: Analysis
    monitor?.LogMessage("Thinking", "Step 1/5: Analyzing task requirements...");
    await Task.Delay(2000);
    monitor?.LogMessage("Success", "✓ Requirements analyzed");

    // Step 2: Planning
    monitor?.LogMessage("Thinking", "Step 2/5: Creating execution plan...");
    await Task.Delay(1500);
    monitor?.LogMessage("Success", "✓ Execution plan created");

    // Step 3: Implementation
    monitor?.LogMessage("Code", "Step 3/5: Writing implementation...");
    monitor?.LogCode(@"
public class TaskProcessor
{
    public async Task<Result> Execute()
    {
        // Implementation here
        return Result.Success();
    }
}");
    monitor?.LogMessage("Success", "✓ Implementation complete");

    // Step 4: Testing
    monitor?.LogMessage("Info", "Step 4/5: Running tests...");
    await Task.Delay(1000);
    monitor?.LogMessage("Success", "✓ All tests passed (12/12)");

    // Step 5: Finalization
    monitor?.LogMessage("Info", "Step 5/5: Finalizing...");
    monitor?.LogMessage("Success", $"✅ Task '{task.Title}' completed!");
}
```

### 6. Real-Time Code Streaming

**For character-by-character code streaming:**

```csharp
public async Task StreamCodeGenerationAsync(int workerId, string prompt)
{
    var monitor = GetMonitorForWorker(workerId);
    monitor?.LogMessage("Code", "Generating code...");

    // Use SSE or WebSocket to stream from Claude API
    var stream = await _claudeService.StreamGenerateAsync(prompt);

    var currentLine = new StringBuilder();

    await foreach (var chunk in stream)
    {
        currentLine.Append(chunk);

        // When we hit a newline, log the complete line
        if (chunk.Contains('\n'))
        {
            var lines = currentLine.ToString().Split('\n');
            foreach (var line in lines.Take(lines.Length - 1))
            {
                monitor?.AddOutputLine("Code", line);
            }
            currentLine.Clear();
            currentLine.Append(lines.Last());
        }
    }

    // Log any remaining content
    if (currentLine.Length > 0)
    {
        monitor?.AddOutputLine("Code", currentLine.ToString());
    }
}
```

## Integration with Existing Services

### 1. Update AiConversationEngine

Add monitoring to `StartConversationAsync`:

```csharp
public async Task<ConversationThread> StartConversationAsync(
    int initiatorWorkerId,
    int recipientWorkerId,
    string topic,
    string initialMessage,
    int? taskId = null,
    int maxTurns = 6)
{
    // Get monitors for both workers
    var initiatorMonitor = GetMonitorForWorker(initiatorWorkerId);
    var recipientMonitor = GetMonitorForWorker(recipientWorkerId);

    initiatorMonitor?.LogMessage("Message", $"Starting conversation about: {topic}");
    recipientMonitor?.LogMessage("Message", $"Incoming conversation request about: {topic}");

    // ... rest of implementation with monitoring at each step
}
```

### 2. Update CodeExecutionCoordinator

Add monitoring to code execution:

```csharp
public async Task<ExecutionResult> ExecuteCodeAsync(string code, int workerId)
{
    var monitor = GetMonitorForWorker(workerId);

    monitor?.LogMessage("System", "Preparing execution environment...");
    monitor?.LogCode(code);
    monitor?.LogMessage("Info", "Executing code...");

    var result = await _executor.RunAsync(code);

    if (result.Success)
    {
        monitor?.LogMessage("Success", "✓ Execution completed successfully");
        monitor?.LogMessage("Info", $"Output: {result.Output}");
    }
    else
    {
        monitor?.LogMessage("Error", $"❌ Execution failed: {result.Error}");
    }

    return result;
}
```

### 3. Update TaskService

Add monitoring to task operations:

```csharp
public async Task<bool> AssignTaskAsync(int workerId, int taskId)
{
    var monitor = GetMonitorForWorker(workerId);

    monitor?.LogMessage("Task", $"Assigning task {taskId}...");

    var task = await _dbContext.Tasks.FindAsync(taskId);
    monitor?.LogMessage("Info", $"Task: {task.Title}");
    monitor?.LogMessage("Info", $"Category: {task.Category} | Priority: {task.Priority}");

    var success = await base.AssignTaskAsync(workerId, taskId);

    if (success)
    {
        monitor?.LogMessage("Success", "✓ Task assigned successfully");
    }

    return success;
}
```

## Helper Service

**Create a centralized monitoring service:**

```csharp
public class WorkerMonitoringService
{
    private readonly Dictionary<int, WorkerDetailedMonitorViewModel> _activeMonitors;

    public WorkerMonitoringService()
    {
        _activeMonitors = new Dictionary<int, WorkerDetailedMonitorViewModel>();
    }

    public void RegisterMonitor(int workerId, WorkerDetailedMonitorViewModel monitor)
    {
        _activeMonitors[workerId] = monitor;
    }

    public void UnregisterMonitor(int workerId)
    {
        _activeMonitors.Remove(workerId);
    }

    public WorkerDetailedMonitorViewModel? GetMonitor(int workerId)
    {
        return _activeMonitors.TryGetValue(workerId, out var monitor) ? monitor : null;
    }

    public void LogToWorker(int workerId, string type, string message)
    {
        GetMonitor(workerId)?.LogMessage(type, message);
    }

    public void LogCodeToWorker(int workerId, string code)
    {
        GetMonitor(workerId)?.LogCode(code);
    }

    public void LogApiCallToWorker(int workerId, string method, string url, int statusCode, double durationMs)
    {
        GetMonitor(workerId)?.LogApiCall(method, url, statusCode, durationMs);
    }
}
```

**Register in DI:**

```csharp
services.AddSingleton<WorkerMonitoringService>();
```

**Update WorkerDetailedMonitorWindow constructor:**

```csharp
public WorkerDetailedMonitorWindow(int workerId)
{
    InitializeComponent();

    var monitoringService = App.Services.GetRequiredService<WorkerMonitoringService>();
    // ... create ViewModel ...

    monitoringService.RegisterMonitor(workerId, _viewModel);

    Closed += (s, e) => monitoringService.UnregisterMonitor(workerId);
}
```

## Usage Examples

### Example 1: Monitor AI Coding Session

```csharp
var monitor = monitoringService.GetMonitor(workerId);

monitor?.LogMessage("Task", "Starting coding task: Implement user authentication");
monitor?.LogMessage("Thinking", "Analyzing security requirements...");
await Task.Delay(1000);

monitor?.LogMessage("Code", "Creating authentication service:");
monitor?.LogCode(@"
public class AuthenticationService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public async Task<AuthResult> AuthenticateAsync(string username, string password)
    {
        var user = await _userRepository.GetByUsernameAsync(username);
        if (user == null || !_passwordHasher.Verify(password, user.PasswordHash))
        {
            return AuthResult.Failed(""Invalid credentials"");
        }
        return AuthResult.Success(user);
    }
}
");

monitor?.LogMessage("Success", "✓ Authentication service implemented");
monitor?.LogMessage("Info", "Running security checks...");
await Task.Delay(500);
monitor?.LogMessage("Success", "✓ Security checks passed");
```

### Example 2: Monitor Database Migration

```csharp
monitor?.LogMessage("Database", "Starting database migration...");
monitor?.LogDatabaseQuery("CREATE TABLE Users (Id INT PRIMARY KEY, Username NVARCHAR(100))", 45.2);
monitor?.LogDatabaseQuery("CREATE INDEX IX_Users_Username ON Users(Username)", 23.1);
monitor?.LogMessage("Success", "✓ Migration completed successfully");
```

### Example 3: Monitor AI Conversation

```csharp
monitor?.LogMessage("Message", "[AI Worker 1] Hey, how should we approach this optimization?");
await Task.Delay(1000);
monitor?.LogMessage("Message", "[AI Worker 2] Let's analyze the bottlenecks first...");
monitor?.LogApiCall("POST", "/v1/messages", 200, 342.5);
```

## Color-Coded Output Types

- **ℹ️ Info** - General information (gray)
- **✅ Success** - Successful operations (green)
- **❌ Error** - Errors and failures (red)
- **⚠️ Warning** - Warnings (yellow)
- **📝 Code** - Code snippets (blue)
- **🤔 Thinking** - AI reasoning (purple)
- **🌐 API** - API calls (cyan)
- **🗄️ Database** - Database operations (orange)
- **📋 Task** - Task updates (blue)
- **💬 Message** - Conversation messages (gold)
- **⚙️ System** - System messages (gray)

## Performance Considerations

1. **Buffering**: Monitor keeps only last 500 lines
2. **Update Frequency**: 2-second polling for detailed view, 3 seconds for grid
3. **Thread Safety**: All UI updates use `Dispatcher.Invoke()`
4. **Memory**: Auto-cleanup of old entries
5. **Multiple Monitors**: Can run 4+ simultaneously without performance impact

## Next Steps

1. Integrate with `ClaudeService` for real code streaming
2. Integrate with `GeminiService` for conversation logging
3. Add to `CodeExecutionCoordinator` for execution output
4. Connect to `AiConversationEngine` for message streaming
5. Enhance with WebSocket support for true real-time streaming
