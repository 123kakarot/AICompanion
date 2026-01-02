using AICompanion.App.Models;
using AICompanion.App.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace AICompanion.App.Data.Repositories;

/// <summary>
/// Repository implementation for CompanionState operations.
/// Uses IDbContextFactory for thread-safe DbContext creation.
/// </summary>
public class CompanionStateRepository : ICompanionStateRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public CompanionStateRepository(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<CompanionState?> GetByIdAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.CompanionStates
            .Include(c => c.Schedules)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<CompanionState>> GetAllAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.CompanionStates.ToListAsync();
    }

    public async Task<CompanionState> AddAsync(CompanionState entity)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        context.CompanionStates.Add(entity);
        await context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(CompanionState entity)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        context.CompanionStates.Update(entity);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var state = await context.CompanionStates.FindAsync(id);
        if (state != null)
        {
            context.CompanionStates.Remove(state);
            await context.SaveChangesAsync();
        }
    }

    public async Task<CompanionState?> GetCurrentAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.CompanionStates
            .Include(c => c.Schedules.Where(s => s.IsActive))
            .FirstOrDefaultAsync();
    }

    public async Task<CompanionState> GetOrCreateAsync()
    {
        var state = await GetCurrentAsync();
        if (state == null)
        {
            state = new CompanionState
            {
                Name = "AICompanion",
                Status = CompanionStatus.Resting
            };
            await AddAsync(state);
        }
        return state;
    }

    public async Task UpdateStatusAsync(CompanionStatus status)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var state = await context.CompanionStates
            .Include(c => c.Schedules.Where(s => s.IsActive))
            .FirstOrDefaultAsync();
        if (state != null)
        {
            state.Status = status;
            if (status == CompanionStatus.Awake)
                state.LastWakeTime = DateTime.UtcNow;
            else if (status == CompanionStatus.Resting)
                state.LastRestTime = DateTime.UtcNow;

            await context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Schedule>> GetSchedulesAsync(int companionId)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Schedules
            .Where(s => s.CompanionId == companionId && s.IsActive)
            .ToListAsync();
    }
}
