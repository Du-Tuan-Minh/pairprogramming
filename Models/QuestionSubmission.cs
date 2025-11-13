using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace RealTimeCollaborativeApp.Models;

public class QuestionSubmission
{

    [ForeignKey("Question")]
    public Guid QuestionId { get; set; }


    [ForeignKey("Submission")]
    public Guid SubmissionId { get; set; }

    // Navigation properties
    public Submission Submission { get; set; } = null!;
    public Question Question { get; set; } = null!;

    // Just use for exam and contest when submit final result
    [DataType(DataType.DateTime)]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    [ForeignKey("ExamMember")]
    public Guid? ExamMemberId{ get; set; }
    public ExamMember? ExamMember;
}
