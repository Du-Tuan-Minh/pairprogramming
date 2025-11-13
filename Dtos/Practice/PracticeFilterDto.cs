

using RealTimeCollaborativeApp.Models.Enums;

namespace RealTimeCollaborativeApp.Dtos.Practice
{
    /// <summary>
    /// Single unified filter DTO for Practice queries
    /// </summary>
    public class PracticeFilterDto
    {
        // Search
        public string? SearchTerm { get; set; }
        
        // Filters
        public PracticeLevel? Level { get; set; }
        public bool? IsActive { get; set; }
        public Guid? CreatorId { get; set; }
        public List<Guid>? TagIds { get; set; }
        
        // Pagination
        public int Page { get; set; }
        public int PageSize { get; set;}
        
        // Sorting - clear options: "title", "createat", "level", "score"
        public string SortBy { get; set; } = "createat";
        public bool SortDescending { get; set; } = true;
    }
}
