using RealTimeCollaborativeApp.Models;
using RealTimeCollaborativeApp.Repositories.Interfaces;

namespace RealTimeCollaborativeApp.Repositories.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);

    // get users with orders
    Task<IEnumerable<User>> GetUsersWithOrdersAsync();

    // update tokens
    //Task UpdateTokensAsync(Guid userId, string access,string refresh,DateTime refreshTokenExpireAt, string device);

    // get by access token
    Task<User?> GetByAccessTokenAsync(string accessToken);

    // get by access token and device token
    Task<User?> GetByAccessAndDeviceTokenAsync(string accessToken, string deviceToken);

}