namespace RealTimeCollaborativeApp.ExternalServices.NotificationSender.Interfaces;

using System.Threading.Tasks;
using NotificationSender.Models;


    public interface INotificationSender
    {
        Task SendAsync(NotificationMessage message);
    }

