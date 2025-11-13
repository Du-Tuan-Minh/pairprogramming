using RealTimeCollaborativeApp.Dtos.Pairprogramming;
using RealTimeCollaborativeApp.Utils;

namespace RealTimeCollaborativeApp.Services.Interfaces;

public interface IPairSessionService : IBaseService<PairSessionDto, PairSessionDto, PairSessionCreateDto, PairSessionUpdateDto>
{
    Task<PairSessionDto> CreateAsync(PairSessionCreateDto dto);
    Task<PairSessionDto> JoinAsync(PairSessionJoinDto dto, Guid userId);
    Task<bool> LeaveAsync(Guid sessionId, Guid userId);
    Task<IEnumerable<PairSessionHistoryItemDto>> GetHistoryAsync(Guid userId);
    Task<IEnumerable<PracticeInSessionItemDto>> GetPracticesInSessionAsync(Guid sessionId);
    Task<IEnumerable<PracticeWithSubmissionsInSessionDto>> GetPracticesWithSubmissionsInSessionAsync(Guid sessionId);
    Task<string> GenerateUniqueInviteCode();
    Task<PagedResult<PairProgrammingUserDto>> GetPairProgrammingUsersAsync(PairProgrammingUserQueryParams queryParams);
    Task SendInvitationAsync(SessionInvitationDto dto, Guid senderId, Guid sessionId, string accessToken);
    Task<bool> ValidateActiveAndParticipantAsync(Guid sessionId, Guid userId);
}
