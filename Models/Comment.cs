using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("Comment")]
    public class Comment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid CommentId { get; set; }

        [ForeignKey(nameof(Models.User))]
        public Guid UserId { get; set; }

        [Required]
        public string Message { get; set; } = string.Empty;
        public bool IsBan { get; set; } = false;


        [Required]
        public DateTime CreateAt { get; set; } = DateTime.Now;

        public DateTime? UpdateAt { get; set; }

        [ForeignKey(nameof(Comment))]
        public Guid? ParentCommentId { get; set; }

        // Navigation properties
        public User? User { get; set; } = null!;
        public Comment? ParentComment { get; set; }
        public ICollection<Comment>? ChildComments { get; set; } = new List<Comment>();
        public ICollection<CommentInteraction> Interactions { get; set; } = new List<CommentInteraction>();
        public ExamComment? ExamComment { get; set; } = null!;
        public SubmissionComment? SubmissionComment { get; set; } = null!;
        public PracticeComment? PracticeComment { get; set; } = null!;
        public BlogComment? BlogComment { get; set; } = null!;

        internal async Task GetByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}