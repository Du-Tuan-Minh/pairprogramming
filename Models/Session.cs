using RealTimeCollaborativeApp.Utils;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("Session")]
    public class Session
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid SessionId { get; set; }

        [Required]
        [ForeignKey(nameof(Models.User))]
        public Guid HostUserId { get; set; }

        [Required]
        public DateTime CreateAt { get; set; } = DateTime.Now;

        [Required]
        public DateTime ExpireAt { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        [Required]
        [AutoGenerateInviteCode(8)]
        public string InviteCode { get; set; } = string.Empty;

        // Navigation properties
        public User HostUser { get; set; } = null!;
        public ICollection<SessionParticipant> Participants { get; set; } = new List<SessionParticipant>();
        public ICollection<Submission> Submissions { get; set; } = new List<Submission>();
    }
}
