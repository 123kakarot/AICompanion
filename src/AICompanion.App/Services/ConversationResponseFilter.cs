using AICompanion.App.Models;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Services;

/// <summary>
/// Intelligent filter that decides which AI workers should respond to a message.
/// Minimizes token usage by only having relevant workers respond.
/// </summary>
public class ConversationResponseFilter
{
    private readonly ILogger<ConversationResponseFilter> _logger;

    public ConversationResponseFilter(ILogger<ConversationResponseFilter> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Determine if a worker should respond to a message.
    /// Only returns true when the worker is explicitly mentioned or highly relevant.
    /// </summary>
    public bool ShouldRespond(
        AiWorker worker,
        ConversationMessage message,
        ConversationThread thread,
        List<ConversationMessage> recentMessages)
    {
        // 1. Direct Mention - Always respond when explicitly mentioned
        if (IsDirectlyMentioned(worker, message.Content))
        {
            _logger.LogInformation("Worker {WorkerId} mentioned directly - should respond",
                worker.WorkerId);
            return true;
        }

        // 2. Question Directed at Worker's Expertise
        if (IsRelevantToExpertise(worker, message.Content))
        {
            _logger.LogInformation("Worker {WorkerId} has relevant expertise - should respond",
                worker.WorkerId);
            return true;
        }

        // 3. Thread Participant - Only respond every 3rd message to avoid spam
        if (IsThreadParticipant(worker, recentMessages))
        {
            var messagesSinceLastResponse = GetMessagesSinceLastResponse(worker, recentMessages);
            if (messagesSinceLastResponse >= 3)
            {
                _logger.LogInformation("Worker {WorkerId} is participant and 3+ messages passed - should respond",
                    worker.WorkerId);
                return true;
            }
        }

        // 4. Team Leader - Responds to team decisions
        if (worker.IsLeader && IsTeamDecisionPoint(message.Content, thread.TeamName))
        {
            _logger.LogInformation("Worker {WorkerId} is team leader at decision point - should respond",
                worker.WorkerId);
            return true;
        }

        // 5. Task Assignment - Respond if task is mentioned and worker is assigned
        if (worker.AssignedTaskId.HasValue && IsTaskMentioned(message.Content, thread.TaskId))
        {
            _logger.LogInformation("Worker {WorkerId} has assigned task mentioned - should respond",
                worker.WorkerId);
            return true;
        }

        _logger.LogDebug("Worker {WorkerId} should NOT respond - not relevant",
            worker.WorkerId);
        return false;
    }

    /// <summary>
    /// Check if worker is directly mentioned (@AI_001 or "AI_001").
    /// </summary>
    private bool IsDirectlyMentioned(AiWorker worker, string messageContent)
    {
        var patterns = new[]
        {
            $"@{worker.WorkerId}",
            worker.WorkerId,
            $"@{worker.Name}",
            worker.Name
        };

        return patterns.Any(pattern =>
            messageContent.Contains(pattern, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Check if message content relates to worker's skills/team.
    /// </summary>
    private bool IsRelevantToExpertise(AiWorker worker, string messageContent)
    {
        var lowerContent = messageContent.ToLower();

        // Check team relevance
        if (!string.IsNullOrEmpty(worker.TeamName))
        {
            if (worker.TeamName.Contains("Backend", StringComparison.OrdinalIgnoreCase))
            {
                if (lowerContent.Contains("database") ||
                    lowerContent.Contains("api") ||
                    lowerContent.Contains("server") ||
                    lowerContent.Contains("backend"))
                {
                    return true;
                }
            }
            else if (worker.TeamName.Contains("Frontend", StringComparison.OrdinalIgnoreCase))
            {
                if (lowerContent.Contains("ui") ||
                    lowerContent.Contains("frontend") ||
                    lowerContent.Contains("component") ||
                    lowerContent.Contains("design"))
                {
                    return true;
                }
            }
            else if (worker.TeamName.Contains("Full-Stack", StringComparison.OrdinalIgnoreCase))
            {
                if (lowerContent.Contains("architecture") ||
                    lowerContent.Contains("integration") ||
                    lowerContent.Contains("full-stack"))
                {
                    return true;
                }
            }
        }

        // Check if it's a question (workers with expertise should answer questions)
        if (messageContent.Contains("?") &&
            (lowerContent.Contains("how") ||
             lowerContent.Contains("what") ||
             lowerContent.Contains("why")))
        {
            // Only respond to questions if they contain relevant keywords
            return false; // Let direct mentions handle questions
        }

        return false;
    }

    /// <summary>
    /// Check if worker has participated in the conversation.
    /// </summary>
    private bool IsThreadParticipant(AiWorker worker, List<ConversationMessage> messages)
    {
        return messages.Any(m => m.SenderWorkerId == worker.Id);
    }

    /// <summary>
    /// Get number of messages since worker's last response.
    /// </summary>
    private int GetMessagesSinceLastResponse(AiWorker worker, List<ConversationMessage> messages)
    {
        var lastResponse = messages
            .Where(m => m.SenderWorkerId == worker.Id)
            .OrderByDescending(m => m.CreatedAt)
            .FirstOrDefault();

        if (lastResponse == null)
            return int.MaxValue;

        return messages.Count(m => m.CreatedAt > lastResponse.CreatedAt);
    }

    /// <summary>
    /// Check if message indicates a decision point for the team.
    /// </summary>
    private bool IsTeamDecisionPoint(string messageContent, string? teamName)
    {
        if (string.IsNullOrEmpty(teamName))
            return false;

        var lowerContent = messageContent.ToLower();

        return lowerContent.Contains("should we") ||
               lowerContent.Contains("what do you think") ||
               lowerContent.Contains("decision") ||
               lowerContent.Contains("approve") ||
               lowerContent.Contains("agree");
    }

    /// <summary>
    /// Check if task is mentioned in the message.
    /// </summary>
    private bool IsTaskMentioned(string messageContent, int? taskId)
    {
        if (!taskId.HasValue)
            return false;

        var lowerContent = messageContent.ToLower();

        return lowerContent.Contains("task") ||
               lowerContent.Contains($"task-{taskId}") ||
               lowerContent.Contains($"#{taskId}");
    }

    /// <summary>
    /// Get recommended workers who should respond to a message.
    /// Returns at most 2 workers to minimize token usage.
    /// </summary>
    public List<AiWorker> GetRespondingWorkers(
        ConversationMessage message,
        ConversationThread thread,
        List<AiWorker> availableWorkers,
        List<ConversationMessage> recentMessages)
    {
        var respondingWorkers = new List<AiWorker>();

        foreach (var worker in availableWorkers)
        {
            // Don't respond to own message
            if (worker.Id == message.SenderWorkerId)
                continue;

            if (ShouldRespond(worker, message, thread, recentMessages))
            {
                respondingWorkers.Add(worker);

                // Limit to 2 workers maximum to control token usage
                if (respondingWorkers.Count >= 2)
                    break;
            }
        }

        _logger.LogInformation("Selected {Count} workers to respond to message {MessageId}",
            respondingWorkers.Count, message.Id);

        return respondingWorkers;
    }
}
