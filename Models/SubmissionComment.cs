using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("SubmissionComment")]
    public class SubmissionComment
    {

        [ForeignKey("Submission")]
        public Guid SubmissionId { get; set; }


        [ForeignKey("Comment")]
        public Guid CommentId { get; set; }

        // Navigation properties
        public Submission Submission { get; set; } = null!;
        public Comment Comment { get; set; } = null!;
    }
}