using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("QuestionHint")]
    public class QuestionHint
    {

        [ForeignKey("Question")]
        public Guid QuestionId { get; set; }


        [ForeignKey("Hint")]
        public Guid HintId { get; set; }

        // Navigation properties
        public Question Question { get; set; } = null!;
        public Hint Hint { get; set; } = null!;
    }
}