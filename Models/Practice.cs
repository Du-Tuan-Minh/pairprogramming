using RealTimeCollaborativeApp.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("Practice")]
    public class Practice
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid PracticeId { get; set; }

        [Required]
        [MaxLength(255)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public bool IsActive { get; set; } = true;
        [Required]
        public bool IsPublic { get; set; } = false;
        public bool IsBan { get; set; } = false;

        public string? ImageUrl { get; set; }
        public string? PublicIdImageUrl { get; set; }
        [Required]
        public string FunctionName { get; set; } = string.Empty;
        [Required]
        public string Parameters { get; set; } = string.Empty;
        [Required]
        public string ReturnType { get; set; } = string.Empty;
        public DateTime CreateAt { get; set; } = DateTime.Now;

        public DateTime? UpdateAt { get; set; }

        [Required]
        [ForeignKey(nameof(Models.User))]
        public Guid CreateBy { get; set; }

        [ForeignKey(nameof(Models.User))]
        public Guid? UpdateBy { get; set; }

        [Required]
        public PracticeLevel Level { get; set; } = PracticeLevel.Easy;

        [Range(0, 100, ErrorMessage = "Score need from 0 to 100!")]
        public int? Score { get; set; } = 0;

        // Navigation properties
        public User Creator { get; set; } = null!;
        public User? Updater { get; set; }
        public ICollection<PracticeTag>? PracticeTags { get; set; } = new List<PracticeTag>();
        [Required]
        public ICollection<PracticeTestcase> PracticeTestcases { get; set; } = new List<PracticeTestcase>();
        public ICollection<PracticeHint>? PracticeHints { get; set; } = new List<PracticeHint>();
        public ICollection<PracticeSubmission>? PracticeSubmissions { get; set; } = new List<PracticeSubmission>();
        public ICollection<PracticeComment>? PracticeComments { get; set; } = new List<PracticeComment>();
    }
}