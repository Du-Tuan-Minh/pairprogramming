using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("BlogComment")]
    public class BlogComment
    {
        [ForeignKey("Blog")]
        public Guid BlogId { get; set; }

        [ForeignKey("Comment")]
        public Guid CommentId { get; set; }

        // Navigation properties
        public Blog Blog { get; set; } = null!;
        public Comment Comment { get; set; } = null!;
    }
}