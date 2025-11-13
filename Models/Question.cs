using RealTimeCollaborativeApp.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("Question")]
    public class Question
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid QuestionId { get; set; }

        [Required]
        [MaxLength(255)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public PracticeLevel Level { get; set; } = PracticeLevel.Easy;

        [Required]
        [Range(0, 100, ErrorMessage = "Score need greater than 0!")]
        public int Score { get; set; } = 0;

        [ForeignKey(nameof(Models.Exam))]
        public Guid? ExamId { get; set; }

        // Navigation properties
        public Exam Exam { get; set; } = null!;
        public ICollection<QuestionSubmission> QuestionSubmissions { get; set; } = new List<QuestionSubmission>();
        public ICollection<QuestionTestcase> QuestionTestcases { get; set; } = new List<QuestionTestcase>();
        public ICollection<QuestionHint>? QuestionHints { get; set; } = new List<QuestionHint>();
        public ICollection<QuestionTag>? QuestionTags { get; set; } = new List<QuestionTag>();

    }
}