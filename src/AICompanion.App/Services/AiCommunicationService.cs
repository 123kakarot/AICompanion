using AICompanion.App.Data;
using AICompanion.App.Models;
using AICompanion.App.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Services;

/// <summary>
/// Service for managing inter-AI worker communication, skill matching, and task delegation.
/// </summary>
public class AiCommunicationService : IAiCommunicationService
{
    private readonly AppDbContext _context;
    private readonly ILogger<AiCommunicationService> _logger;

    public AiCommunicationService(AppDbContext context, ILogger<AiCommunicationService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<AiCommunication> SendMessageAsync(int fromWorkerId, int? toWorkerId, string messageType,
        string content, int? taskId = null, int? capabilityScore = null)
    {
        try
        {
            var communication = new AiCommunication
            {
                FromWorkerId = fromWorkerId,
                ToWorkerId = toWorkerId,
                MessageType = messageType,
                Content = content,
                TaskId = taskId,
                CapabilityScore = capabilityScore,
                IsRead = false
            };

            _context.AiCommunications.Add(communication);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Message sent from Worker {From} to Worker {To}: {Type}",
                fromWorkerId, toWorkerId?.ToString() ?? "ALL", messageType);

            return communication;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending message from Worker {From}", fromWorkerId);
            throw;
        }
    }

    public async Task<IEnumerable<AiCommunication>> GetMessagesForWorkerAsync(int workerId, bool unreadOnly = false)
    {
        try
        {
            var query = _context.AiCommunications
                .Include(c => c.FromWorker)
                .Include(c => c.Task)
                .Where(c => c.ToWorkerId == workerId || c.ToWorkerId == null); // Include broadcasts

            if (unreadOnly)
                query = query.Where(c => !c.IsRead);

            return await query
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving messages for Worker {WorkerId}", workerId);
            throw;
        }
    }

    public async Task<IEnumerable<AiCommunication>> GetMessagesSentByWorkerAsync(int workerId)
    {
        try
        {
            return await _context.AiCommunications
                .Include(c => c.ToWorker)
                .Include(c => c.Task)
                .Where(c => c.FromWorkerId == workerId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving sent messages for Worker {WorkerId}", workerId);
            throw;
        }
    }

    public async Task<IEnumerable<AiCommunication>> GetTaskCommunicationsAsync(int taskId)
    {
        try
        {
            return await _context.AiCommunications
                .Include(c => c.FromWorker)
                .Include(c => c.ToWorker)
                .Where(c => c.TaskId == taskId)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving communications for Task {TaskId}", taskId);
            throw;
        }
    }

    public async Task<bool> MarkAsReadAsync(int communicationId)
    {
        try
        {
            var communication = await _context.AiCommunications.FindAsync(communicationId);
            if (communication == null)
                return false;

            communication.IsRead = true;
            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error marking communication {Id} as read", communicationId);
            throw;
        }
    }

    public async Task<IEnumerable<AiCommunication>> BroadcastTaskOfferAsync(int leaderWorkerId, int taskId, string taskDescription)
    {
        try
        {
            var leader = await _context.AiWorkers
                .Include(w => w.TeamMembers)
                .FirstOrDefaultAsync(w => w.Id == leaderWorkerId);

            if (leader == null || !leader.IsLeader)
            {
                _logger.LogWarning("Worker {WorkerId} is not a valid team leader", leaderWorkerId);
                return Enumerable.Empty<AiCommunication>();
            }

            // Broadcast to all team members
            var broadcast = await SendMessageAsync(
                leaderWorkerId,
                null, // Broadcast
                "TaskOffer",
                $"New task available: {taskDescription}. Who can handle this?",
                taskId
            );

            _logger.LogInformation("Leader {LeaderId} broadcasted task {TaskId} to team {TeamName}",
                leaderWorkerId, taskId, leader.TeamName);

            return new[] { broadcast };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error broadcasting task offer from Leader {LeaderId}", leaderWorkerId);
            throw;
        }
    }

    public async Task<int> CalculateCapabilityScoreAsync(int workerId, int taskId)
    {
        try
        {
            var worker = await _context.AiWorkers.FindAsync(workerId);
            if (worker == null)
                return 0;

            // Get worker skills
            var workerSkills = await _context.AiSkills
                .Where(s => s.WorkerId == workerId)
                .ToListAsync();

            // Get task requirements
            var taskRequirements = await _context.TaskRequirements
                .Where(r => r.TaskId == taskId)
                .ToListAsync();

            if (!taskRequirements.Any())
            {
                // No specific requirements - base score on general factors
                return CalculateGeneralScore(worker);
            }

            // Calculate weighted skill match score
            double totalScore = 0;
            double totalWeight = 0;

            foreach (var requirement in taskRequirements)
            {
                var skill = workerSkills.FirstOrDefault(s =>
                    s.SkillName.Equals(requirement.RequiredSkill, StringComparison.OrdinalIgnoreCase));

                if (skill != null && skill.ProficiencyLevel >= requirement.MinimumProficiency)
                {
                    // Proficiency score (0-10) normalized to 0-1
                    double proficiencyScore = skill.ProficiencyLevel / 10.0;

                    // Success rate score (0-100) normalized to 0-1
                    double successScore = (double)skill.SuccessRate / 100.0;

                    // Combined skill score (weighted average)
                    double skillScore = (proficiencyScore * 0.6) + (successScore * 0.4);

                    totalScore += skillScore * requirement.Weight;
                    totalWeight += requirement.Weight;
                }
                else
                {
                    // Missing or insufficient skill - penalize
                    totalWeight += requirement.Weight;
                }
            }

            // Skill match score (0-100)
            double skillMatchScore = totalWeight > 0 ? (totalScore / totalWeight) * 100 : 0;

            // Energy factor (0-1)
            double energyFactor = worker.EnergyLevel / 100.0;

            // Workload factor (0-1) - lower is better
            double workloadFactor = worker.Status == "Available" ? 1.0 : 0.5;

            // Final capability score (0-100)
            int capabilityScore = (int)((skillMatchScore * 0.6) + (energyFactor * 100 * 0.3) + (workloadFactor * 100 * 0.1));

            _logger.LogInformation("Calculated capability score for Worker {WorkerId} on Task {TaskId}: {Score}",
                workerId, taskId, capabilityScore);

            return Math.Clamp(capabilityScore, 0, 100);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating capability score for Worker {WorkerId}", workerId);
            return 0;
        }
    }

    private int CalculateGeneralScore(AiWorker worker)
    {
        // Base score on energy and availability
        int energyScore = worker.EnergyLevel;
        int availabilityScore = worker.Status == "Available" ? 100 : 50;

        return (energyScore + availabilityScore) / 2;
    }

    public async Task<AiWorker?> GetBestWorkerForTaskAsync(int taskId, int? teamLeaderId = null)
    {
        try
        {
            IQueryable<AiWorker> workersQuery = _context.AiWorkers
                .Where(w => w.Status == "Available" && w.EnergyLevel > 20);

            // If team leader specified, only consider their team members
            if (teamLeaderId.HasValue)
            {
                workersQuery = workersQuery.Where(w => w.LeaderId == teamLeaderId || w.Id == teamLeaderId);
            }

            var availableWorkers = await workersQuery.ToListAsync();

            if (!availableWorkers.Any())
            {
                _logger.LogWarning("No available workers found for Task {TaskId}", taskId);
                return null;
            }

            // Calculate capability scores for all workers
            var workerScores = new List<(AiWorker Worker, int Score)>();
            foreach (var worker in availableWorkers)
            {
                int score = await CalculateCapabilityScoreAsync(worker.Id, taskId);
                workerScores.Add((worker, score));
            }

            // Return worker with highest score
            var best = workerScores.OrderByDescending(ws => ws.Score).FirstOrDefault();

            if (best.Worker != null)
            {
                _logger.LogInformation("Best worker for Task {TaskId}: Worker {WorkerId} with score {Score}",
                    taskId, best.Worker.WorkerId, best.Score);
            }

            return best.Worker;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error finding best worker for Task {TaskId}", taskId);
            throw;
        }
    }

    public async Task<AiSkill> UpsertSkillAsync(int workerId, string skillName, int proficiencyLevel)
    {
        try
        {
            var existingSkill = await _context.AiSkills
                .FirstOrDefaultAsync(s => s.WorkerId == workerId && s.SkillName == skillName);

            if (existingSkill != null)
            {
                existingSkill.ProficiencyLevel = proficiencyLevel;
                _logger.LogInformation("Updated skill {SkillName} for Worker {WorkerId} to level {Level}",
                    skillName, workerId, proficiencyLevel);
            }
            else
            {
                existingSkill = new AiSkill
                {
                    WorkerId = workerId,
                    SkillName = skillName,
                    ProficiencyLevel = proficiencyLevel,
                    TasksCompleted = 0,
                    SuccessRate = 0.00m
                };
                _context.AiSkills.Add(existingSkill);
                _logger.LogInformation("Added skill {SkillName} for Worker {WorkerId} at level {Level}",
                    skillName, workerId, proficiencyLevel);
            }

            await _context.SaveChangesAsync();
            return existingSkill;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error upserting skill for Worker {WorkerId}", workerId);
            throw;
        }
    }

    public async Task<IEnumerable<AiSkill>> GetWorkerSkillsAsync(int workerId)
    {
        try
        {
            return await _context.AiSkills
                .Where(s => s.WorkerId == workerId)
                .OrderByDescending(s => s.ProficiencyLevel)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving skills for Worker {WorkerId}", workerId);
            throw;
        }
    }

    public async Task<TaskRequirement> AddTaskRequirementAsync(int taskId, string requiredSkill,
        int minimumProficiency, int weight = 5)
    {
        try
        {
            var requirement = new TaskRequirement
            {
                TaskId = taskId,
                RequiredSkill = requiredSkill,
                MinimumProficiency = minimumProficiency,
                Weight = weight
            };

            _context.TaskRequirements.Add(requirement);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Added requirement {Skill} (min level {Level}) to Task {TaskId}",
                requiredSkill, minimumProficiency, taskId);

            return requirement;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding requirement to Task {TaskId}", taskId);
            throw;
        }
    }

    public async Task<IEnumerable<TaskRequirement>> GetTaskRequirementsAsync(int taskId)
    {
        try
        {
            return await _context.TaskRequirements
                .Where(r => r.TaskId == taskId)
                .OrderByDescending(r => r.Weight)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving requirements for Task {TaskId}", taskId);
            throw;
        }
    }
}
