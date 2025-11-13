
using RealTimeCollaborativeApp.Models.Enums;

namespace RealTimeCollaborativeApp.Dtos.Practice
{
    public class PracticeResponseDto
    {
        public Guid PracticeId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool IsBan { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime? UpdateAt { get; set; }
        public Guid CreateBy { get; set; }
        public Guid? UpdateBy { get; set; }
        public PracticeLevel Level { get; set; }
        public int? Score { get; set; }

        // Related data
        public List<TagDto>? Tags { get; set; }
        public List<TestcaseDto>? Testcases { get; set; }
        public List<HintDto>? Hints { get; set; }
    }

    public class TagDto
    {
        public Guid TagId { get; set; }
        public string TagName { get; set; } = string.Empty;
    }

    public class TestcaseDto
    {
        public Guid TestcaseId { get; set; }
        public string InputData { get; set; } = string.Empty;
        public string ExpectedOutput { get; set; } = string.Empty;
    }

    public class HintDto
    {
        public Guid HintId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}