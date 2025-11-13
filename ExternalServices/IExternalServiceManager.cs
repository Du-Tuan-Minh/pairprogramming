using CloudinaryDotNet;
using RealTimeCollaborativeApp.ExternalServices.Auth.Implementations;
using RealTimeCollaborativeApp.ExternalServices.Auth.Interfaces;
using RealTimeCollaborativeApp.ExternalServices.Media.Implementations;
using RealTimeCollaborativeApp.ExternalServices.Media.Interfaces;
using RealTimeCollaborativeApp.ExternalServices.NotificationSender.Implementations;
using RealTimeCollaborativeApp.ExternalServices.NotificationSender.Interfaces;

namespace RealTimeCollaborativeApp.ExternalServices;

public interface IExternalServiceManager
{
    IFirebaseAuthService FirebaseAuth { get; }
    public IMediaService MediaService { get; }
    public INotificationSender NotificationSender { get; }
}

public class ExternalServiceManager : IExternalServiceManager
{

    private readonly Lazy<IFirebaseAuthService> _firebaseAuth;
    private readonly Lazy<IMediaService> _mediaService;
    private readonly Lazy<INotificationSender> _notificationSender;

    public ExternalServiceManager(IConfiguration config, ILogger<ExternalServiceManager> logger, 
        IFirebaseAuthWrapper firebaseAuthWrapper,
        Cloudinary cloudinary, IEmailSender emailSender, IFirebaseSender firebaseSender)
    {
        _firebaseAuth = new Lazy<IFirebaseAuthService>(
            () => new FirebaseAuthService(config, logger, firebaseAuthWrapper));
        _mediaService = new Lazy<IMediaService>(() => new MediaService(cloudinary, logger));
        _notificationSender = new Lazy<INotificationSender>(() => new NotificationManager(emailSender, firebaseSender, logger));
    }


    public IFirebaseAuthService FirebaseAuth => _firebaseAuth.Value;
    public IMediaService MediaService => _mediaService.Value;
    public INotificationSender NotificationSender => _notificationSender.Value;
}

