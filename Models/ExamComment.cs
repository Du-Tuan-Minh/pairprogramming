using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace RealTimeCollaborativeApp.Models;

public class ExamComment
{
    [ForeignKey("Comment")]
    public Guid CommentId { get; set; }


    [ForeignKey("Exam")]
    public Guid ExamId { get; set; }

    // Navigation properties
    public Comment Comment { get; set; } = null!;
    public Exam Exam { get; set; } = null!;
}