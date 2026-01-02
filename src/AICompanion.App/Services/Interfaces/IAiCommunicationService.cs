using AICompanion.App.Models;

namespace AICompanion.App.Services.Interfaces;

/// <summary>
/// Service for managing inter-AI worker communication and collaboration.
/// </summary>
public interface IAiCommunicationService
{
    /// <summary>
    /// Send a message from one AI worker to another (or broadcast).
    /// </summary>
    Task<AiCommunication> SendMessageAsync(int fromWorkerId, int? toWorkerId, string messageType, string content, int? taskId = null, int? capabilityScore = null);

    /// <summary>
    /// Get all messages for a specific worker (inbox).
    /// </summary>
    Task<IEnumerable<AiCommunication>> GetMessagesForWorkerAsync(int workerId, bool unreadOnly = false);

    /// <summary>
    /// Get all messages sent by a specific worker (outbox).
    /// </summary>
    Task<IEnumerable<AiCommunication>> GetMessagesSentByWorkerAsync(int workerId);

    /// <summary>
    /// Get all communications related to a specific task.
    /// </summary>
    Task<IEnumerable<AiCommunication>> GetTaskCommunicationsAsync(int taskId);

    /// <summary>
    /// Mark a message as read.
    /// </summary>
    Task<bool> MarkAsReadAsync(int communicationId);

    /// <summary>
    /// Broadcast a task offer to all team members and collect responses.
    /// </summary>
    Task<IEnumerable<AiCommunication>> BroadcastTaskOfferAsync(int leaderWorkerId, int taskId, string taskDescription);

    /// <summary>
    /// Calculate capability score for a worker to handle a specific task.
    /// </summary>
    Task<int> CalculateCapabilityScoreAsync(int workerId, int taskId);

    /// <summary>
    /// Get the best worker for a task based on skills, energy, and workload.
    /// </summary>
    Task<AiWorker?> GetBestWorkerForTaskAsync(int taskId, int? teamLeaderId = null);

    /// <summary>
    /// Add or update a skill for a worker.
    /// </summary>
    Task<AiSkill> UpsertSkillAsync(int workerId, string skillName, int proficiencyLevel);

    /// <summary>
    /// Get all skills for a worker.
    /// </summary>
    Task<IEnumerable<AiSkill>> GetWorkerSkillsAsync(int workerId);

    /// <summary>
    /// Add a requirement to a task.
    /// </summary>
    Task<TaskRequirement> AddTaskRequirementAsync(int taskId, string requiredSkill, int minimumProficiency, int weight = 5);

    /// <summary>
    /// Get all requirements for a task.
    /// </summary>
    Task<IEnumerable<TaskRequirement>> GetTaskRequirementsAsync(int taskId);
}
