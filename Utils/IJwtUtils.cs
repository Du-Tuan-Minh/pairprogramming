
using RealTimeCollaborativeApp.Models;
using System.Security.Claims;

namespace RealTimeCollaborativeApp.Utils
{
    public interface IJwtUtils
    {
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
        string GenerateAccessToken(User user);
        string GenerateRefreshToken();
        ClaimsPrincipal? ValidateJwtToken(string token);

        string HashPassword(string password);
        bool VerifyPassword(string password, string hash);
    }
}
