using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("PracticeHint")]
    public class PracticeHint
    {

        [ForeignKey("Practice")]
        public Guid PracticeId { get; set; }


        [ForeignKey("Hint")]
        public Guid HintId { get; set; }

        // Navigation properties
        public Practice Practice { get; set; } = null!;
        public Hint Hint { get; set; } = null!;
    }
}