using RealTimeCollaborativeApp.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("Submission")]
    public class Submission
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid SubmissionId { get; set; }

        [Required]
        [ForeignKey(nameof(Models.User))]
        public Guid UserId { get; set; }

        public string? Content { get; set; } = string.Empty;

        [Required]
        public DateTime SubmitTime { get; set; } = DateTime.Now;

         public string? ResultTest { get; set;}

        [MaxLength(255)]
        public string? Title { get; set; } = string.Empty;

        [ForeignKey(nameof(Models.Session))]
        public Guid? SessionId { get; set; }
        public string? Description { get; set; } = string.Empty;

        [Required]
        public bool IsSolution { get; set; } = false;

        public bool IsBan { get; set; } = false;

        public SubmissionStatus? Status { get; set; } = SubmissionStatus.Failed;
        public int? NumberPassedTestcase { get; set; } = 0;
        public decimal? ExecutionTime { get; set; } = 0;

        [ForeignKey(nameof(Models.CodeLanguage))]
        public int? CodeLanguageId { get; set; }


        // Navigation properties
        public Session Session { get; set; }
        public User User { get; set; } = null!;
        public CodeLanguage? CodeLanguage { get; set; } = null!;
        public ICollection<SubmissionTag>? SubmissionTags { get; set; } = new List<SubmissionTag>();
        public ICollection<SubmissionComment> SubmissionComments { get; set; } = new List<SubmissionComment>();
        public ICollection<SubmissionInteraction> Interactions { get; set; } = new List<SubmissionInteraction>();
        public PracticeSubmission? PracticeSubmission { get; set; }
        public QuestionSubmission? QuestionSubmissions { get; set; }
    }
}