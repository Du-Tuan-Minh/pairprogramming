using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("BlogInteraction")]
    public class BlogInteraction : Interaction
    {
        [ForeignKey(nameof(Models.Blog))]
        public Guid BlogId { get; set; }

        // Navigation properties
        public Blog Blog { get; set; } = null!;

    }
}