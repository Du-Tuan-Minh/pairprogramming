using RealTimeCollaborativeApp.Utils;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("Group")]
    public class Group
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid GroupId { get; set; }

        [Required]
        [MaxLength(255)]
        public string GroupName { get; set; } = string.Empty;

        public string? Description { get; set; }

        [ForeignKey(nameof(User))]
        public Guid OwnId { get; set; }

        [Required]
        public bool IsPublic { get; set; } = false;
        public bool IsBan { get; set; } = false;

        [Required]
        public DateTime CreateAt { get; set; } = DateTime.Now;

        public DateTime? UpdateAt { get; set; }

        [Required]
        [AutoGenerateInviteCode(8)]
        public string InviteCode { get; set; } = string.Empty;

        [Required]
        public int MaxMember { get; set; } = 30;

        // Navigation properties
        public User? Owner { get; set; } = null!;
        public ICollection<GroupMember> Members { get; set; } = new List<GroupMember>();
        public ICollection<Exam> Exams { get; set; } = new List<Exam>();
    }
}