using RealTimeCollaborativeApp.Models.Enums;

namespace RealTimeCollaborativeApp.ExternalServices.NotificationSender.Models;

    public class NotificationMessage
    {
        public NotificationChannel Type { get; set; } // "Email" or "Firebase"
        public IEnumerable<string> Recipients { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public object? Data { get; set; } // firebase data payload
        public int BatchSize { get; set; } = 50; // default batch size
    }

