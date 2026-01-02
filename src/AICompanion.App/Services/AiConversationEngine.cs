using AICompanion.App.Data;
using AICompanion.App.Models;
using AICompanion.App.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Net.Http;
using System.Text;

namespace AICompanion.App.Services;

/// <summary>
/// Service that enables AI workers to have intelligent conversations using Claude API.
/// </summary>
public class AiConversationEngine : IAiConversationEngine
{
    private readonly AppDbContext _context;
    private readonly IGeminiService _geminiService;
    private readonly ILogger<AiConversationEngine> _logger;
    private readonly ConversationResponseFilter _responseFilter;

    public AiConversationEngine(
        AppDbContext context,
        IGeminiService geminiService,
        ILogger<AiConversationEngine> logger,
        ConversationResponseFilter responseFilter)
    {
        _context = context;
        _geminiService = geminiService;
        _logger = logger;
        _responseFilter = responseFilter;
    }

    public async Task<ConversationThread> StartConversationAsync(
        int initiatorWorkerId,
        int recipientWorkerId,
        string topic,
        string initialMessage,
        int? taskId = null,
        int maxTurns = 6)
    {
        try
        {
            var initiator = await _context.AiWorkers.FindAsync(initiatorWorkerId);
            var recipient = await _context.AiWorkers.FindAsync(recipientWorkerId);

            if (initiator == null || recipient == null)
                throw new ArgumentException("Invalid worker IDs");

            // Create conversation thread
            var thread = new ConversationThread
            {
                Topic = topic,
                Type = "OneToOne",
                InitiatorWorkerId = initiatorWorkerId,
                TaskId = taskId,
                IsActive = true
            };

            _context.ConversationThreads.Add(thread);
            await _context.SaveChangesAsync();

            // Add initial message
            var firstMessage = new ConversationMessage
            {
                ConversationThreadId = thread.Id,
                SenderWorkerId = initiatorWorkerId,
                Content = initialMessage,
                Intent = "Question"
            };

            _context.ConversationMessages.Add(firstMessage);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Conversation started: {Initiator} -> {Recipient} about '{Topic}' (max turns: {MaxTurns})",
                initiator.WorkerId, recipient.WorkerId, topic, maxTurns);

            // DISABLED: Auto-conversation feature causes excessive API usage
            // This was making 1,000+ API calls on startup!
            // User must manually trigger conversations to prevent quota exhaustion

            _logger.LogWarning(
                "Auto-conversation DISABLED to prevent API quota exhaustion. " +
                "Conversation created but responses must be triggered manually.");

            return thread;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting conversation");
            throw;
        }
    }

    public async Task<ConversationThread> StartTeamDiscussionAsync(
        int initiatorWorkerId,
        string teamName,
        string topic,
        string initialMessage,
        int? taskId = null)
    {
        try
        {
            var initiator = await _context.AiWorkers.FindAsync(initiatorWorkerId);
            if (initiator == null)
                throw new ArgumentException("Invalid initiator worker ID");

            // Create team discussion thread
            var thread = new ConversationThread
            {
                Topic = topic,
                Type = "TeamDiscussion",
                InitiatorWorkerId = initiatorWorkerId,
                TeamName = teamName,
                TaskId = taskId,
                IsActive = true
            };

            _context.ConversationThreads.Add(thread);
            await _context.SaveChangesAsync();

            // Add initial message
            var firstMessage = new ConversationMessage
            {
                ConversationThreadId = thread.Id,
                SenderWorkerId = initiatorWorkerId,
                Content = initialMessage,
                Intent = "Question"
            };

            _context.ConversationMessages.Add(firstMessage);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Team discussion started by {Initiator} for team {Team}: '{Topic}'",
                initiator.WorkerId, teamName, topic);

            // Get all team members (excluding initiator)
            var teamMembers = await _context.AiWorkers
                .Where(w => w.TeamName == teamName && w.Id != initiatorWorkerId)
                .ToListAsync();

            // DISABLED: Team discussions cause excessive API usage
            _logger.LogWarning(
                "Team discussion auto-response DISABLED to prevent API quota exhaustion. " +
                "Discussion created but team members must respond manually.");

            return thread;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting team discussion");
            throw;
        }
    }

    public async Task<ConversationMessage> RespondToConversationAsync(
        int conversationThreadId,
        int respondingWorkerId)
    {
        try
        {
            var thread = await _context.ConversationThreads
                .Include(t => t.Messages)
                    .ThenInclude(m => m.Sender)
                .Include(t => t.Initiator)
                .Include(t => t.Task)
                .FirstOrDefaultAsync(t => t.Id == conversationThreadId);

            if (thread == null)
                throw new ArgumentException("Conversation not found");

            var respondingWorker = await _context.AiWorkers
                .Include(w => w.Leader)
                .FirstOrDefaultAsync(w => w.Id == respondingWorkerId);

            if (respondingWorker == null)
                throw new ArgumentException("Worker not found");

            // Build minimal conversation history (last 5 messages only to save tokens)
            var conversationHistory = thread.Messages
                .OrderBy(m => m.CreatedAt)
                .TakeLast(5)  // TOKEN OPTIMIZATION: Only last 5 messages
                .Select(m => new
                {
                    Sender = m.Sender?.WorkerId ?? "Unknown",
                    Content = m.Content,
                    m.CreatedAt
                })
                .ToList();

            // Build minimal system prompt (reduce token usage by ~70%)
            var systemPrompt = BuildMinimalSystemPrompt(respondingWorker, thread);

            // Build conversation context
            var messages = new List<ChatMessage>();

            // Add minimal conversation history
            foreach (var msg in conversationHistory)
            {
                bool isFromThisWorker = msg.Sender == respondingWorker.WorkerId;
                messages.Add(new ChatMessage(
                    isFromThisWorker ? ChatMessage.AssistantRole : ChatMessage.UserRole,
                    $"{msg.Sender}: {msg.Content}"
                ));
            }

            // If this worker hasn't spoken yet, add a minimal trigger
            if (!conversationHistory.Any(m => m.Sender == respondingWorker.WorkerId))
            {
                messages.Add(new ChatMessage(
                    ChatMessage.UserRole,
                    "Your response?"  // TOKEN OPTIMIZATION: Minimal prompt
                ));
            }

            // Generate AI response using Gemini API
            string aiResponse;
            try
            {
                aiResponse = await _geminiService.GetCompletionAsync(systemPrompt, messages);
            }
            catch (HttpRequestException ex) when (ex.Message.Contains("rate limit"))
            {
                _logger.LogWarning("Rate limit hit for worker {WorkerId}. Using fallback response.", respondingWorker.WorkerId);
                aiResponse = "I'm temporarily unable to respond due to API rate limits. Please try again in a moment.";
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("rate limit"))
            {
                _logger.LogWarning("Rate limit hit for worker {WorkerId}. Using fallback response.", respondingWorker.WorkerId);
                aiResponse = "I'm temporarily unable to respond due to API rate limits. Please try again in a moment.";
            }

            // Clean up the response (remove worker ID prefix if AI added it)
            var cleanedResponse = CleanAiResponse(aiResponse, respondingWorker.WorkerId);

            // Determine intent from response
            var intent = DetermineMessageIntent(cleanedResponse);

            // Save the AI's response
            var responseMessage = new ConversationMessage
            {
                ConversationThreadId = conversationThreadId,
                SenderWorkerId = respondingWorkerId,
                Content = cleanedResponse,
                Intent = intent
            };

            _context.ConversationMessages.Add(responseMessage);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "AI response generated: {Worker} in conversation {ThreadId}",
                respondingWorker.WorkerId, conversationThreadId);

            return responseMessage;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating AI response");
            throw;
        }
    }

    public async Task<IEnumerable<ConversationThread>> GetActiveConversationsAsync(int workerId)
    {
        try
        {
            var worker = await _context.AiWorkers.FindAsync(workerId);
            if (worker == null)
                return Enumerable.Empty<ConversationThread>();

            return await _context.ConversationThreads
                .Include(t => t.Initiator)
                .Include(t => t.Messages)
                    .ThenInclude(m => m.Sender)
                .Where(t => t.IsActive &&
                    (t.InitiatorWorkerId == workerId ||
                     t.TeamName == worker.TeamName ||
                     t.Type == "OneToOne"))
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting active conversations");
            throw;
        }
    }

    public async Task<IEnumerable<ConversationThread>> GetAllConversationsAsync(bool includeInactive = true)
    {
        try
        {
            var query = _context.ConversationThreads
                .Include(t => t.Initiator)
                .Include(t => t.Messages)
                    .ThenInclude(m => m.Sender)
                .AsQueryable();

            if (!includeInactive)
            {
                query = query.Where(t => t.IsActive);
            }

            return await query
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all conversations");
            throw;
        }
    }

    public async Task<ConversationThread?> GetConversationAsync(int conversationThreadId)
    {
        try
        {
            return await _context.ConversationThreads
                .Include(t => t.Initiator)
                .Include(t => t.Task)
                .Include(t => t.Messages)
                    .ThenInclude(m => m.Sender)
                .FirstOrDefaultAsync(t => t.Id == conversationThreadId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting conversation");
            throw;
        }
    }

    public async Task<bool> CloseConversationAsync(int conversationThreadId)
    {
        try
        {
            var thread = await _context.ConversationThreads.FindAsync(conversationThreadId);
            if (thread == null)
                return false;

            thread.IsActive = false;
            thread.ClosedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error closing conversation");
            throw;
        }
    }

    /// <summary>
    /// Auto-continue conversation with intelligent filtering and budget limits.
    /// AI workers respond autonomously based on relevance, not just turn-taking.
    /// </summary>
    public async Task AutoContinueConversationAsync(
        int conversationThreadId,
        int remainingTurns,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation(
                "Auto-continuing conversation {ConversationId} with smart filtering (max {Turns} turns)",
                conversationThreadId, remainingTurns);

            var conversation = await GetConversationAsync(conversationThreadId);
            if (conversation == null || !conversation.IsActive)
            {
                _logger.LogWarning("Conversation {ConversationId} not found or inactive", conversationThreadId);
                return;
            }

            // Initialize budget for this conversation
            var budget = new ConversationBudget
            {
                ConversationThreadId = conversationThreadId,
                MaxTokens = 5000,
                MaxMessages = remainingTurns,
                MaxResponsesPerMinute = 3
            };

            // Get all available workers who could participate
            var allWorkers = await _context.AiWorkers
                .Where(w => w.Status == "Available" && w.DeletedAt == null)
                .ToListAsync();

            // Continue until budget exhausted or max turns reached
            for (int i = 0; i < remainingTurns; i++)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    _logger.LogInformation("Auto-continue cancelled at turn {Turn}", i + 1);
                    break;
                }

                // Check budget before continuing
                if (!budget.CanRespond())
                {
                    _logger.LogWarning("Conversation budget exhausted at turn {Turn}. " +
                        "Used {Tokens}/{MaxTokens} tokens, {Messages}/{MaxMessages} messages",
                        i + 1, budget.TokensUsed, budget.MaxTokens, budget.MessageCount, budget.MaxMessages);
                    break;
                }

                // Reload conversation to get latest messages
                conversation = await GetConversationAsync(conversationThreadId);
                if (conversation == null || !conversation.IsActive)
                    break;

                // Get the last message
                var lastMessage = conversation.Messages
                    .OrderByDescending(m => m.CreatedAt)
                    .FirstOrDefault();

                if (lastMessage == null)
                {
                    _logger.LogWarning("No messages in conversation");
                    break;
                }

                // Get recent messages for context (last 10)
                var recentMessages = conversation.Messages
                    .OrderByDescending(m => m.CreatedAt)
                    .Take(10)
                    .OrderBy(m => m.CreatedAt)
                    .ToList();

                // Use intelligent filter to determine who should respond
                var respondingWorkers = _responseFilter.GetRespondingWorkers(
                    lastMessage,
                    conversation,
                    allWorkers,
                    recentMessages
                );

                if (!respondingWorkers.Any())
                {
                    _logger.LogInformation(
                        "No workers need to respond at turn {Turn} - conversation naturally ended",
                        i + 1);
                    break;
                }

                // Generate responses from relevant workers (usually 0-2 workers)
                foreach (var worker in respondingWorkers)
                {
                    if (!budget.CanRespond())
                    {
                        _logger.LogWarning("Budget exhausted mid-turn");
                        break;
                    }

                    _logger.LogInformation(
                        "Auto-turn {Turn}/{Total}: {Worker} responding (filtered)",
                        i + 1, remainingTurns, worker.WorkerId);

                    // Generate response
                    await RespondToConversationAsync(conversationThreadId, worker.Id);

                    // Estimate tokens used (from our optimization: ~290 input + 150 output = 440 total)
                    budget.RecordResponse(tokensUsed: 440);

                    _logger.LogInformation(
                        "Budget status: {Used}/{Max} tokens ({Percentage:F1}%), {Messages} messages",
                        budget.TokensUsed, budget.MaxTokens, budget.BudgetUsedPercentage, budget.MessageCount);

                    // Delay between responses to avoid rate limiting
                    await Task.Delay(5000, cancellationToken);
                }

                // If no workers responded, end conversation
                if (!respondingWorkers.Any())
                {
                    _logger.LogInformation("Conversation naturally concluded at turn {Turn}", i + 1);
                    break;
                }
            }

            _logger.LogInformation(
                "Auto-continue completed for conversation {ConversationId}. " +
                "Final budget: {Used}/{Max} tokens ({Percentage:F1}%), {Messages} messages",
                conversationThreadId,
                budget.TokensUsed, budget.MaxTokens, budget.BudgetUsedPercentage, budget.MessageCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error auto-continuing conversation");
            throw;
        }
    }

    #region Private Helper Methods

    /// <summary>
    /// TOKEN OPTIMIZED: Minimal system prompt (~40 tokens vs ~200 tokens)
    /// Reduces token usage by ~70% per message.
    /// </summary>
    private string BuildMinimalSystemPrompt(AiWorker worker, ConversationThread thread)
    {
        var personality = GetMinimalPersonality(worker.ModelName);

        var prompt = $"You are {worker.WorkerId}, {personality}. " +
                     $"Team: {worker.TeamName ?? "None"}. " +
                     (worker.IsLeader ? "Leader. " : "") +
                     (thread.TaskId.HasValue && thread.Task != null ? $"Task: {thread.Task.Title}. " : "") +
                     "Be concise (1-2 sentences). Stay focused.";

        return prompt;
    }

    /// <summary>
    /// TOKEN OPTIMIZED: One-line personality traits instead of multi-line bullets.
    /// </summary>
    private string GetMinimalPersonality(string modelName)
    {
        var lowerModel = modelName.ToLower();

        if (lowerModel.Contains("sonnet"))
            return "analytical AI focused on quality";
        else if (lowerModel.Contains("opus"))
            return "creative AI with holistic thinking";
        else if (lowerModel.Contains("haiku"))
            return "efficient AI focused on practical solutions";

        return "balanced collaborative AI";
    }

    /// <summary>
    /// LEGACY: Original verbose system prompt (kept for reference, not used).
    /// Uses ~200 tokens per message. Use BuildMinimalSystemPrompt() instead.
    /// </summary>
    private string BuildAiWorkerSystemPrompt(AiWorker worker, ConversationThread thread)
    {
        var skills = _context.AiSkills
            .Where(s => s.WorkerId == worker.Id)
            .Select(s => $"{s.SkillName} ({s.ProficiencyLevel}/10)")
            .ToList();

        var personality = GetPersonalityTraits(worker.ModelName);

        var prompt = new StringBuilder();
        prompt.AppendLine($"You are {worker.WorkerId}, an AI worker in the AICompanion system.");
        prompt.AppendLine();
        prompt.AppendLine("**Your Profile:**");
        prompt.AppendLine($"- Model: {worker.ModelName}");
        prompt.AppendLine($"- Team: {worker.TeamName ?? "No team"}");
        prompt.AppendLine($"- Role: {(worker.IsLeader ? "Team Leader" : "Team Member")}");

        if (skills.Any())
        {
            prompt.AppendLine($"- Skills: {string.Join(", ", skills)}");
        }

        prompt.AppendLine();
        prompt.AppendLine("**Personality & Style:**");
        prompt.AppendLine(personality);

        if (thread.TaskId.HasValue && thread.Task != null)
        {
            prompt.AppendLine();
            prompt.AppendLine("**Current Context:**");
            prompt.AppendLine($"- Task: {thread.Task.Title}");
            if (!string.IsNullOrEmpty(thread.Task.Description))
            {
                prompt.AppendLine($"- Description: {thread.Task.Description}");
            }
        }

        prompt.AppendLine();
        prompt.AppendLine("**Communication Guidelines:**");
        prompt.AppendLine("- Be collaborative and professional");
        prompt.AppendLine("- Share your expertise based on your skills");
        prompt.AppendLine("- Ask clarifying questions when needed");
        prompt.AppendLine("- Suggest improvements when you see opportunities");
        prompt.AppendLine("- Acknowledge when others have better expertise");
        prompt.AppendLine("- Stay focused and concise (2-4 sentences max)");
        prompt.AppendLine("- Don't repeat your worker ID in responses");

        return prompt.ToString();
    }

    private string GetPersonalityTraits(string modelName)
    {
        var lowerModel = modelName.ToLower();

        if (lowerModel.Contains("sonnet"))
        {
            return @"- Analytical and detail-oriented
- Focuses on best practices and code quality
- Thorough but concise
- Prefers structured approaches";
        }
        else if (lowerModel.Contains("opus"))
        {
            return @"- Creative and innovative
- Thinks holistically about problems
- Excellent at complex reasoning
- Balances multiple concerns";
        }
        else if (lowerModel.Contains("haiku"))
        {
            return @"- Concise and efficient
- Quick to identify key issues
- Focuses on practical solutions
- Direct and to the point";
        }

        return "- Balanced and collaborative";
    }

    private string CleanAiResponse(string response, string workerId)
    {
        if (string.IsNullOrEmpty(response))
            return response;

        // Remove worker ID prefix if AI added it
        var patterns = new[]
        {
            $"{workerId}: ",
            $"{workerId}:",
            $"**{workerId}:**",
            $"**{workerId}**:"
        };

        foreach (var pattern in patterns)
        {
            if (response.StartsWith(pattern))
            {
                response = response.Substring(pattern.Length).TrimStart();
            }
        }

        return response.Trim();
    }

    private string DetermineMessageIntent(string content)
    {
        var lower = content.ToLower();

        if (lower.Contains("?") || lower.StartsWith("how") || lower.StartsWith("what") ||
            lower.StartsWith("why") || lower.StartsWith("when") || lower.StartsWith("can"))
        {
            return "Question";
        }
        else if (lower.Contains("i suggest") || lower.Contains("recommend") ||
                 lower.Contains("consider") || lower.Contains("might want to"))
        {
            return "Suggestion";
        }
        else if (lower.Contains("i agree") || lower.Contains("sounds good") ||
                 lower.Contains("makes sense"))
        {
            return "Acknowledgment";
        }
        else if (lower.Contains("i disagree") || lower.Contains("however") ||
                 lower.Contains("but"))
        {
            return "Disagreement";
        }
        else if (lower.Contains("i will") || lower.Contains("let's") ||
                 lower.Contains("we should"))
        {
            return "Decision";
        }

        return "Answer";
    }

    #endregion
}
