
using RealTimeCollaborativeApp.Models;

namespace RealTimeCollaborativeApp.Repositories.Interfaces;

public interface ISessionRepository : IRepository<Session>
{
    Task<Session?> GetByInviteCodeAsync(string inviteCode);
    Task<IEnumerable<Session>> GetHistoryByUserAsync(Guid userId);
}
