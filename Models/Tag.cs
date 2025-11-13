using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("Tag")]
    public class Tag
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid TagId { get; set; }

        [Required]
        [MaxLength(255)]
        public string TagName { get; set; } = string.Empty;

        [Required]
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public ICollection<PracticeTag> PracticeTags { get; set; } = new List<PracticeTag>();
        public ICollection<SubmissionTag> SubmissionTags { get; set; } = new List<SubmissionTag>();
        public ICollection<QuestionTag> QuestionTags { get; set; } = new List<QuestionTag>();
        public ICollection<BlogTag> BlogTags { get; set; } = new List<BlogTag>();
    }
}