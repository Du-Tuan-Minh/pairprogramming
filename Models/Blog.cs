using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("Blog")]
    public class Blog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid BlogId { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(255)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        [ForeignKey(nameof(User))]
        public Guid? AuthorId { get; set; }
        public bool IsBan { get; set; } = false;

        [Required]
        public DateTime CreateAt { get; set; } = DateTime.Now;

        public DateTime? UpdateAt { get; set; }

        // Navigation properties
        public User? Author { get; set; } = null!;
        public ICollection<BlogComment> Comments { get; set; } = new List<BlogComment>();
        public ICollection<BlogInteraction> Interactions { get; set; } = new List<BlogInteraction>();
        public ICollection<BlogTag>? BlogTags { get; set; } = new List<BlogTag>();
    }
}