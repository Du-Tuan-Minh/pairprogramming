using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models;

[Table("Hint")]
public class Hint
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid HintId { get; set; }

    [Required]
    [MaxLength(255)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime? CreateAt { get; set; } = DateTime.Now;

    // Navigation properties
    public PracticeHint? PracticeHint { get; set; } = null!;
    public QuestionHint? QuestionHint { get; set; } = null!;
}