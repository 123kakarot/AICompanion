namespace AICompanion.App.Models;

/// <summary>
/// Represents an AI worker instance that can be assigned tasks.
/// Tracks energy levels, status, and task assignments for monitoring and training.
/// </summary>
public class AiWorker : SoftDeleteEntity
{

    /// <summary>
    /// Worker identifier (e.g., AI_001, AI_002).
    /// </summary>
    public string WorkerId { get; set; } = string.Empty;

    /// <summary>
    /// AI model name (e.g., Claude Sonnet 4, Claude Haiku, Claude Opus 4).
    /// </summary>
    public string ModelName { get; set; } = string.Empty;

    /// <summary>
    /// Path to the worker's avatar image.
    /// </summary>
    public string AvatarPath { get; set; } = string.Empty;

    /// <summary>
    /// Current energy level (0-100%). Decreases when working, restores during rest.
    /// </summary>
    public int EnergyLevel { get; set; }

    /// <summary>
    /// Current status (Available, Working, Resting).
    /// </summary>
    public string Status { get; set; } = "Available";

    /// <summary>
    /// Timestamp when rest period ends. Null if not resting.
    /// </summary>
    public DateTime? RestUntil { get; set; }

    /// <summary>
    /// ID of the currently assigned task. Null if no task assigned.
    /// </summary>
    public int? AssignedTaskId { get; set; }

    /// <summary>
    /// Total number of tasks completed by this worker.
    /// </summary>
    public int TasksCompleted { get; set; }

    /// <summary>
    /// Total number of tasks assigned to this worker.
    /// </summary>
    public int TasksAssigned { get; set; }

    /// <summary>
    /// Team name this worker belongs to (e.g., "Backend Team", "Frontend Team").
    /// </summary>
    public string? TeamName { get; set; }

    /// <summary>
    /// Worker skills as comma-separated list (e.g., "C#, API Design, Database").
    /// Used for skills-based task assignment.
    /// </summary>
    public string Skills { get; set; } = string.Empty;

    /// <summary>
    /// Friendly display name for the worker.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Team identifier (alias for TeamName for backward compatibility).
    /// </summary>
    public string? Team
    {
        get => TeamName;
        set => TeamName = value;
    }

    /// <summary>
    /// Whether this worker is a team leader.
    /// </summary>
    public bool IsLeader { get; set; }

    /// <summary>
    /// ID of the team leader. Null if this worker is the leader.
    /// </summary>
    public int? LeaderId { get; set; }

    /// <summary>
    /// Navigation property to the assigned task.
    /// </summary>
    public virtual TaskItem? AssignedTask { get; set; }

    /// <summary>
    /// Navigation property to the team leader.
    /// </summary>
    public virtual AiWorker? Leader { get; set; }

    /// <summary>
    /// Navigation property to team members (for leaders).
    /// </summary>
    public virtual ICollection<AiWorker> TeamMembers { get; set; } = new List<AiWorker>();
}
