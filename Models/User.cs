using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Principal;
using RealTimeCollaborativeApp.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace RealTimeCollaborativeApp.Models
{
    [Table("User")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid UserId { get; set; }

        [Required]
        [MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string HashPassword { get; set; } = string.Empty;

        [Required]
        public bool IsActive { get; set; } = true;

        public bool IsOnline { get; set; } = false;

        public AccountType AccountType { get; set; } = AccountType.Standard;

        [Required]
        public bool IsEmailVerify { get; set; } = false;

        [Required]
        public DateTime CreateAt { get; set; } = DateTime.Now;
        [Required]
        public string AccessToken { get; set; } = string.Empty;

        [Required]
        public string RefreshToken { get; set; } = string.Empty;

        public DateTime RefreshTokenExpiresAt { get; set; } = DateTime.Now;

        [Required]
        public string DeviceToken { get; set; } = string.Empty;

        [Required]
        [ForeignKey(nameof(Models.Role))]
        public int RoleId { get; set; }

        [Required]
        public int ExpScore { get; set; } = 0;

        // Navigation properties
        public Role Role { get; set; } = null!;
        public Profile Profile { get; set; } = null!;
        public ICollection<UserNotification> UserNotifications { get; set; } = new List<UserNotification>();
        public ICollection<Group> OwnerGroups { get; set; } = new List<Group>(); // As owner
        public ICollection<GroupMember> GroupMemberships { get; set; } = new List<GroupMember>();
        public ICollection<Practice> Practices { get; set; } = new List<Practice>();
        public ICollection<Session> Sessions { get; set; } = new List<Session>();
        public ICollection<SessionParticipant> SessionParticipations { get; set; } = new List<SessionParticipant>();
        public ICollection<Exam> CreatedExams { get; set; } = new List<Exam>();
        public ICollection<Exam> UpdatedExams { get; set; } = new List<Exam>();
        public ICollection<ExamMember> ExamMembers { get; set; } = new List<ExamMember>();
        public ICollection<Submission> Submissions { get; set; } = new List<Submission>();
        public ICollection<Blog> Blogs { get; set; } = new List<Blog>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<Report> Reports { get; set; } = new List<Report>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public ICollection<SubmissionInteraction> SubmissionInteractions { get; set; } = new List<SubmissionInteraction>();
        public ICollection<BlogInteraction> BlogsInteraction { get; set; } = new List<BlogInteraction>();
        public ICollection<CommentInteraction> CommentInteractions { get; set; } = new List<CommentInteraction>();
        public ICollection<FavoritePractice> FavoritePractices { get; set; } = new List<FavoritePractice>();
        public ICollection<AdminSetting> AdminSettings { get; set; } = new List<AdminSetting>();
    }
}