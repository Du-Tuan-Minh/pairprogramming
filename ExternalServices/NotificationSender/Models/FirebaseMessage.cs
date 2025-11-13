namespace RealTimeCollaborativeApp.ExternalServices.NotificationSender.Models;


    public class FirebaseMessage
    {
        public string Token { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public IDictionary<string, string> Data { get; set; }
}


