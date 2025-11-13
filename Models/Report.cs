using RealTimeCollaborativeApp.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("Report")]
    public class Report
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid ReportId { get; set; }

        [ForeignKey(nameof(Models.User))]
        public Guid UserId { get; set; }

        [Required]
        public string Message { get; set; } = string.Empty;

        [Required]
        public DateTime CreateAt { get; set; } = DateTime.Now;
        [Required]
        public ReportType Type { get; set; }
        [Required]
        public Guid? ReportedItemId { get; set; }
        // Navigation properties
        public User? User { get; set; } = null!;

    }
}