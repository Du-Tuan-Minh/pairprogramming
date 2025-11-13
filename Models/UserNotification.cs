using RealTimeCollaborativeApp.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("UserNotification")]
    public class UserNotification
    {

        [ForeignKey("Notification")]
        public long NotificationId { get; set; }


        [ForeignKey("User")]
        public Guid UserId { get; set; }

        [Required]
        public bool IsRead { get; set; } = false;

        public DateTime? ReadAt { get; set; }
        [Required]
        public NotificationUserStatus Status { get; set; } = NotificationUserStatus.Unsent;

        public DateTime? SentAt { get; set; }

        // Navigation properties
        public Notification Notification { get; set; } = null!;
        public User User { get; set; } = null!;
    }
}