using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models;

public class PracticeComment
{

    [ForeignKey("Practice")]
    public Guid PracticeId { get; set; }

    [ForeignKey("Comment")]
    public Guid CommentId { get; set; }
    public Practice Practice { get; set; } = null!;
    public Comment Comment { get; set; } = null!;
}