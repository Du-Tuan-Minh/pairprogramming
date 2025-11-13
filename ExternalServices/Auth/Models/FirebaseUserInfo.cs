namespace RealTimeCollaborativeApp.ExternalServices.Auth.Models
{
    public class FirebaseUserInfo
    {
        public FirebaseUserInfo(string v, Dictionary<string, object> fakeClaims)
        {
            Uid = v;
            Claims = fakeClaims;
        }

        public FirebaseUserInfo()
        {
        }

        public string Uid { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Picture { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public DateTime? ExpirationTime { get; set; }
        public DateTime? IssuedAtTime { get; set; }
        public Dictionary<string, object> Claims { get; set; } = new();
    }
}
