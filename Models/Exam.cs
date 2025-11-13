using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("Exam")]
    public class Exam
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid ExamId { get; set; }

        public DateTime StartTime { get; set; } = DateTime.Now;

        public DateTime? EndTime { get; set; }

        public decimal? Duration { get; set; }
        public DateTime CreateAt { get; set; } = DateTime.Now;

        public DateTime? UpdateAt { get; set; }

        [Required]
        public bool Status { get; set; } = true;

        [Required]
        [MaxLength(255)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        [ForeignKey(nameof(Models.User))]
        public Guid CreateBy { get; set; }

        [ForeignKey(nameof(Models.User))]
        public Guid? UpdateBy { get; set; }
        public int? PassScore { get; set; } = 0;

        [Required]
        public bool IsPublic { get; set; } = false;

        // For contest information
        [Required]
        public bool IsContest { get; set; } = false;
        public int Score{ get; set; } = 0;


        [ForeignKey(nameof(Models.Group))]
        public Guid? GroupId { get; set; }

        // Navigation properties
        public User? Creator { get; set; } = null!;
        public User? Updater { get; set; }
        public Group? Group { get; set; }
        public ICollection<ExamMember> Members { get; set; } = new List<ExamMember>();
        public ICollection<Question> Questions { get; set; } = new List<Question>();
        public ICollection<ExamComment> ExamComments { get; set; } = new List<ExamComment>();


    }
}