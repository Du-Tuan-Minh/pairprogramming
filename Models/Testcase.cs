using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("Testcase")]
    public class Testcase
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid TestcaseId { get; set; }

        [Required]
        [MaxLength(255)]
        public string InputData { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string ExpectedOutput { get; set; } = string.Empty;

        [Required]
        public bool IsHidden { get; set; } = false;

        [Required]
        public DateTime CreateAt { get; set; } = DateTime.Now;

        public DateTime? UpdateAt { get; set; }

        [Range(0, int.MaxValue)]
        public int? ExecutionTimeLimit { get; set; }

        // Navigation properties
        public PracticeTestcase PracticeTestcase { get; set; } = null!;
        public QuestionTestcase QuestionTestcase { get; set; } = null!;
    }
}