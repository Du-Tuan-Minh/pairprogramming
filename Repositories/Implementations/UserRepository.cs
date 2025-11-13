using RealTimeCollaborativeApp.Data;
using RealTimeCollaborativeApp.Models;
using RealTimeCollaborativeApp.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RealTimeCollaborativeApp.Repositories.Implementations;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(PairProgrammingDbContext context, ILogger<User> logger) : base(context, logger)
    {
    }

    // ✅ Override GetByIdAsync to include Role and Profile
    public override async Task<User?> GetByIdAsync(object id)
    {
        if (id is Guid userId)
        {
            return await _dbSet
                .Include(u => u.Role)      // ✅ Include Role
                .Include(u => u.Profile)   // ✅ Include Profile
                .FirstOrDefaultAsync(u => u.UserId == userId);
        }

        return await base.GetByIdAsync(id);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _dbSet
            .Include(u => u.Role)
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<IEnumerable<User>> GetUsersWithOrdersAsync()
    {
        //return await _dbSet
        //    .Include(u => u.Orders)
        //    .ToListAsync();
        return await _dbSet.ToListAsync();
    }

    // Get user by access token
    public async Task<User?> GetByAccessTokenAsync(string accessToken)
    {
        return await _dbSet
            .Include(u => u.Role)
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.AccessToken == accessToken);
    }

    // Get user by access token and device token
    public async Task<User?> GetByAccessAndDeviceTokenAsync(string accessToken, string deviceToken)
    {
        return await _dbSet
            .Include(u => u.Role)
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.AccessToken == accessToken && u.DeviceToken == deviceToken);
    }

    public Task UpdateTokensAsync(Guid userId, string access, string device)
    {
        throw new NotImplementedException();
    }
}

