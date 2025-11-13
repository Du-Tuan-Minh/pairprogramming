using System.ComponentModel.DataAnnotations;
using RealTimeCollaborativeApp.Dtos.Common;

namespace RealTimeCollaborativeApp.Dtos.PracticeSubmissions;

public class PracticeSubmissionListDto
{
    public Guid SubmissionId { get; set; }

    public NameSubmissionDto? Practice { get; set; }
    public string? Title { get; set; }
    public DateTime SubmitTime { get; set; }
    public bool IsSolution { get; set; }
    public NameIntSubmissionDto? CodeLanguage { get; set; }
}

public class PracticeSubmissionDetailDto : PracticeSubmissionListDto
{
    public string? Description { get; set; }
    public string? Content { get; set; }
    public IEnumerable<NameSubmissionDto> Tags { get; set; } = new List<NameSubmissionDto>();
}

public class PracticeSubmissionFilterDto
{
    public Guid? PracticeId { get; set; }
    public int? CodeLanguageId { get; set; }
    public bool? IsSolution { get; set; }
    public string? Keyword { get; set; }
}

public class PracticeSubmissionCreateDto
{
    [Required]
    public Guid PracticeId { get; set; }
    public int? CodeLanguageId { get; set; }
    [MaxLength(255)]
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Content { get; set; }
    public IEnumerable<Guid>? TagIds { get; set; }
}

public class PracticeSubmissionShareRequest
{
    public bool ConfirmPassed { get; set; }
}
