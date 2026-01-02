# Phase 6: AI Companion Brain

## Context Links
- [Main Plan](./plan.md) | [Phase 5: Tasks](./phase-05-task-management.md) | [Phase 7: UI](./phase-07-wpf-ui.md)
- [Claude API Research](./research/researcher-01-zalo-claude-apis.md)

## Overview
| Priority | Status | Est. Hours | Dependencies |
|----------|--------|------------|--------------|
| P1 | Pending | 8-10 | Phase 3, 4, 5 |

Implement AI companion "brain" - proactive behavior, context awareness, personality, and intelligent message generation using Claude API.

## Key Insights (from Research)
- Claude is stateless: must send full context each call
- Use system prompt to define personality
- Cost management: use Haiku for simple tasks, Sonnet for complex
- Prompt caching: 5min TTL, 0.1x cost for cached prompts

## Requirements
- [x] Companion has consistent personality via system prompt
- [x] Context-aware responses using task/schedule data
- [x] Proactive check-ins at scheduled intervals
- [x] Daily summary generation
- [x] Task extraction from natural language messages
- [x] Smart reminder generation based on deadlines

## Architecture

```
┌─────────────────────────────────────────────────────────┐
│                  CompanionBrainService                   │
├─────────────────────────────────────────────────────────┤
│ - ProcessUserMessageAsync(string)   → AI response       │
│ - PerformProactiveCheckInAsync()    → Check-in message  │
│ - GenerateDailySummaryAsync()       → Summary message   │
│ - ExtractTaskFromMessageAsync()     → TaskCreateDto?    │
│ - GenerateReminderAsync(TaskItem)   → Reminder text     │
└─────────────────────────────────────────────────────────┘
         │              │              │
         ▼              ▼              ▼
┌─────────────┐ ┌─────────────┐ ┌─────────────┐
│ IClaudeService│ │ITaskService │ │IScheduleService│
└─────────────┘ └─────────────┘ └─────────────┘
```

## Related Code Files

### Create
| File Path | Purpose |
|-----------|---------|
| `C:\...\Services\Interfaces\ICompanionBrainService.cs` | Brain interface |
| `C:\...\Services\CompanionBrainService.cs` | Brain implementation |
| `C:\...\Services\PromptTemplates.cs` | System prompts |
| `C:\...\Models\Dtos\ConversationContext.cs` | Context DTO |
| `C:\...\Models\Dtos\TaskExtractionResult.cs` | Extraction result |

## System Prompt (Personality)

```csharp
public static class PromptTemplates
{
    public const string CompanionPersonality = """
        You are AICompanion, a friendly and proactive personal assistant.

        Personality traits:
        - Warm, encouraging, but not overly enthusiastic
        - Concise responses (under 100 words unless detailed info requested)
        - Practical and action-oriented
        - Remembers context from conversation
        - Respects user's time and attention

        Current context:
        - Status: {status} (Active/Resting)
        - Pending tasks: {taskCount}
        - Overdue tasks: {overdueCount}
        - Next deadline: {nextDeadline}

        Guidelines:
        - If user mentions a task, confirm you'll track it
        - Suggest breaking large tasks into smaller ones
        - Remind about upcoming deadlines naturally
        - Don't be pushy about productivity
        """;

    public const string TaskExtraction = """
        Extract task information from the user message if present.
        Return JSON with: title, description, category, location, deadline, priority.
        If no task found, return null.
        Categories: Work, Personal, Home, Errand, Health, Finance, Other.
        Priority: Low, Normal, High, Urgent.
        """;
}
```

## Service Implementation

```csharp
public class CompanionBrainService(
    IClaudeService claude,
    ITaskService tasks,
    ICompanionStateService state,
    IMessageService messages,
    ILogger<CompanionBrainService> logger) : ICompanionBrainService
{
    public async Task<string> ProcessUserMessageAsync(string userId, string message)
    {
        // Build context
        var context = await BuildContextAsync();
        var history = await messages.GetRecentMessagesAsync(userId, limit: 10);

        // Check for task extraction
        var extractedTask = await TryExtractTaskAsync(message);
        if (extractedTask != null)
        {
            await tasks.CreateTaskAsync(extractedTask);
            logger.LogInformation("Extracted task: {Title}", extractedTask.Title);
        }

        // Generate response
        var systemPrompt = FormatSystemPrompt(context);
        var response = await claude.GetCompletionAsync(systemPrompt, history);

        // Store messages
        await messages.StoreMessageAsync(userId, message, isFromUser: true);
        await messages.StoreMessageAsync(userId, response, isFromUser: false);

        return response;
    }

    public async Task<string> PerformProactiveCheckInAsync()
    {
        var overdue = await tasks.GetOverdueTasksAsync();
        var upcoming = await tasks.GetUpcomingTasksAsync(TimeSpan.FromHours(24));

        var prompt = $"""
            Generate a brief, friendly check-in message.
            Overdue tasks: {overdue.Count}
            Tasks due in 24h: {upcoming.Count}
            Be helpful but not annoying. Max 50 words.
            """;

        return await claude.GetSimpleResponseAsync(prompt);
    }

    public async Task<string> GenerateDailySummaryAsync()
    {
        var pendingTasks = await tasks.GetTasksForAISummaryAsync();
        var completedToday = await tasks.GetCompletedTodayAsync();

        var prompt = $"""
            Generate a brief daily summary.
            Completed today: {completedToday.Count}
            Still pending: {pendingTasks.Count}
            Overdue: {pendingTasks.Count(t => t.Deadline < DateTime.UtcNow)}

            Be encouraging, highlight achievements, mention priorities for tomorrow.
            Max 100 words.
            """;

        return await claude.GetSimpleResponseAsync(prompt);
    }

    private async Task<TaskCreateDto?> TryExtractTaskAsync(string message)
    {
        var prompt = PromptTemplates.TaskExtraction + "\n\nMessage: " + message;
        var result = await claude.GetSimpleResponseAsync(prompt);

        try
        {
            return JsonSerializer.Deserialize<TaskCreateDto>(result);
        }
        catch
        {
            return null;
        }
    }
}
```

## Implementation Steps

1. Create `ICompanionBrainService` interface
2. Define system prompts in `PromptTemplates.cs`
3. Implement `BuildContextAsync` to gather task/schedule data
4. Implement `ProcessUserMessageAsync` for message handling
5. Implement `TryExtractTaskAsync` for task extraction
6. Implement `PerformProactiveCheckInAsync` for scheduled check-ins
7. Implement `GenerateDailySummaryAsync` for daily summaries
8. Implement `GenerateReminderAsync` for deadline reminders
9. Register service in DI
10. Test with sample conversations

## Todo List
- [ ] Create ICompanionBrainService interface
- [ ] Create PromptTemplates.cs
- [ ] Implement BuildContextAsync
- [ ] Implement ProcessUserMessageAsync
- [ ] Implement TryExtractTaskAsync
- [ ] Implement PerformProactiveCheckInAsync
- [ ] Implement GenerateDailySummaryAsync
- [ ] Implement GenerateReminderAsync
- [ ] Register in DI
- [ ] Test with sample conversations

## Success Criteria
- Consistent personality across responses
- Task extraction from natural language works
- Proactive check-ins are helpful not annoying
- Daily summaries are concise and actionable
- Context maintained across conversation

## Risk Assessment
| Risk | Likelihood | Impact | Mitigation |
|------|------------|--------|------------|
| API cost overrun | Medium | Medium | Use Haiku for simple tasks |
| Inconsistent personality | Medium | Low | Strong system prompt |
| Task extraction errors | Medium | Medium | Validate JSON, fallback |
| Context token overflow | Low | Medium | Sliding window, summarize |

## Security Considerations
- Don't include sensitive data in prompts
- Sanitize user input before Claude
- Don't expose API keys in logs
- Rate limit API calls per user

## Unresolved Questions
1. What model to use: Sonnet vs Haiku for different tasks?
2. How many messages to keep in conversation history?
3. Should task extraction require user confirmation?

## Next Steps
After completion: Proceed to [Phase 7: WPF UI](./phase-07-wpf-ui.md)
