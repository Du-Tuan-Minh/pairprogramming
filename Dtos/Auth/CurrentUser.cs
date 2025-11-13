

using AutoMapper;

namespace RealTimeCollaborativeApp.Dtos.Auth
{
    public class CurrentUser
    {
        public Guid UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public Profile Profile { get; set; } = null!;

    }
}
