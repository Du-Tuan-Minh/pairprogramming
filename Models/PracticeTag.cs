using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("PracticeTag")]
    public class PracticeTag
    {

        [ForeignKey("Practice")]
        public Guid PracticeId { get; set; }


        [ForeignKey("Tag")]
        public Guid TagId { get; set; }

        // Navigation properties
        public Practice Practice { get; set; } = null!;
        public Tag Tag { get; set; } = null!;
    }
}