using RealTimeCollaborativeApp.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("SessionParticipant")]
    public class SessionParticipant
    {

        [ForeignKey("Session")]
        public Guid SessionId { get; set; }


        [ForeignKey("User")]
        public Guid UserId { get; set; }

        [Required]
        public DateTime JoinAt { get; set; } = DateTime.Now;

        [Required]
        public SessionRole Role { get; set; }

        // Navigation properties
        public Session Session { get; set; } = null!;
        public User User { get; set; } = null!;
    }
}