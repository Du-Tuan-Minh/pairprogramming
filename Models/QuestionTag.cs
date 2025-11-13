using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace RealTimeCollaborativeApp.Models;

public class QuestionTag
{

    [ForeignKey("Question")]
    public Guid QuestionId { get; set; }


    [ForeignKey("Tag")]
    public Guid TagId { get; set; }

    // Navigation properties
    public Question Question { get; set; } = null!;
    public Tag Tag { get; set; } = null!;
}