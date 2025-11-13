using RealTimeCollaborativeApp.Dtos;
using System.ComponentModel.DataAnnotations;

namespace RealTimeCollaborativeApp.Dtos.Pairprogramming;

public class PairSessionCreateDto
{
    [Required]
    public Guid HostUserId { get; set; }
    public int ExpireMinutes { get; set; } = 60;
}

public class PairSessionDto
{
    public Guid SessionId { get; set; }
    public Guid HostUserId { get; set; }
    public DateTime CreateAt { get; set; }
    public DateTime ExpireAt { get; set; }
    public bool IsActive { get; set; }
    public string InviteCode { get; set; } = string.Empty;
    public IEnumerable<Guid> ParticipantIds { get; set; } = new List<Guid>();
}

public class PairSessionJoinDto
{
    [Required]
    public string InviteCode { get; set; } = string.Empty;
}

public class PairSessionLeaveDto
{
    [Required]
    public Guid UserId { get; set; }
}

public class PairSessionHistoryItemDto
{
    public Guid SessionId { get; set; }
    public DateTime CreateAt { get; set; }
    public DateTime ExpireAt { get; set; }
    public bool IsActive { get; set; }
    public string InviteCode { get; set; } = string.Empty;
}

public class ChatSendRequest
{
    [Required]
    public Guid UserId { get; set; }
    [Required]
    public string Message { get; set; } = string.Empty;
}

public class ChatMessageDto
{
    public Guid UserId { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime SentAt { get; set; }
}

public class PairSessionUpdateDto
{
    public DateTime? ExpireAt { get; set; }
    public bool? IsActive { get; set; }
}

public class PracticeInSessionItemDto
{
    public Guid PracticeId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int SubmissionCount { get; set; }
    public DateTime LastSubmittedAt { get; set; }
}

public class PracticeSubmissionItemDto
{
    public Guid SubmissionId { get; set; }
    public Guid UserId { get; set; }
    public DateTime SubmitTime { get; set; }
    public string? Title { get; set; }
    public bool IsSolution { get; set; }
}

public class PracticeWithSubmissionsInSessionDto
{
    public Guid PracticeId { get; set; }
    public string Title { get; set; } = string.Empty;
    public List<PracticeSubmissionItemDto> Submissions { get; set; } = new();
}


public class PairProgrammingUserDto
{
    public Guid UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsOnline { get; set; }
    public int ExpScore { get; set; }
    public int? CodeLanguageId { get; set; }
    public string? CodeLanguageName { get; set; }
}

public class PairProgrammingUserQueryParams : PaginationDto
{
    public string? Search { get; set; }
    public int? MinExpScore { get; set; }
    public int? MaxExpScore { get; set; }
    public int? CodeLanguageId { get; set; }
}

public class SessionInvitationDto
{
    [Required]
    public List<string> Emails { get; set; } = new();
    public string? Message { get; set; }
}
