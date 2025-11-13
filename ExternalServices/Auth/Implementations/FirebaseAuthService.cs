using RealTimeCollaborativeApp.ExternalServices.Auth.Interfaces;
using FirebaseAdmin.Auth;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using RealTimeCollaborativeApp.ExternalServices.Auth.Models;

namespace RealTimeCollaborativeApp.ExternalServices.Auth.Implementations;

public class FirebaseAuthService : IFirebaseAuthService
{
    private readonly IConfiguration _config;
    private readonly ILogger<ExternalServiceManager> _logger;
    private readonly IFirebaseAuthWrapper _firebaseAuthWrapper;

    public FirebaseAuthService(IConfiguration config, ILogger<ExternalServiceManager> logger, IFirebaseAuthWrapper firebaseAuthWrapper)
    {
        _config = config;
        _logger = logger;
        _firebaseAuthWrapper = firebaseAuthWrapper;
    }

    public async Task<FirebaseUserInfo> VerifyTokenAsync(string firebaseToken)
    {
        FirebaseUserInfo decoded = await _firebaseAuthWrapper.VerifyIdTokenAsync(firebaseToken);
        return decoded;
    }
}
