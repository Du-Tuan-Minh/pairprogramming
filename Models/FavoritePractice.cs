using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    public class FavoritePractice
    {
        [ForeignKey(nameof(Models.User))]
        public Guid UserId { get; set; }
        [ForeignKey(nameof(Models.Practice))]
        public Guid PracticeId { get; set; }
        // Navigation properties
        public User User { get; set; } = null!;
        public Practice Practice { get; set; } = null!;
    }
}
