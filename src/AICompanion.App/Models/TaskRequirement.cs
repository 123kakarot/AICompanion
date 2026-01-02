namespace AICompanion.App.Models;

/// <summary>
/// Represents a skill requirement for a task, used for skill-based assignment.
/// </summary>
public class TaskRequirement : BaseEntity
{
    /// <summary>
    /// ID of the task that has this requirement.
    /// </summary>
    public int TaskId { get; set; }

    /// <summary>
    /// Name of the required skill (must match AiSkill.SkillName).
    /// </summary>
    public string RequiredSkill { get; set; } = string.Empty;

    /// <summary>
    /// Minimum proficiency level required (1-10).
    /// </summary>
    public int MinimumProficiency { get; set; }

    /// <summary>
    /// Weight/importance of this skill for the task (1-10, default 5).
    /// </summary>
    public int Weight { get; set; } = 5;

    /// <summary>
    /// Navigation property to the task.
    /// </summary>
    public virtual TaskItem? Task { get; set; }
}
