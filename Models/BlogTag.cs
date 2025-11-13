using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models;

public class BlogTag
{
    [Key]
    [ForeignKey("Blog")]
    public Guid BlogId { get; set; }
    [Key]
    [ForeignKey("Tag")]
    public Guid TagId { get; set; }
    // Navigation properties
    public Blog Blog { get; set; } = null!;
    public Tag Tag { get; set; } = null!;
}