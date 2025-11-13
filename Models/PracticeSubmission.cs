using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace RealTimeCollaborativeApp.Models;

public class PracticeSubmission
{

    [ForeignKey("Practice")]
    public Guid PracticeId { get; set; }


    [ForeignKey("Submission")]
    public Guid SubmissionId { get; set; }

    // Navigation properties
    public Submission Submission { get; set; } = null!;
    public Practice Practice { get; set; } = null!;
}
