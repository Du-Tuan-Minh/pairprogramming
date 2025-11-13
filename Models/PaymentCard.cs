using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("PaymentCard")]
    public class PaymentCard
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long CardId { get; set; }

        [Required]
        [MaxLength(255)]
        [ForeignKey(nameof(Models.Bank))]
        public string BankCode { get; set; } = string.Empty;

        [Required]
        [ForeignKey(nameof(Models.Payment))]
        public long PaymentId { get; set; }

        [Required]
        public int CardType { get; set; }

        [Required]
        [MaxLength(255)]
        public string MaskedCardNumber { get; set; } = string.Empty;

        [Required]
        public int ExpiryMonth { get; set; }

        [Required]
        public int ExpiryYear { get; set; }

        [Required]
        [MaxLength(255)]
        public string AuthCode { get; set; } = string.Empty;

        // Navigation properties
        public Bank Bank { get; set; } = null!;
        public Payment Payment { get; set; } = null!;
    }
}