using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("ExamMember")]
    public class ExamMember
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid ExamMemberId { get; set;}

        [ForeignKey("Exam")]
        public Guid ExamId { get; set; }


        [ForeignKey("User")]
        public Guid UserId { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime JoinedAt { get; set; } = DateTime.Now;
        [DataType(DataType.DateTime)]
        public DateTime? SubmittedAt { get; set; }

        [MaxLength(50)]
        public string? CustomName { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "Score need greater than 0!")]
        public int Score { get; set; } = 0;
        [MaxLength(1000)]
        public string? Note { get; set; }

        // Navigation properties
        public Exam Exam { get; set; } = null!;
        public User User { get; set; } = null!;
        public List<QuestionSubmission>? QuestionSubmissions { get;set;}
    }
}