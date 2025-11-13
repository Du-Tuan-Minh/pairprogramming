using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("PracticeTestcase")]
    public class PracticeTestcase
    {

        [ForeignKey("Practice")]
        public Guid PracticeId { get; set; }


        [ForeignKey("Testcase")]
        public Guid TestcaseId { get; set; }

        // Navigation properties
        public Practice Practice { get; set; } = null!;
        public Testcase Testcase { get; set; } = null!;
    }
}