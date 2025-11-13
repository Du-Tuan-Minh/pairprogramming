namespace RealTimeCollaborativeApp.ExternalServices.NotificationSender.Implementations;

using NotificationSender.Interfaces;
using NotificationSender.Models;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

    public class EmailSender : IEmailSender
    {
        private readonly string _smtpHost;
        private readonly int _smtpPort;
        private readonly string _smtpUser;
        private readonly string _smtpPass;

        public EmailSender(string smtpHost, int smtpPort, string smtpUser, string smtpPass)
        {
            _smtpHost = smtpHost;
            _smtpPort = smtpPort;
            _smtpUser = smtpUser;
            _smtpPass = smtpPass;
        }

        public async Task SendEmailAsync(EmailMessage emailMessage)
        {
            using var client = new SmtpClient(_smtpHost, _smtpPort)
            {
                Credentials = new NetworkCredential(_smtpUser, _smtpPass),
                EnableSsl = true
            };

            var mail = new MailMessage(_smtpUser, emailMessage.To, emailMessage.Subject, emailMessage.Body)
            {
                IsBodyHtml = true
            };

            await client.SendMailAsync(mail);
        }
    }


