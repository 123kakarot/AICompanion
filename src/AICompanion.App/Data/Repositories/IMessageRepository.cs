using AICompanion.App.Models;
using AICompanion.App.Models.Enums;

namespace AICompanion.App.Data.Repositories;

/// <summary>
/// Repository interface for Message operations.
/// </summary>
public interface IMessageRepository : IRepository<Message>
{
    Task<IEnumerable<Message>> GetByZaloUserIdAsync(string zaloUserId, int limit = 50);
    Task<IEnumerable<Message>> GetUnreadAsync();
    Task<int> GetUnreadCountAsync();
    Task MarkAsReadAsync(int id);
    Task<IEnumerable<Message>> GetRecentAsync(int count = 20);
}
