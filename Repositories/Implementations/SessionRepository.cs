
using RealTimeCollaborativeApp.Repositories.Implementations;
using Microsoft.EntityFrameworkCore;
using RealTimeCollaborativeApp.Data;
using RealTimeCollaborativeApp.Models;
using RealTimeCollaborativeApp.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RealTimeCollaborativeApp.Repositories.Implementations;

public class SessionRepository : BaseRepository<Session>, ISessionRepository
{
    public SessionRepository(PairProgrammingDbContext context, ILogger<Session> logger) : base(context, logger)
    {
    }

    public async Task<Session?> GetByInviteCodeAsync(string inviteCode)
    {
        return await _dbSet
            .Include(s => s.Participants)
            .FirstOrDefaultAsync(s => s.InviteCode == inviteCode);
    }

    public async Task<IEnumerable<Session>> GetHistoryByUserAsync(Guid userId)
    {
        return await _dbSet
            .Include(s => s.Participants)
            .Where(s => s.HostUserId == userId || s.Participants.Any(p => p.UserId == userId))
            .OrderByDescending(s => s.CreateAt)
            .AsNoTracking()
            .ToListAsync();
    }
}
