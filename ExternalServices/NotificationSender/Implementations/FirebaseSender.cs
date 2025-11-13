namespace RealTimeCollaborativeApp.ExternalServices.NotificationSender.Implementations;

using NotificationSender.Interfaces;
using NotificationSender.Models;
using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.Builder.Extensions;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;

public class FirebaseSender : IFirebaseSender
{
    private readonly FirebaseApp _firebaseApp;

    public FirebaseSender()
    {
        _firebaseApp = FirebaseApp.DefaultInstance;
    }

    public async Task SendFirebaseAsync(FirebaseMessage firebaseMessage)
    {
        var message = new Message()
        {
            Token = firebaseMessage.Token,
            Notification = new Notification
            {
                Title = firebaseMessage.Title,
                Body = firebaseMessage.Body
            },
            Data = (IReadOnlyDictionary<string, string>)firebaseMessage.Data
        };

        await FirebaseMessaging.DefaultInstance.SendAsync(message);
    }

    public Task SendFirebaseToManyAsync(FirebaseMessage firebaseMessage, List<string> tokens)
    {
        throw new NotImplementedException();
    }
}

