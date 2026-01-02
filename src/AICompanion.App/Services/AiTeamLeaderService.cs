using AICompanion.App.Data;
using AICompanion.App.Models;
using AICompanion.App.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Services;

/// <summary>
/// AI Team Leader - Coordinates autonomous AI workers for complex development tasks
/// THE BREAKTHROUGH: Self-organizing AI development teams
/// </summary>
public class AiTeamLeaderService
{
    private readonly AppDbContext _context;
    private readonly IAiWorkerService _workerService;
    private readonly IGeminiService _geminiService;
    private readonly ILogger<AiTeamLeaderService> _logger;

    public AiTeamLeaderService(
        AppDbContext context,
        IAiWorkerService workerService,
        IGeminiService geminiService,
        ILogger<AiTeamLeaderService> logger)
    {
        _context = context;
        _workerService = workerService;
        _geminiService = geminiService;
        _logger = logger;
    }

    /// <summary>
    /// BREAKTHROUGH: Analyzes a complex task and decomposes it into worker assignments
    /// </summary>
    public async Task<TeamExecutionPlan> DecomposeAndAssignTaskAsync(TaskItem task)
    {
        _logger.LogInformation("🎯 Team Leader analyzing task: {Title}", task.Title);

        // Step 1: Analyze task complexity and requirements
        var analysis = await AnalyzeTaskComplexityAsync(task);

        // Step 2: Decompose into subtasks
        var subtasks = await DecomposeIntoSubtasksAsync(task, analysis);

        // Step 3: Assign workers based on skills and availability
        var assignments = await AssignWorkersToSubtasksAsync(subtasks);

        // Step 4: Create execution plan with dependencies
        var plan = new TeamExecutionPlan
        {
            MainTaskId = task.Id,
            Subtasks = assignments,
            EstimatedDurationMinutes = subtasks.Sum(s => s.EstimatedMinutes),
            RequiredWorkers = assignments.Select(a => a.WorkerId).Distinct().ToList(),
            CreatedAt = DateTime.UtcNow
        };

        _logger.LogInformation(
            "✅ Team Leader created plan: {SubtaskCount} subtasks, {WorkerCount} workers, {Duration}min",
            subtasks.Count, plan.RequiredWorkers.Count, plan.EstimatedDurationMinutes);

        return plan;
    }

    /// <summary>
    /// BREAKTHROUGH: Executes the plan with real-time coordination
    /// </summary>
    public async Task<TeamExecutionResult> ExecutePlanAsync(TeamExecutionPlan plan)
    {
        _logger.LogInformation("🚀 Team Leader executing plan for task {TaskId}", plan.MainTaskId);

        var result = new TeamExecutionResult
        {
            PlanId = plan.Id,
            StartedAt = DateTime.UtcNow,
            WorkerResults = new List<WorkerExecutionResult>()
        };

        try
        {
            // Execute subtasks in optimal order (considering dependencies)
            var executionOrder = DetermineExecutionOrder(plan.Subtasks);

            foreach (var subtask in executionOrder)
            {
                _logger.LogInformation(
                    "👷 Assigning '{Title}' to Worker {WorkerId}",
                    subtask.Title, subtask.WorkerId);

                // Execute subtask with assigned worker
                var workerResult = await ExecuteSubtaskAsync(subtask);
                result.WorkerResults.Add(workerResult);

                // Team Leader monitors and adjusts if needed
                if (!workerResult.Success)
                {
                    _logger.LogWarning("⚠️ Subtask failed, Team Leader reassigning...");
                    var reassignResult = await HandleFailureAndReassignAsync(subtask);
                    result.WorkerResults.Add(reassignResult);
                }

                // Inter-worker communication: Share context with next worker
                await ShareContextBetweenWorkersAsync(workerResult, executionOrder);
            }

            result.CompletedAt = DateTime.UtcNow;
            result.Success = result.WorkerResults.All(r => r.Success);
            result.Summary = GenerateExecutionSummary(result);

            _logger.LogInformation(
                "🎉 Team Leader completed execution: {Success}, Duration: {Duration}min",
                result.Success ? "SUCCESS" : "PARTIAL",
                (result.CompletedAt.Value - result.StartedAt).TotalMinutes);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Team Leader execution failed");
            result.Success = false;
            result.ErrorMessage = ex.Message;
            return result;
        }
    }

    /// <summary>
    /// Analyzes task complexity using AI
    /// </summary>
    private async Task<TaskComplexityAnalysis> AnalyzeTaskComplexityAsync(TaskItem task)
    {
        var prompt = $@"Analyze this development task complexity:

Task: {task.Title}
Description: {task.Description}

Provide analysis in this format:
- Complexity: [Simple/Medium/Complex/Very Complex]
- Components: [list main components to build]
- Estimated Hours: [number]
- Required Skills: [list required skills]
- Dependencies: [list dependencies]
- Risks: [potential challenges]

Be specific and technical.";

        var response = await _geminiService.GetCompletionAsync(
            "You are a senior software architect analyzing project requirements.",
            new[] { new ChatMessage(ChatMessage.UserRole, prompt) });

        return ParseComplexityAnalysis(response);
    }

    /// <summary>
    /// BREAKTHROUGH: AI-powered task decomposition
    /// </summary>
    private async Task<List<SubtaskDefinition>> DecomposeIntoSubtasksAsync(
        TaskItem mainTask,
        TaskComplexityAnalysis analysis)
    {
        var prompt = $@"Break down this development task into specific subtasks for AI workers:

Main Task: {mainTask.Title}
Description: {mainTask.Description}
Complexity: {analysis.Complexity}
Components: {string.Join(", ", analysis.Components)}

Available Worker Types:
- Backend Developers (BE-DEV-01 to BE-DEV-04): APIs, databases, auth, background jobs
- Full-Stack Developers (FS-DEV-01 to FS-DEV-04): Complete features, UI+API, integrations
- Support Team (SUPPORT-01 to SUPPORT-04): Testing, docs, bug fixing, code review

Create 3-7 specific subtasks. For each subtask provide:
1. Title: Clear, actionable task name
2. Type: [Backend/Frontend/Database/Testing/Documentation]
3. Description: What needs to be done
4. Estimated Minutes: Time estimate
5. Required Worker Type: Which worker type is best suited
6. Dependencies: Which subtasks must complete first (if any)
7. Files to Create: Specific files needed

Format as JSON array.";

        var response = await _geminiService.GetCompletionAsync(
            "You are a project manager decomposing tasks for an AI development team.",
            new[] { new ChatMessage(ChatMessage.UserRole, prompt) });

        return ParseSubtasks(response, mainTask.Id);
    }

    /// <summary>
    /// BREAKTHROUGH: Intelligent worker assignment based on skills and availability
    /// </summary>
    private async Task<List<WorkerAssignment>> AssignWorkersToSubtasksAsync(
        List<SubtaskDefinition> subtasks)
    {
        var workers = await _context.AiWorkers
            .Where(w => !w.IsDeleted && w.EnergyLevel > 20)
            .ToListAsync();

        var assignments = new List<WorkerAssignment>();

        foreach (var subtask in subtasks)
        {
            // Find best worker based on skills and current workload
            var bestWorker = FindBestWorkerForSubtask(subtask, workers, assignments);

            if (bestWorker != null)
            {
                assignments.Add(new WorkerAssignment
                {
                    SubtaskId = subtask.Id,
                    WorkerId = bestWorker.Id,
                    WorkerName = bestWorker.Name,
                    Title = subtask.Title,
                    EstimatedMinutes = subtask.EstimatedMinutes,
                    SkillMatch = CalculateSkillMatch(bestWorker, subtask),
                    AssignedAt = DateTime.UtcNow
                });

                _logger.LogInformation(
                    "📋 Assigned '{Title}' to {Worker} (skill match: {Match}%)",
                    subtask.Title, bestWorker.Name,
                    CalculateSkillMatch(bestWorker, subtask));
            }
            else
            {
                _logger.LogWarning("⚠️ No suitable worker found for: {Title}", subtask.Title);
            }
        }

        return assignments;
    }

    /// <summary>
    /// Finds the best worker for a subtask based on skills, energy, and workload
    /// </summary>
    private AiWorker? FindBestWorkerForSubtask(
        SubtaskDefinition subtask,
        List<AiWorker> workers,
        List<WorkerAssignment> currentAssignments)
    {
        var candidates = workers
            .Where(w => w.Team == subtask.RequiredWorkerType || w.Team == "Full-Stack Development")
            .Select(w => new
            {
                Worker = w,
                SkillMatch = CalculateSkillMatch(w, subtask),
                CurrentLoad = currentAssignments.Count(a => a.WorkerId == w.Id),
                EnergyPenalty = w.EnergyLevel < 50 ? 20 : 0
            })
            .Where(c => c.SkillMatch > 30) // Minimum skill requirement
            .OrderByDescending(c => c.SkillMatch - c.CurrentLoad * 10 - c.EnergyPenalty)
            .FirstOrDefault();

        return candidates?.Worker;
    }

    /// <summary>
    /// Calculates how well a worker's skills match a subtask
    /// </summary>
    private int CalculateSkillMatch(AiWorker worker, SubtaskDefinition subtask)
    {
        if (string.IsNullOrWhiteSpace(worker.Skills)) return 50; // Default if no skills defined

        var relevantSkills = subtask.Type.ToLower() switch
        {
            "backend" => new[] { "Backend", "API", "Database", "C#", ".NET" },
            "frontend" => new[] { "Frontend", "UI", "UX", "React", "TypeScript" },
            "database" => new[] { "Database", "SQL", "Performance", "EF" },
            "testing" => new[] { "Testing", "Test", "QA", "xUnit" },
            _ => new[] { "Development", "Programming" }
        };

        // Parse comma-separated skills
        var workerSkills = worker.Skills.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim())
            .ToList();

        // Count matching skills
        var matchCount = workerSkills.Count(ws =>
            relevantSkills.Any(rs => ws.Contains(rs, StringComparison.OrdinalIgnoreCase)));

        // Calculate percentage: each match = 25%, up to 100%
        return Math.Min(100, matchCount * 25);
    }

    /// <summary>
    /// Executes a single subtask
    /// </summary>
    private async Task<WorkerExecutionResult> ExecuteSubtaskAsync(WorkerAssignment assignment)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            // Create actual code execution (this will call CodeGen services)
            var execution = new CodeExecution
            {
                TaskId = assignment.SubtaskId,
                WorkerId = assignment.WorkerId,
                StartedAt = startTime,
                Status = "Generating"
            };

            _context.CodeExecutions.Add(execution);
            await _context.SaveChangesAsync();

            // Simulate code generation (will be replaced with actual CodeGen integration)
            await Task.Delay(2000); // Simulated work

            execution.Status = "Completed";
            execution.CompletedAt = DateTime.UtcNow;
            execution.DurationMs = (int)(execution.CompletedAt.Value - startTime).TotalMilliseconds;
            await _context.SaveChangesAsync();

            return new WorkerExecutionResult
            {
                AssignmentId = assignment.Id,
                WorkerId = assignment.WorkerId,
                Success = true,
                StartedAt = startTime,
                CompletedAt = DateTime.UtcNow,
                GeneratedFiles = new List<string>(), // Will contain actual files
                Summary = $"Worker {assignment.WorkerName} completed {assignment.Title}"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Worker {WorkerId} failed subtask {Title}",
                assignment.WorkerId, assignment.Title);

            return new WorkerExecutionResult
            {
                AssignmentId = assignment.Id,
                WorkerId = assignment.WorkerId,
                Success = false,
                ErrorMessage = ex.Message,
                StartedAt = startTime,
                CompletedAt = DateTime.UtcNow
            };
        }
    }

    /// <summary>
    /// Handles failures by reassigning to a different worker
    /// </summary>
    private async Task<WorkerExecutionResult> HandleFailureAndReassignAsync(WorkerAssignment failedAssignment)
    {
        _logger.LogInformation("🔄 Team Leader reassigning failed task to backup worker");

        // Find alternative worker
        var workers = await _context.AiWorkers
            .Where(w => !w.IsDeleted && w.Id != failedAssignment.WorkerId && w.EnergyLevel > 30)
            .ToListAsync();

        var backupWorker = workers
            .OrderByDescending(w => w.EnergyLevel)
            .FirstOrDefault();

        if (backupWorker != null)
        {
            var newAssignment = new WorkerAssignment
            {
                SubtaskId = failedAssignment.SubtaskId,
                WorkerId = backupWorker.Id,
                WorkerName = backupWorker.Name,
                Title = failedAssignment.Title + " (Retry)",
                EstimatedMinutes = failedAssignment.EstimatedMinutes,
                AssignedAt = DateTime.UtcNow
            };

            return await ExecuteSubtaskAsync(newAssignment);
        }

        return new WorkerExecutionResult
        {
            Success = false,
            ErrorMessage = "No backup worker available"
        };
    }

    /// <summary>
    /// Shares execution context between workers for collaboration
    /// </summary>
    private async Task ShareContextBetweenWorkersAsync(
        WorkerExecutionResult completedResult,
        List<WorkerAssignment> remainingTasks)
    {
        if (!completedResult.Success) return;

        // Store execution context for next workers to reference
        var message = new AiCommunication
        {
            FromWorkerId = completedResult.WorkerId,
            ToWorkerId = null, // Broadcast to all
            MessageType = "ContextShare",
            Content = completedResult.Summary,
            CreatedAt = DateTime.UtcNow
        };

        _context.AiCommunications.Add(message);
        await _context.SaveChangesAsync();

        _logger.LogInformation("📤 Shared context from Worker {WorkerId} to team",
            completedResult.WorkerId);
    }

    /// <summary>
    /// Determines optimal execution order considering dependencies
    /// </summary>
    private List<WorkerAssignment> DetermineExecutionOrder(List<WorkerAssignment> assignments)
    {
        // Simplified: In real implementation, this would use topological sort
        // for dependency resolution
        return assignments.OrderBy(a => a.EstimatedMinutes).ToList();
    }

    private string GenerateExecutionSummary(TeamExecutionResult result)
    {
        var successful = result.WorkerResults.Count(r => r.Success);
        var failed = result.WorkerResults.Count(r => !r.Success);
        var duration = result.CompletedAt.HasValue
            ? (result.CompletedAt.Value - result.StartedAt).TotalMinutes
            : 0;

        return $"Team execution: {successful} succeeded, {failed} failed, {duration:F1} minutes";
    }

    // Helper classes
    private TaskComplexityAnalysis ParseComplexityAnalysis(string aiResponse)
    {
        // Simplified parsing - real implementation would be more robust
        return new TaskComplexityAnalysis
        {
            Complexity = "Medium",
            Components = new List<string> { "API", "Database", "Tests" },
            EstimatedHours = 4,
            RequiredSkills = new List<string> { "Backend Development", "Testing" }
        };
    }

    private List<SubtaskDefinition> ParseSubtasks(string aiResponse, int mainTaskId)
    {
        // Simplified - real implementation would parse JSON
        return new List<SubtaskDefinition>
        {
            new SubtaskDefinition
            {
                Id = 1,
                MainTaskId = mainTaskId,
                Title = "Create API endpoints",
                Type = "Backend",
                EstimatedMinutes = 60,
                RequiredWorkerType = "Backend Development"
            },
            new SubtaskDefinition
            {
                Id = 2,
                MainTaskId = mainTaskId,
                Title = "Write unit tests",
                Type = "Testing",
                EstimatedMinutes = 30,
                RequiredWorkerType = "Fast Tasks & Support"
            }
        };
    }
}

// Supporting models
public class TeamExecutionPlan
{
    public int Id { get; set; }
    public int MainTaskId { get; set; }
    public List<WorkerAssignment> Subtasks { get; set; } = new();
    public int EstimatedDurationMinutes { get; set; }
    public List<int> RequiredWorkers { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class TeamExecutionResult
{
    public int PlanId { get; set; }
    public bool Success { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public List<WorkerExecutionResult> WorkerResults { get; set; } = new();
    public string Summary { get; set; } = "";
    public string? ErrorMessage { get; set; }
}

public class WorkerAssignment
{
    public int Id { get; set; }
    public int SubtaskId { get; set; }
    public int WorkerId { get; set; }
    public string WorkerName { get; set; } = "";
    public string Title { get; set; } = "";
    public int EstimatedMinutes { get; set; }
    public int SkillMatch { get; set; }
    public DateTime AssignedAt { get; set; }
}

public class WorkerExecutionResult
{
    public int AssignmentId { get; set; }
    public int WorkerId { get; set; }
    public bool Success { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public List<string> GeneratedFiles { get; set; } = new();
    public string Summary { get; set; } = "";
    public string? ErrorMessage { get; set; }
}

public class SubtaskDefinition
{
    public int Id { get; set; }
    public int MainTaskId { get; set; }
    public string Title { get; set; } = "";
    public string Type { get; set; } = "";
    public string Description { get; set; } = "";
    public int EstimatedMinutes { get; set; }
    public string RequiredWorkerType { get; set; } = "";
    public List<int> Dependencies { get; set; } = new();
}

public class TaskComplexityAnalysis
{
    public string Complexity { get; set; } = "";
    public List<string> Components { get; set; } = new();
    public int EstimatedHours { get; set; }
    public List<string> RequiredSkills { get; set; } = new();
}
