namespace RealTimeCollaborativeApp.ExternalServices.NotificationSender.Implementations;

using RealTimeCollaborativeApp.Models.Enums;
using Hangfire;
using Microsoft.AspNetCore.Mvc;
using NotificationSender.Interfaces;
using NotificationSender.Models;
using System.Net.Mail;
using System.Threading.Tasks;

public class NotificationManager : INotificationSender
{
    private readonly IEmailSender _emailSender;
    private readonly IFirebaseSender _firebaseSender;
    private readonly ILogger<ExternalServiceManager> _logger;

    public NotificationManager(IEmailSender emailSender, IFirebaseSender firebaseSender, ILogger<ExternalServiceManager> logger)
    {
        _emailSender = emailSender;
        _firebaseSender = firebaseSender;
        _logger = logger;
    }

    public Task SendAsync(NotificationMessage message)
    {
        var batches = CreateBatches(message.Recipients, message.BatchSize);

        foreach (var batch in batches)
        {
            BackgroundJob.Enqueue(() => ProcessNotificationBatch(batch, message.Type, message.Title, message.Body, message.Data));
        }

        return Task.CompletedTask;
    }

    private List<List<string>> CreateBatches(IEnumerable<string> recipients, int batchSize)
    {
        var batchList = new List<List<string>>();
        var batch = new List<string>();

        foreach (var recipient in recipients)
        {
            batch.Add(recipient);
            if (batch.Count >= batchSize)
            {
                batchList.Add(batch);
                batch = new List<string>();
            }
        }

        if (batch.Any())
            batchList.Add(batch);

        return batchList;
    }

    [AutomaticRetry(Attempts = 3, DelaysInSeconds = new[] { 60, 120, 300 })] // retry strategy
    public async Task ProcessNotificationBatch(List<string> recipients, NotificationChannel type, string title, string body, object? data)
    {
        foreach (var recipient in recipients)
        {
            try
            {
                if (type == NotificationChannel.Email)
                {
                    await _emailSender.SendEmailAsync(new EmailMessage
                    {
                        To = recipient,
                        Subject = title,
                        Body = body
                    });
                }
                else if (type == NotificationChannel.Firebase)
                {
                    // Ensure `data` is not null and safely cast it to `IDictionary<string, string>`
                    var firebaseData = data as IDictionary<string, string> ?? new Dictionary<string, string>();

                    await _firebaseSender.SendFirebaseAsync(new FirebaseMessage
                    {
                        Token = recipient,
                        Title = title,
                        Body = body,
                        Data = firebaseData
                    });
                }
                _logger.LogInformation($"Notification sent to {recipient} via {type}");
            }
            catch (Exception ex)
            {
                // Log failure and let Hangfire retry
                _logger.LogError($"Failed to send notification to {recipient}: {ex.Message}");
                throw;
            }
        }
    }
}



// # Example Controller to trigger notifications
//[ApiController]
//[Route("api/[controller]")]
//public class NotificationController : ControllerBase
//{
//    private readonly INotificationSender _notificationSender;

//    public NotificationController(INotificationSender notificationSender)
//    {
//        _notificationSender = notificationSender;
//    }

//    [HttpPost("send")]
//    public async Task<IActionResult> Send([FromBody] NotificationMessage message)
//    {
//        await _notificationSender.SendAsync(message);
//        return Ok(new { success = true, message = "Notification queued for background processing" });
//    }
//}


