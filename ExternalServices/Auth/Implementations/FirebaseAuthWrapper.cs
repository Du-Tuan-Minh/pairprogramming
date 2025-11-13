using FirebaseAdmin.Auth;
using System.Threading;
using System.Threading.Tasks;
using RealTimeCollaborativeApp.ExternalServices.Auth.Interfaces;
using RealTimeCollaborativeApp.ExternalServices.Auth.Models;
using System.Text;

namespace RealTimeCollaborativeApp.ExternalServices.Auth.Implementations
{
    public class FirebaseAuthWrapper : IFirebaseAuthWrapper
    {
        public async Task<FirebaseUserInfo> VerifyIdTokenAsync(string token, CancellationToken cancellationToken = default)
        {
            var sdkToken = await FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(token, false, cancellationToken);

            var info = new FirebaseUserInfo
            {
                Uid = sdkToken.Uid,
                Claims = (Dictionary<string, object>)sdkToken.Claims,
                Email = sdkToken.Claims.TryGetValue("email", out var emailObj) ? emailObj?.ToString() ?? string.Empty : string.Empty,
                Name = sdkToken.Claims.TryGetValue("name", out var nameObj) ? nameObj?.ToString() ?? string.Empty : string.Empty,
                Picture = sdkToken.Claims.TryGetValue("picture", out var picObj) ? picObj?.ToString() ?? string.Empty : string.Empty,
                Issuer = sdkToken.Issuer,
                Subject = sdkToken.Subject,
                ExpirationTime = sdkToken.ExpirationTimeSeconds > 0
                    ? DateTime.Now.AddSeconds(sdkToken.ExpirationTimeSeconds)  
                    : DateTime.Now.AddMinutes(30),

                IssuedAtTime = sdkToken.IssuedAtTimeSeconds > 0
                    ? DateTime.Now.AddSeconds(sdkToken.IssuedAtTimeSeconds)
                    : DateTime.Now.AddMinutes(30),

            };

            return info;
        }
    }
}
