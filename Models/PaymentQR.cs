using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("PaymentQR")]
    public class PaymentQR
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long QrId { get; set; }

        [Required]
        [MaxLength(255)]
        [ForeignKey(nameof(Models.Bank))]
        public string BankCode { get; set; } = string.Empty;

        [Required]
        [ForeignKey(nameof(Models.Payment))]
        public long PaymentId { get; set; }

        [Required]
        [MaxLength(255)]
        public string QrProvider { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string QrContent { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string ScanRefCode { get; set; } = string.Empty;

        [Required]
        public DateTime ExpiredAt { get; set; }

        // Navigation properties
        public Bank Bank { get; set; } = null!;
        public Payment Payment { get; set; } = null!;
    }
}