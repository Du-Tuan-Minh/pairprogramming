namespace RealTimeCollaborativeApp.ExternalServices.NotificationSender.Interfaces;

using System.Threading.Tasks;
using NotificationSender.Models;


    public interface IFirebaseSender
    {
        Task SendFirebaseAsync(FirebaseMessage firebaseMessage);
        Task SendFirebaseToManyAsync(FirebaseMessage firebaseMessage, List<string> tokens);
    }


