using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RealTimeCollaborativeApp.Models
{
    [Table("Profile")]
    public class Profile
    {
        [Key, ForeignKey(nameof(User))]
        public Guid UserId { get; set; }
        public bool? Gender { get; set; }
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; } = DateTime.Now;
        public string? AvatarUrl { get; set; }
        public string? PublicIdAvatarUrl { get; set; }
        public DateTime? UpdateAt { get; set; }

        public bool FlagNotification { get; set; } = true;

        [MaxLength(255)]
        public string? FirstName { get; set; }

        [MaxLength(255)]
        public string? LastName { get; set; }

        // Navigation property
        public User? User { get; set; }
    }
}