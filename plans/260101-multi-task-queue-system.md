# Multi-Task Queue System Implementation Plan

**Date**: 2026-01-01
**Feature**: Multi-Task Queue per AI Worker with Cancellation & Team Filtering
**Status**: In Progress

---

## Requirements Summary

### User Requirements:
1. ✅ **Multi-task queuing**: Each AI worker can receive multiple tasks
2. ✅ **Sequential execution**: Tasks executed in assignment order (FIFO)
3. ✅ **Task cancellation**: Cancel assigned tasks and reassign to other workers
4. ✅ **Team-based filtering**: Show only team tasks when viewing worker details

### Use Cases:

**Scenario 1: Queue Multiple Tasks**
```
1. User assigns Task A to Worker_1
2. Worker_1 starts Task A (status: InProgress)
3. User assigns Task B to Worker_1 (queued, position: 2)
4. User assigns Task C to Worker_1 (queued, position: 3)
5. Worker_1 completes Task A → automatically starts Task B
6. Worker_1 completes Task B → automatically starts Task C
```

**Scenario 2: Cancel and Reassign**
```
1. Worker_1 has Task Queue: [Task A (InProgress), Task B (Queued), Task C (Queued)]
2. User cancels Task B
3. Task B status → Cancelled, removed from Worker_1's queue
4. User reassigns Task B to Worker_2
5. Task B added to Worker_2's queue
```

**Scenario 3: Team-Based View**
```
1. User clicks on Worker_1 (TeamName: "Backend Team")
2. UI shows:
   - All tasks assigned to Backend Team workers
   - Tasks NOT assigned to Frontend Team workers
3. Filtered by: task.AssignedWorker.TeamName == "Backend Team"
```

---

## Current Architecture Analysis

### Limitations:
- **`AiWorker.AssignedTaskId`**: Only supports ONE task (int?, nullable)
- **Task Assignment**: Triggers immediate execution via `TaskExecutorService`
- **No Queue**: No concept of task ordering or queuing
- **No Cancellation**: Can't cancel running/queued tasks

### Existing Infrastructure:
- ✅ `TaskItemStatus` enum: Pending, InProgress, Completed, **Cancelled**, OnHold
- ✅ `TaskItem.AssignedWorkerId`: Links task to worker
- ✅ `AiWorker.TeamName`: Team identifier exists
- ✅ Auto-execution: `AssignTaskAsync` triggers `TaskExecutorService.ExecuteTaskAsync`

---

## Data Model Changes

### 1. TaskItem Model Enhancement

**Add new fields**:
```csharp
public class TaskItem : SoftDeleteEntity
{
    // Existing fields...
    public int? AssignedWorkerId { get; set; }
    public int? ProjectId { get; set; }
    public TaskItemStatus Status { get; set; }

    // NEW: Queue management fields
    /// <summary>Position in worker's task queue (1 = first, 2 = second, etc.)</summary>
    public int? QueuePosition { get; set; }

    /// <summary>Timestamp when task was assigned to worker.</summary>
    public DateTime? AssignedAt { get; set; }

    /// <summary>Timestamp when task started execution.</summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>Timestamp when task completed/cancelled.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Cancellation reason if status is Cancelled.</summary>
    public string? CancellationReason { get; set; }
}
```

**Migration Required**: Add columns to `Tasks` table

---

## Service Layer Changes

### 2. IAiWorkerService Interface Extensions

**Add new methods**:
```csharp
public interface IAiWorkerService
{
    // Existing methods...
    Task<bool> AssignTaskAsync(int workerId, int taskId);

    // NEW: Multi-task queue methods
    /// <summary>
    /// Assign task to worker's queue (appends to end).
    /// </summary>
    Task<bool> EnqueueTaskAsync(int workerId, int taskId);

    /// <summary>
    /// Get all queued tasks for a worker (ordered by QueuePosition).
    /// </summary>
    Task<IEnumerable<TaskItem>> GetWorkerTaskQueueAsync(int workerId);

    /// <summary>
    /// Get current task being executed by worker (status: InProgress).
    /// </summary>
    Task<TaskItem?> GetCurrentTaskAsync(int workerId);

    /// <summary>
    /// Cancel a task and remove from queue.
    /// </summary>
    /// <param name="taskId">Task to cancel</param>
    /// <param name="reason">Cancellation reason</param>
    /// <param name="cancelExecution">If true, stop execution if task is running</param>
    Task<bool> CancelTaskAsync(int taskId, string reason, bool cancelExecution = false);

    /// <summary>
    /// Process worker's next queued task after current task completes.
    /// </summary>
    Task<bool> ProcessNextTaskInQueueAsync(int workerId);

    /// <summary>
    /// Get total queued task count for worker.
    /// </summary>
    Task<int> GetQueuedTaskCountAsync(int workerId);
}
```

### 3. ITaskService Interface Extensions

**Add team filtering**:
```csharp
public interface ITaskService
{
    // Existing methods...
    Task<IEnumerable<TaskItem>> GetTasksAsync(TaskFilter filter);

    // NEW: Team-based filtering
    /// <summary>
    /// Get all tasks assigned to workers in a specific team.
    /// </summary>
    Task<IEnumerable<TaskItem>> GetTasksByTeamAsync(string teamName);

    /// <summary>
    /// Get all tasks assigned to a specific worker (ordered by queue position).
    /// </summary>
    Task<IEnumerable<TaskItem>> GetTasksByWorkerAsync(int workerId);
}
```

---

## Implementation Phases

### Phase 1: Data Model & Migration

**1.1 Create Database Migration**
```sql
-- Add new columns to Tasks table
ALTER TABLE Tasks
ADD QueuePosition INT NULL,
    AssignedAt DATETIME2 NULL,
    StartedAt DATETIME2 NULL,
    CompletedAt DATETIME2 NULL,
    CancellationReason NVARCHAR(500) NULL;

-- Create index for queue queries
CREATE INDEX IX_Tasks_AssignedWorkerId_QueuePosition
ON Tasks (AssignedWorkerId, QueuePosition)
WHERE AssignedWorkerId IS NOT NULL AND DeletedAt IS NULL;

-- Create index for team filtering
CREATE INDEX IX_Tasks_TeamFiltering
ON Tasks (AssignedWorkerId, Status)
INCLUDE (ProjectId, Priority, AssignedAt)
WHERE DeletedAt IS NULL;
```

**1.2 Update TaskItem Model**
- Add new properties with XML documentation
- Update `Data/Configurations/TaskItemConfiguration.cs` for EF Core

**1.3 Update AiWorker Model** (optional)
- Keep `AssignedTaskId` for backward compatibility (points to current task)
- Add computed property: `public int QueuedTaskCount { get; set; }`

---

### Phase 2: Service Implementation

**2.1 Implement AiWorkerService Queue Methods**

**EnqueueTaskAsync**:
```csharp
public async Task<bool> EnqueueTaskAsync(int workerId, int taskId)
{
    var worker = await GetWorkerByIdAsync(workerId);
    if (worker == null) return false;

    var task = await _context.Tasks.FindAsync(taskId);
    if (task == null) return false;

    // Get next queue position
    var maxPosition = await _context.Tasks
        .Where(t => t.AssignedWorkerId == workerId && !t.DeletedAt.HasValue)
        .MaxAsync(t => (int?)t.QueuePosition) ?? 0;

    // Assign task to queue
    task.AssignedWorkerId = workerId;
    task.QueuePosition = maxPosition + 1;
    task.AssignedAt = DateTime.UtcNow;
    task.Status = TaskItemStatus.Pending; // Queued

    await _context.SaveChangesAsync();

    _logger.LogInformation("Task {TaskId} enqueued to worker {WorkerId} at position {Position}",
        taskId, worker.WorkerId, task.QueuePosition);

    // If worker has no current task, start this one immediately
    var currentTask = await GetCurrentTaskAsync(workerId);
    if (currentTask == null)
    {
        await StartNextQueuedTaskAsync(workerId);
    }

    return true;
}
```

**GetWorkerTaskQueueAsync**:
```csharp
public async Task<IEnumerable<TaskItem>> GetWorkerTaskQueueAsync(int workerId)
{
    return await _context.Tasks
        .Where(t => t.AssignedWorkerId == workerId &&
                   !t.DeletedAt.HasValue &&
                   (t.Status == TaskItemStatus.Pending || t.Status == TaskItemStatus.InProgress))
        .OrderBy(t => t.QueuePosition)
        .Include(t => t.Project)
        .ToListAsync();
}
```

**GetCurrentTaskAsync**:
```csharp
public async Task<TaskItem?> GetCurrentTaskAsync(int workerId)
{
    return await _context.Tasks
        .Where(t => t.AssignedWorkerId == workerId &&
                   t.Status == TaskItemStatus.InProgress &&
                   !t.DeletedAt.HasValue)
        .FirstOrDefaultAsync();
}
```

**CancelTaskAsync**:
```csharp
public async Task<bool> CancelTaskAsync(int taskId, string reason, bool cancelExecution = false)
{
    var task = await _context.Tasks.FindAsync(taskId);
    if (task == null) return false;

    // Update task status
    task.Status = TaskItemStatus.Cancelled;
    task.CancellationReason = reason;
    task.CompletedAt = DateTime.UtcNow;

    // Remove from queue by clearing assignment
    var workerId = task.AssignedWorkerId;
    task.AssignedWorkerId = null;
    task.QueuePosition = null;

    await _context.SaveChangesAsync();

    _logger.LogInformation("Task {TaskId} cancelled: {Reason}", taskId, reason);

    // Reorder remaining tasks in queue
    if (workerId.HasValue)
    {
        await ReorderTaskQueueAsync(workerId.Value);
    }

    // TODO: If cancelExecution && task is InProgress, trigger cancellation token

    return true;
}
```

**ProcessNextTaskInQueueAsync** (called after task completion):
```csharp
public async Task<bool> ProcessNextTaskInQueueAsync(int workerId)
{
    _logger.LogInformation("Processing next task for worker {WorkerId}", workerId);

    // Get next pending task in queue
    var nextTask = await _context.Tasks
        .Where(t => t.AssignedWorkerId == workerId &&
                   t.Status == TaskItemStatus.Pending &&
                   !t.DeletedAt.HasValue)
        .OrderBy(t => t.QueuePosition)
        .FirstOrDefaultAsync();

    if (nextTask == null)
    {
        _logger.LogInformation("No queued tasks for worker {WorkerId}", workerId);

        // Mark worker as available
        await UpdateStatusAsync(workerId, "Available");
        return false;
    }

    // Start next task
    await StartTaskExecutionAsync(workerId, nextTask.Id);
    return true;
}

private async Task StartTaskExecutionAsync(int workerId, int taskId)
{
    var worker = await GetWorkerByIdAsync(workerId);
    var task = await _context.Tasks.FindAsync(taskId);

    if (worker == null || task == null) return;

    // Update task status
    task.Status = TaskItemStatus.InProgress;
    task.StartedAt = DateTime.UtcNow;
    worker.AssignedTaskId = taskId;
    worker.Status = "Working";

    await _context.SaveChangesAsync();

    // Trigger async task execution
    _ = Task.Run(async () =>
    {
        try
        {
            var taskExecutorService = _serviceProvider.GetService<ITaskExecutorService>();
            if (taskExecutorService == null)
            {
                _logger.LogWarning("ITaskExecutorService not registered");
                return;
            }

            var result = await taskExecutorService.ExecuteTaskAsync(task, worker);

            if (result.Success)
            {
                await CompleteTaskAsync(workerId, taskId);
            }
            else
            {
                _logger.LogError("Task {TaskId} execution failed: {Error}",
                    taskId, result.ErrorMessage);
            }

            // Process next task in queue
            await ProcessNextTaskInQueueAsync(workerId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Task execution failed for Task={TaskId}", taskId);
        }
    });
}
```

**ReorderTaskQueueAsync** (after cancellation):
```csharp
private async Task ReorderTaskQueueAsync(int workerId)
{
    // Get all remaining tasks, reorder queue positions
    var tasks = await _context.Tasks
        .Where(t => t.AssignedWorkerId == workerId &&
                   !t.DeletedAt.HasValue &&
                   t.Status != TaskItemStatus.Completed &&
                   t.Status != TaskItemStatus.Cancelled)
        .OrderBy(t => t.QueuePosition)
        .ToListAsync();

    for (int i = 0; i < tasks.Count; i++)
    {
        tasks[i].QueuePosition = i + 1;
    }

    await _context.SaveChangesAsync();
}
```

**2.2 Update CompleteTaskAsync**

```csharp
public async Task<bool> CompleteTaskAsync(int workerId, int taskId)
{
    var worker = await GetWorkerByIdAsync(workerId);
    if (worker == null) return false;

    var task = await _context.Tasks.FindAsync(taskId);
    if (task == null) return false;

    // Mark task as completed
    task.Status = TaskItemStatus.Completed;
    task.CompletedAt = DateTime.UtcNow;
    task.AssignedWorkerId = null; // Remove from worker
    task.QueuePosition = null;

    worker.AssignedTaskId = null;
    worker.TasksCompleted++;

    await _context.SaveChangesAsync();

    _logger.LogInformation("Task {TaskId} completed by worker {WorkerId}", taskId, worker.WorkerId);

    // Automatically process next task in queue
    await ProcessNextTaskInQueueAsync(workerId);

    return true;
}
```

**2.3 Implement TaskService Team Filtering**

```csharp
public async Task<IEnumerable<TaskItem>> GetTasksByTeamAsync(string teamName)
{
    return await _context.Tasks
        .Include(t => t.AssignedWorker)
        .Include(t => t.Project)
        .Where(t => !t.DeletedAt.HasValue &&
                   t.AssignedWorker != null &&
                   t.AssignedWorker.TeamName == teamName)
        .OrderBy(t => t.AssignedWorker!.WorkerId)
        .ThenBy(t => t.QueuePosition)
        .ToListAsync();
}

public async Task<IEnumerable<TaskItem>> GetTasksByWorkerAsync(int workerId)
{
    return await _context.Tasks
        .Include(t => t.Project)
        .Where(t => t.AssignedWorkerId == workerId &&
                   !t.DeletedAt.HasValue &&
                   (t.Status == TaskItemStatus.Pending ||
                    t.Status == TaskItemStatus.InProgress))
        .OrderBy(t => t.QueuePosition)
        .ToListAsync();
}
```

---

### Phase 3: UI Updates

**3.1 Update AiWorkerGridViewModel**

**Add queue display properties**:
```csharp
[ObservableProperty]
private ObservableCollection<TaskItemViewModel> _selectedWorkerTaskQueue = new();

[ObservableProperty]
private int _queuedTaskCount;

[ObservableProperty]
private TaskItemViewModel? _currentTask;
```

**Update LoadWorkerDetailsAsync**:
```csharp
private async Task LoadWorkerDetailsAsync(AiWorkerViewModel worker)
{
    if (worker == null) return;

    // Load task queue for selected worker
    var tasks = await _workerService.GetWorkerTaskQueueAsync(worker.Id);

    SelectedWorkerTaskQueue.Clear();
    TaskItemViewModel? currentTask = null;

    foreach (var task in tasks)
    {
        var taskVm = new TaskItemViewModel(task);

        if (task.Status == TaskItemStatus.InProgress)
        {
            currentTask = taskVm;
        }
        else
        {
            SelectedWorkerTaskQueue.Add(taskVm);
        }
    }

    CurrentTask = currentTask;
    QueuedTaskCount = SelectedWorkerTaskQueue.Count;
}
```

**Add cancel task command**:
```csharp
[RelayCommand]
private async Task CancelTask(TaskItemViewModel? taskVm)
{
    if (taskVm == null) return;

    var result = MessageBox.Show(
        $"Cancel task '{taskVm.Title}'?\n\nThis will remove it from the worker's queue.",
        "Confirm Cancellation",
        MessageBoxButton.YesNo,
        MessageBoxImage.Warning);

    if (result == MessageBoxResult.Yes)
    {
        var success = await _workerService.CancelTaskAsync(
            taskVm.Id,
            "Cancelled by user",
            cancelExecution: false);

        if (success)
        {
            _logger.LogInformation("Task {TaskId} cancelled", taskVm.Id);
            await RefreshAsync();
        }
    }
}
```

**3.2 Update AiWorkerDetailWindow.xaml**

**Add task queue display**:
```xaml
<StackPanel Margin="20">
    <!-- Current Task (if executing) -->
    <Border Background="#FFF3E0" CornerRadius="8" Padding="15" Margin="0,0,0,10"
            Visibility="{Binding CurrentTask, Converter={StaticResource NullToVisibility}}">
        <StackPanel>
            <TextBlock Text="🔥 Currently Executing" FontSize="14" FontWeight="Bold" Foreground="#F57C00"/>
            <TextBlock Text="{Binding CurrentTask.Title}" FontSize="16" Margin="0,5,0,0"/>
            <ProgressBar IsIndeterminate="True" Height="4" Margin="0,10,0,0"/>
        </StackPanel>
    </Border>

    <!-- Queued Tasks -->
    <TextBlock Text="{Binding QueuedTaskCount, StringFormat='📋 Queued Tasks ({0})'}"
               FontSize="16" FontWeight="Bold" Margin="0,10,0,10"/>

    <ScrollViewer VerticalScrollBarVisibility="Auto" MaxHeight="400">
        <ItemsControl ItemsSource="{Binding SelectedWorkerTaskQueue}">
            <ItemsControl.ItemTemplate>
                <DataTemplate>
                    <Border Background="White" CornerRadius="8" Padding="15" Margin="0,0,0,8"
                            BorderBrush="#E0E0E0" BorderThickness="1">
                        <Grid>
                            <Grid.ColumnDefinitions>
                                <ColumnDefinition Width="Auto"/> <!-- Position -->
                                <ColumnDefinition Width="*"/>    <!-- Task Info -->
                                <ColumnDefinition Width="Auto"/> <!-- Cancel Button -->
                            </Grid.ColumnDefinitions>

                            <!-- Queue Position Badge -->
                            <Border Grid.Column="0" Background="#667eea" CornerRadius="12"
                                    Width="24" Height="24" Margin="0,0,10,0">
                                <TextBlock Text="{Binding QueuePosition}" FontSize="12"
                                          FontWeight="Bold" Foreground="White"
                                          HorizontalAlignment="Center" VerticalAlignment="Center"/>
                            </Border>

                            <!-- Task Info -->
                            <StackPanel Grid.Column="1">
                                <TextBlock Text="{Binding Title}" FontSize="14" FontWeight="SemiBold"/>
                                <TextBlock Text="{Binding Description}" FontSize="12" Foreground="#666"
                                          TextWrapping="Wrap" Margin="0,3,0,0"/>
                                <StackPanel Orientation="Horizontal" Margin="0,5,0,0">
                                    <Border Background="#E3F2FD" CornerRadius="4" Padding="5,2">
                                        <TextBlock Text="{Binding Category}" FontSize="10"/>
                                    </Border>
                                    <Border Background="#F3E5F5" CornerRadius="4" Padding="5,2" Margin="5,0,0,0"
                                            Visibility="{Binding ProjectName, Converter={StaticResource NullToVisibility}}">
                                        <TextBlock Text="{Binding ProjectName}" FontSize="10"/>
                                    </Border>
                                </StackPanel>
                            </StackPanel>

                            <!-- Cancel Button -->
                            <Button Grid.Column="2" Content="❌" ToolTip="Cancel Task"
                                    Width="32" Height="32" Background="#FFEBEE" BorderBrush="#FFCDD2"
                                    Command="{Binding DataContext.CancelTaskCommand,
                                             RelativeSource={RelativeSource AncestorType=Window}}"
                                    CommandParameter="{Binding}"/>
                        </Grid>
                    </Border>
                </DataTemplate>
            </ItemsControl.ItemTemplate>
        </ItemsControl>
    </ScrollViewer>
</StackPanel>
```

**3.3 Update AssignTaskAsync in ViewModel**

Change from `AssignTaskAsync` to `EnqueueTaskAsync`:
```csharp
[RelayCommand]
private async Task AssignTaskToWorker(TaskItemViewModel? taskVm)
{
    if (SelectedWorker == null || !SelectedWorker.IsAvailable || taskVm == null)
        return;

    try
    {
        // Use EnqueueTaskAsync instead of AssignTaskAsync
        var success = await _workerService.EnqueueTaskAsync(SelectedWorker.Id, taskVm.Id);

        if (success)
        {
            SelectedWorker.TasksAssigned++;
            _logger.LogInformation("Task {TaskId} enqueued to worker {WorkerId}",
                taskVm.Id, SelectedWorker.WorkerId);

            await RefreshAsync();
        }
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error enqueueing task");
        MessageBox.Show($"Error: {ex.Message}", "Error",
            MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
```

---

### Phase 4: Team-Based Filtering

**4.1 Add Team Filter to TaskBacklogViewModel**

```csharp
[ObservableProperty]
private string? _selectedTeamFilter;

[RelayCommand]
private async Task FilterByTeam(string? teamName)
{
    SelectedTeamFilter = teamName;
    await RefreshAsync();
}

private async Task LoadTasksAsync()
{
    var filter = new TaskFilter(IncludeDeleted: false);

    IEnumerable<TaskItem> allTasks;

    if (!string.IsNullOrEmpty(SelectedTeamFilter))
    {
        // Filter by team
        allTasks = await _taskService.GetTasksByTeamAsync(SelectedTeamFilter);
    }
    else
    {
        // Show all tasks
        allTasks = await _taskService.GetTasksAsync(filter);
    }

    // Organize into status-based collections...
}
```

**4.2 Update UI with Team Filter Dropdown**

```xaml
<ComboBox x:Name="CmbTeamFilter"
          SelectedValue="{Binding SelectedTeamFilter}"
          SelectionChanged="TeamFilter_Changed">
    <ComboBoxItem Content="All Teams" Tag="{x:Null}"/>
    <ComboBoxItem Content="Backend Team" Tag="Backend Team"/>
    <ComboBoxItem Content="Frontend Team" Tag="Frontend Team"/>
    <ComboBoxItem Content="Database Team" Tag="Database Team"/>
</ComboBox>
```

---

## Testing Checklist

### Manual Tests:

**Test 1: Multi-Task Queuing**
- [ ] Assign Task A to Worker_1 → starts immediately
- [ ] Assign Task B to Worker_1 → queued (position 2)
- [ ] Assign Task C to Worker_1 → queued (position 3)
- [ ] Verify task queue display shows positions 1, 2, 3
- [ ] Wait for Task A completion → Task B starts automatically
- [ ] Wait for Task B completion → Task C starts automatically

**Test 2: Task Cancellation**
- [ ] Worker has queue: [Task A (InProgress), Task B (Queued), Task C (Queued)]
- [ ] Cancel Task B from UI
- [ ] Verify Task B status → Cancelled
- [ ] Verify Task C queue position → updated to 2
- [ ] Verify Worker_1 queue shows only Task C remaining

**Test 3: Reassignment After Cancellation**
- [ ] Cancel Task X from Worker_1
- [ ] Reassign Task X to Worker_2
- [ ] Verify Task X added to Worker_2's queue
- [ ] Verify Task X status → Pending (reset from Cancelled)

**Test 4: Team-Based Filtering**
- [ ] Create tasks assigned to Backend Team workers
- [ ] Create tasks assigned to Frontend Team workers
- [ ] Click Worker_1 (Backend Team)
- [ ] Verify UI shows only Backend Team tasks
- [ ] Verify Frontend Team tasks hidden

**Test 5: Empty Queue Behavior**
- [ ] Worker completes last task in queue
- [ ] Verify worker status → Available
- [ ] Verify AssignedTaskId → NULL
- [ ] Assign new task → starts immediately (not queued)

**Test 6: Concurrent Execution**
- [ ] Assign 3 tasks to Worker_1
- [ ] Assign 3 tasks to Worker_2
- [ ] Verify both workers process their queues independently
- [ ] Verify no queue interference between workers

---

## Migration Script

```sql
-- File: src/AICompanion.App/Data/Migrations/YYYYMMDDHHMMSS_AddTaskQueueFields.sql

-- Add queue management columns
ALTER TABLE Tasks
ADD QueuePosition INT NULL,
    AssignedAt DATETIME2 NULL,
    StartedAt DATETIME2 NULL,
    CompletedAt DATETIME2 NULL,
    CancellationReason NVARCHAR(500) NULL;

-- Create indexes for performance
CREATE INDEX IX_Tasks_WorkerQueue
ON Tasks (AssignedWorkerId, QueuePosition)
WHERE AssignedWorkerId IS NOT NULL AND DeletedAt IS NULL;

CREATE INDEX IX_Tasks_TeamFiltering
ON Tasks (AssignedWorkerId, Status)
INCLUDE (ProjectId, Priority, AssignedAt)
WHERE DeletedAt IS NULL;

-- Migrate existing assigned tasks to queue position 1
UPDATE Tasks
SET QueuePosition = 1,
    AssignedAt = GETUTCDATE()
WHERE AssignedWorkerId IS NOT NULL
  AND DeletedAt IS NULL
  AND Status IN (0, 1); -- Pending or InProgress
```

---

## Success Criteria

✅ Workers can have multiple tasks in queue
✅ Tasks execute sequentially in assignment order
✅ Cancel button removes tasks from queue
✅ Cancelled tasks can be reassigned
✅ Team filtering shows only relevant tasks
✅ Queue display shows positions and current task
✅ Zero compilation errors
✅ All manual tests pass

---

## Future Enhancements (Out of Scope)

1. Task priority queue (high priority tasks jump ahead)
2. Drag-drop to reorder queue positions
3. Pause/resume task execution
4. Task dependencies (Task B waits for Task A)
5. Batch task assignment (assign multiple tasks at once)
6. Queue analytics (average completion time, throughput)
7. Worker specialization routing (auto-assign based on skills)

---

## Implementation Timeline

**Phase 1**: Data model + migration (~30 min)
**Phase 2**: Service layer (~90 min)
**Phase 3**: UI updates (~60 min)
**Phase 4**: Team filtering (~30 min)
**Testing**: (~60 min)

**Total Estimated Time**: 4-5 hours
