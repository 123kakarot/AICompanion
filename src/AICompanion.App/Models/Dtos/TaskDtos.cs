using AICompanion.App.Models.Enums;

namespace AICompanion.App.Models.Dtos;

/// <summary>
/// DTO for creating a new task.
/// </summary>
public record TaskCreateDto(
    string Title,
    string? Description = null,
    TaskCategory Category = TaskCategory.General,
    string? Location = null,
    DateTime? Deadline = null,
    TaskPriority Priority = TaskPriority.Normal);

/// <summary>
/// DTO for updating an existing task.
/// </summary>
public record TaskUpdateDto(
    string? Title = null,
    string? Description = null,
    TaskCategory? Category = null,
    string? Location = null,
    DateTime? Deadline = null,
    TaskPriority? Priority = null,
    TaskItemStatus? Status = null);

/// <summary>
/// Filter for querying tasks.
/// </summary>
public record TaskFilter(
    TaskCategory? Category = null,
    TaskItemStatus? Status = null,
    TaskPriority? MinPriority = null,
    string? Location = null,
    DateTime? DeadlineBefore = null,
    DateTime? DeadlineAfter = null,
    bool IncludeDeleted = false,
    int? Take = null,
    int? Skip = null);
