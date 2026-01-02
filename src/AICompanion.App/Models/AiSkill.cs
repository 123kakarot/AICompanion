namespace AICompanion.App.Models;

/// <summary>
/// Represents a skill possessed by an AI worker with proficiency tracking.
/// </summary>
public class AiSkill : BaseEntity
{
    /// <summary>
    /// ID of the AI worker who has this skill.
    /// </summary>
    public int WorkerId { get; set; }

    /// <summary>
    /// Name of the skill (e.g., Backend, Frontend, Database, Authentication, API Development).
    /// </summary>
    public string SkillName { get; set; } = string.Empty;

    /// <summary>
    /// Proficiency level from 1 (beginner) to 10 (expert).
    /// </summary>
    public int ProficiencyLevel { get; set; }

    /// <summary>
    /// Total number of tasks completed using this skill.
    /// </summary>
    public int TasksCompleted { get; set; }

    /// <summary>
    /// Success rate percentage (0.00-100.00) for tasks using this skill.
    /// </summary>
    public decimal SuccessRate { get; set; }

    /// <summary>
    /// Navigation property to the AI worker.
    /// </summary>
    public virtual AiWorker? Worker { get; set; }
}
