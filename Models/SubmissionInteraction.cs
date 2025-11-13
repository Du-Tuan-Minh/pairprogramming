using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("SubmissionInteraction")]
    public class SubmissionInteraction : Interaction
    {
        [ForeignKey(nameof(Models.Submission))]
        public Guid SubmissionId { get; set; }


        // Navigation properties
        public Submission Submission { get; set; } = null!;
    }
}