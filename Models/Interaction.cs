using RealTimeCollaborativeApp.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    public class Interaction
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid InteractionId { get; set; }
        [ForeignKey(nameof(Models.User))]
        public Guid UserId { get; set; }

        [Required]
        public InteractionType ActionType { get; set; }


        public DateTime? CreateAt { get; set; } = DateTime.Now;

        // Navigation properties
        public User User { get; set; } = null!;
    }
}