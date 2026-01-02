using AICompanion.App.Models;
using AICompanion.App.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace AICompanion.App.Data.Repositories;

/// <summary>
/// Repository implementation for Message operations.
/// Uses IDbContextFactory for thread-safe DbContext creation.
/// </summary>
public class MessageRepository : IMessageRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public MessageRepository(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<Message?> GetByIdAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Messages.FindAsync(id);
    }

    public async Task<IEnumerable<Message>> GetAllAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Messages
            .OrderByDescending(m => m.SentAt)
            .ToListAsync();
    }

    public async Task<Message> AddAsync(Message entity)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        context.Messages.Add(entity);
        await context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(Message entity)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        context.Messages.Update(entity);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var message = await context.Messages.FindAsync(id);
        if (message != null)
        {
            context.Messages.Remove(message);
            await context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Message>> GetByZaloUserIdAsync(string zaloUserId, int limit = 50)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Messages
            .Where(m => m.ZaloUserId == zaloUserId)
            .OrderByDescending(m => m.SentAt)
            .Take(limit)
            .ToListAsync();
    }

    public async Task<IEnumerable<Message>> GetUnreadAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Messages
            .Where(m => !m.IsRead && m.Direction == MessageDirection.Inbound)
            .OrderBy(m => m.SentAt)
            .ToListAsync();
    }

    public async Task<int> GetUnreadCountAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Messages
            .CountAsync(m => !m.IsRead && m.Direction == MessageDirection.Inbound);
    }

    public async Task MarkAsReadAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var message = await context.Messages.FindAsync(id);
        if (message != null)
        {
            message.IsRead = true;
            await context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Message>> GetRecentAsync(int count = 20)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Messages
            .OrderByDescending(m => m.SentAt)
            .Take(count)
            .ToListAsync();
    }
}
