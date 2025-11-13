using RealTimeCollaborativeApp.ExternalServices.Auth.Models;

namespace RealTimeCollaborativeApp.ExternalServices.Auth.Interfaces;

public interface IFirebaseAuthService
{
    Task<FirebaseUserInfo> VerifyTokenAsync(string firebaseToken);
}
