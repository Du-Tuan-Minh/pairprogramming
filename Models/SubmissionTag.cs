using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("SubmissionTag")]
    public class SubmissionTag
    {

        [ForeignKey("Submission")]
        public Guid SubmissionId { get; set; }


        [ForeignKey("Tag")]
        public Guid TagId { get; set; }

        // Navigation properties
        public Submission Submission { get; set; } = null!;
        public Tag Tag { get; set; } = null!;
    }
}