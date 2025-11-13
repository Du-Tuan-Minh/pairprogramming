namespace RealTimeCollaborativeApp.ExternalServices.NotificationSender.Interfaces;

using NotificationSender.Models;
using System.Net.Mail;
using System.Threading.Tasks;
    public interface IEmailSender
    {
        Task SendEmailAsync(EmailMessage emailMessage);
    }
