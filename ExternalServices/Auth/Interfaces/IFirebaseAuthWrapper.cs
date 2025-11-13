using RealTimeCollaborativeApp.ExternalServices.Auth.Models;
using FirebaseAdmin.Auth;
using System.Threading;
using System.Threading.Tasks;

namespace RealTimeCollaborativeApp.ExternalServices.Auth.Interfaces
{
    public interface IFirebaseAuthWrapper
    {
        Task<FirebaseUserInfo> VerifyIdTokenAsync(string token, CancellationToken cancellationToken = default);
    }
}
