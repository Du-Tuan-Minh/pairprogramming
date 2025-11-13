using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("Bank")]
    public class Bank
    {
        [Key]
        [MaxLength(255)]
        public string BankCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string BankName { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string NapasCode { get; set; } = string.Empty;

        [Required]
        public bool IsSupported { get; set; } = true;

        // Navigation properties
        public ICollection<PaymentCard> PaymentCards { get; set; } = new List<PaymentCard>();
        public ICollection<PaymentQR> PaymentQRs { get; set; } = new List<PaymentQR>();
    }
}