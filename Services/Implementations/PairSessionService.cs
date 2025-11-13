using AutoMapper;
using Azure;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using RealTimeCollaborativeApp.Dtos.Pairprogramming;
using RealTimeCollaborativeApp.ExternalServices;
using RealTimeCollaborativeApp.ExternalServices.NotificationSender.Interfaces;
using RealTimeCollaborativeApp.ExternalServices.NotificationSender.Models;
using RealTimeCollaborativeApp.Hubs;
using RealTimeCollaborativeApp.Models;
using RealTimeCollaborativeApp.Models.Enums;
using RealTimeCollaborativeApp.Repositories.Interfaces;
using RealTimeCollaborativeApp.Repositories.RepositoryManager;
using RealTimeCollaborativeApp.Services.Implementations;
using RealTimeCollaborativeApp.Services.Interfaces;
using RealTimeCollaborativeApp.Services.Realtime;
using RealTimeCollaborativeApp.Utils;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RealTimeCollaborativeApp.Services.Implementations;

public class PairSessionService
    : BaseService<Session, PairSessionDto, PairSessionDto, PairSessionCreateDto, PairSessionUpdateDto>, IPairSessionService
{
    private readonly ISessionRepository _sessionRepo;
    private readonly ISessionParticipantRepository _participantRepo;
    private readonly ISubmissionRepository _submissionRepo;
    private readonly IMapper _mapper;
    private readonly IUserRepository _userRepository;
    private readonly IHubContext<SessionHub> _hubContext;
    private readonly SessionRealtimeState _state;
    private readonly ILogger<PairSessionService> _logger;
    private readonly IHttpClientFactory _httpClientFactory;

    public PairSessionService(
        IUserRepository userRepository,
        IHubContext<SessionHub> hubContext,
        ISessionRepository sessionRepo,
        ISessionParticipantRepository participantRepo,
        SessionRealtimeState state,
        IUnitOfWork uow,
        ILogger<PairSessionService> logger,
        IMapper mapper,
        IConfiguration config,
        IHttpContextAccessor httpContextAccessor,
        IHttpClientFactory httpClientFactory)
        : base(uow, logger, mapper, httpContextAccessor)
    {
        _sessionRepo = uow.GetRepository<ISessionRepository>();
        _participantRepo = uow.GetRepository<ISessionParticipantRepository>();
        _submissionRepo = uow.GetRepository<ISubmissionRepository>();
        _userRepository = uow.GetRepository<IUserRepository>();
        _mapper = mapper;
        _hubContext = hubContext;
        _state = state;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<PairSessionDto> CreateAsync(PairSessionCreateDto dto)
    {
        var session = _mapper.Map<Session>(dto);
        session.SessionId = Guid.NewGuid();
        session.InviteCode = await GenerateUniqueInviteCode();
        session.Participants = new List<SessionParticipant>
        {
            new()
            {
                 UserId = dto.HostUserId
            }
        };
        await _sessionRepo.AddAsync(session);
        await _uow.SaveChangesAsync();

        return _mapper.Map<PairSessionDto>(session);
    }

    public async Task<PairSessionDto> JoinAsync(PairSessionJoinDto dto, Guid userId)
    {
        var session = await _sessionRepo.GetByInviteCodeAsync(dto.InviteCode)
                      ?? throw new KeyNotFoundException("Session not found");

        if (!session.IsActive || session.ExpireAt <= DateTime.UtcNow)
            throw new InvalidOperationException("Session is inactive or expired");

        if (session.Participants.Count >= 2)
            throw new InvalidOperationException("Session is full");

        var alreadyJoined = session.Participants.Any(p => p.UserId == userId);
        if (alreadyJoined)
            return _mapper.Map<PairSessionDto>(session);

        session.Participants.Add(new SessionParticipant
        {
            UserId = userId
        });

        await _uow.SaveChangesAsync();
        return _mapper.Map<PairSessionDto>(session);
    }

    public async Task<bool> LeaveAsync(Guid sessionId, Guid userId)
    {
        var participant = (await _participantRepo.FindAsync(p => p.SessionId == sessionId && p.UserId == userId)).FirstOrDefault();
        if (participant == null) return false;
        _participantRepo.Remove(participant);
        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<PairSessionHistoryItemDto>> GetHistoryAsync(Guid userId)
    {
        var sessions = await _sessionRepo.GetHistoryByUserAsync(userId);
        return _mapper.Map<IEnumerable<PairSessionHistoryItemDto>>(sessions);
    }

    public async Task<IEnumerable<PracticeInSessionItemDto>> GetPracticesInSessionAsync(Guid sessionId)
    {
        var currentUserId = GetCurrentUserId();

        var submissions = await _submissionRepo.GetPracticeSubmissionsBySessionAndUserAsync(sessionId, currentUserId);

        if (!submissions.Any())
            return new List<PracticeInSessionItemDto>(); // Return empty list instead of throwing

        var result = submissions
            .Where(s => s.PracticeSubmission?.Practice != null)
            .GroupBy(s => new
            {
                s.PracticeSubmission.PracticeId,
                s.PracticeSubmission.Practice.Title
            })
            .Select(g => new PracticeInSessionItemDto
            {
                PracticeId = g.Key.PracticeId,
                Title = g.Key.Title,
                SubmissionCount = g.Count(),
                LastSubmittedAt = g.Max(x => x.SubmitTime)
            })
            .OrderByDescending(x => x.LastSubmittedAt)
            .ToList();

        return result;
    }

    public async Task<IEnumerable<PracticeWithSubmissionsInSessionDto>> GetPracticesWithSubmissionsInSessionAsync(Guid sessionId)
    {
        var session = await _sessionRepo.GetByIdAsync(sessionId) ?? throw new KeyNotFoundException("Session not found");
        var currentUserId = GetCurrentUserId();
        var submissions = await _submissionRepo.GetPracticeSubmissionsBySessionAndUserAsync(sessionId, currentUserId);

        var result = submissions
            .Where(s => s.PracticeSubmission?.Practice != null)
            .GroupBy(s => new { s.PracticeSubmission.PracticeId, s.PracticeSubmission.Practice.Title })
            .Select(g => new PracticeWithSubmissionsInSessionDto
            {
                PracticeId = g.Key.PracticeId,
                Title = g.Key.Title,
                Submissions = _mapper.Map<List<PracticeSubmissionItemDto>>(
                    g.OrderByDescending(x => x.SubmitTime).ToList())
            })
            .OrderByDescending(x => x.Submissions.FirstOrDefault()?.SubmitTime)
            .ToList();

        return result;
    }

    public async Task<string> GenerateUniqueInviteCode()
    {
        const int length = 8;
        string code;
        do
        {
            code = Guid.NewGuid().ToString("N")[..length].ToUpper();
        } while (await _sessionRepo.GetByInviteCodeAsync(code) != null);

        return code;
    }

    public async Task SendInvitationAsync(SessionInvitationDto dto, Guid senderId, Guid sessionId, string accessToken)
    {
       
        var session = await _sessionRepo.GetByIdAsync(sessionId)
                      ?? throw new KeyNotFoundException("Session not found");
        if (!session.IsActive) throw new InvalidOperationException("Session is not active");

        //get sender
        var sender = await _userRepository.GetByIdAsync(senderId)
                     ?? throw new KeyNotFoundException("Sender not found");
        var senderName = !string.IsNullOrEmpty(sender.Profile?.FirstName)
                         ? $"{sender.Profile.FirstName} {sender.Profile.LastName}".Trim()
                         : !string.IsNullOrEmpty(sender.Email)
                           ? sender.Email.Split('@')[0]
                           : "Unknown Sender";

        //get recipients
        var recipients = (dto.Emails?.Where(e => !string.IsNullOrWhiteSpace(e)).Select(e => e.Trim().ToLowerInvariant())
                          ?? await _userRepository.GetAllAsQueryable()
                              .Where(u => !string.IsNullOrEmpty(u.Email))
                              .Select(u => u.Email!)
                              .ToListAsync())
                          .ToList();

        if (!recipients.Any()) throw new InvalidOperationException("No valid recipients");

        //send notification
        await SendNotificationViaApiAsync(session, senderId, recipients, accessToken);
    }

    public async Task SendNotificationViaApiAsync(Session session, Guid senderId, List<string> recipients, string accessToken)
    {
        var payload = new
        {
            type = "Firebase",
            recipients,
            title = "You're invited to a Pair Programming Session",
            body = $"<h2>Pair Programming Invitation</h2><p>Invite Code: <b>{session.InviteCode}</b></p>",
            data = new { sessionId = session.SessionId.ToString(), inviteCode = session.InviteCode, senderId = senderId.ToString() },
            batchSize = 0
        };

        var client = _httpClientFactory.CreateClient("NotificationApi");
        if (!string.IsNullOrEmpty(accessToken))
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

        var response = await client.PostAsJsonAsync("api/Notification/send/notify", payload);
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new Exception($"Failed to send notification: {response.StatusCode}, {errorContent}");
        }
    }

    public async Task<PagedResult<PairProgrammingUserDto>> GetPairProgrammingUsersAsync(PairProgrammingUserQueryParams queryParams)
    {
        var query = _uow.GetRepository<IUserRepository>()
            .GetAllAsQueryable()
            .Include(u => u.Profile)
            .Include(u => u.Submissions)
                .ThenInclude(s => s.CodeLanguage)
            .AsNoTracking();

        if (!string.IsNullOrEmpty(queryParams.Search))
        {
            var searchTerm = queryParams.Search.ToLower();
            query = query.Where(u =>
                u.Email.ToLower().Contains(searchTerm) ||
                (u.Profile != null &&
                 (u.Profile.FirstName.ToLower().Contains(searchTerm) ||
                  u.Profile.LastName.ToLower().Contains(searchTerm)))
            );
        }

        if (queryParams.MinExpScore.HasValue)
            query = query.Where(u => u.ExpScore >= queryParams.MinExpScore.Value);

        if (queryParams.MaxExpScore.HasValue)
            query = query.Where(u => u.ExpScore <= queryParams.MaxExpScore.Value);

        if (queryParams.CodeLanguageId.HasValue)
        {
            query = query.Where(u => u.Submissions.Any(s => s.CodeLanguageId == queryParams.CodeLanguageId.Value));
        }

        // Project to DTO with latest submission's language
        var resultQuery = query
            .OrderByDescending(u => u.ExpScore)
            .Select(user => new PairProgrammingUserDto
            {
                UserId = user.UserId,
                FirstName = user.Profile.FirstName,
                LastName = user.Profile.LastName,
                Email = user.Email,
                IsOnline = user.IsOnline,
                ExpScore = user.ExpScore,
                CodeLanguageId = user.Submissions
                    .OrderByDescending(s => s.SubmitTime)
                    .Select(s => (int?)s.CodeLanguageId)
                    .FirstOrDefault(),
                CodeLanguageName = user.Submissions
                    .OrderByDescending(s => s.SubmitTime)
                    .Select(s => s.CodeLanguage.Name)
                    .FirstOrDefault()
            });

        return await resultQuery.ToPagedResultAsync(GetPagingQuery());
    }

    public async Task<bool> ValidateActiveAndParticipantAsync(Guid sessionId, Guid userId)
    {
        var session = await _sessionRepo.GetByIdAsync(sessionId);
        if (session == null)
            return false;

        if (!session.IsActive || session.ExpireAt <= DateTime.UtcNow)
        {
            session.IsActive = false;
            await _uow.SaveChangesAsync();

            // Cleanup realtime state
            _state.ReleaseControl(sessionId, Guid.Empty);
            _state.ResetVersion(sessionId);
            await _hubContext.Clients.Group(sessionId.ToString())
                .SendAsync("SessionClosed");
            return false;
        }

        // Kiểm tra user có trong session không
        var participants = await _participantRepo.FindAsync(
      p => p.SessionId == sessionId && p.UserId == userId
  );
        var isParticipant = participants.Any();

        return isParticipant;
    }
}
