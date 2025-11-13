
using RealTimeCollaborativeApp.Models.Enums;

namespace RealTimeCollaborativeApp.Dtos.Practice
{
    public class PracticeListDto
    {
        public Guid PracticeId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreateAt { get; set; }
        public PracticeLevel Level { get; set; }
        public int? Score { get; set; }
        
        // Related data
        public List<TagDto>? Tags { get; set; }
    }
}