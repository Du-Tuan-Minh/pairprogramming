using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models;

public class CodeLanguage
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CodeLanguageId { get; set; }
    [Required]
    [StringLength(50)]
    public string? Name { get; set; }
    [Required]
    [StringLength(10)]
    public string? Version { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation properties
    public ICollection<Submission>? Submissions = new List<Submission>();
}
