using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("Payment")]
    public class Payment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long PaymentId { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(255)]
        public string PaymentMethod { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string Provider { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string Status { get; set; } = string.Empty;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? CompletedAt { get; set; }

        [Required]
        [MaxLength(255)]
        public string ReferenceCode { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        [MaxLength(3)]
        public string Currency { get; set; } = "USD";

        [Required]
        [ForeignKey(nameof(Models.User))]
        public Guid UserId { get; set; }

        // Navigation properties
        public User User { get; set; } = null!;
        public ICollection<PaymentCard> PaymentCards { get; set; } = new List<PaymentCard>();
        public ICollection<PaymentQR> PaymentQRs { get; set; } = new List<PaymentQR>();
        public ICollection<PaymentLog> PaymentLogs { get; set; } = new List<PaymentLog>();
    }
}