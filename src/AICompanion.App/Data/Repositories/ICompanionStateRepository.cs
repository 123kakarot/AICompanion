using AICompanion.App.Models;
using AICompanion.App.Models.Enums;

namespace AICompanion.App.Data.Repositories;

/// <summary>
/// Repository interface for CompanionState operations.
/// </summary>
public interface ICompanionStateRepository : IRepository<CompanionState>
{
    Task<CompanionState?> GetCurrentAsync();
    Task<CompanionState> GetOrCreateAsync();
    Task UpdateStatusAsync(CompanionStatus status);
    Task<IEnumerable<Schedule>> GetSchedulesAsync(int companionId);
}
