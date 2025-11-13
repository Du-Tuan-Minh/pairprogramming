using RealTimeCollaborativeApp.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("GroupMember")]
    public class GroupMember
    {
        [Key, Column(Order = 0)]
        [ForeignKey(nameof(Models.Group))]
        public Guid GroupId { get; set; }

        [Key, Column(Order = 1)]
        [ForeignKey(nameof(Models.User))]
        public Guid UserId { get; set; }
        public string? CustomName { get; set; } = string.Empty;
        [Required]
        public DateTime JoinAt { get; set; } = DateTime.Now;
        public DateTime LastAccess { get; set; } = DateTime.Now;
        [Required]
        public GroupMemberRole Role { get; set; } = GroupMemberRole.Member;
        [Required]
        public GroupMemberStatus Status { get; set; } = GroupMemberStatus.Pending;

        // Navigation properties
        public Group Group { get; set; } = null!;
        public User User { get; set; } = null!;
    }
}