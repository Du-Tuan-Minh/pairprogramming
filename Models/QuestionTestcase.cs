using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("QuestionTestcase")]
    public class QuestionTestcase
    {

        [ForeignKey("Question")]
        public Guid QuestionId { get; set; }


        [ForeignKey("Testcase")]
        public Guid TestcaseId { get; set; }

        // Navigation properties
        public Question Question { get; set; } = null!;
        public Testcase Testcase { get; set; } = null!;
    }
}