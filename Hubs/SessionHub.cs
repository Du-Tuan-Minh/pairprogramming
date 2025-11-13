using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using RealTimeCollaborativeApp.Dtos.Hub;
using RealTimeCollaborativeApp.Repositories.Interfaces;
using RealTimeCollaborativeApp.Services.Implementations;
using RealTimeCollaborativeApp.Services.Interfaces;
using RealTimeCollaborativeApp.Services.Realtime;
using RealTimeCollaborativeApp.Services.ServiceManager;

namespace RealTimeCollaborativeApp.Hubs;

[Authorize]
public class SessionHub : Hub
{
    private readonly SessionRealtimeState _state;
    private readonly ISessionRepository _sessionRepo;
    private readonly ISessionParticipantRepository _participantRepo;
    private readonly IServiceManager _services;
    private readonly IPairSessionService _pairSessionService;
    
    public SessionHub(SessionRealtimeState state,
                      ISessionRepository sessionRepo,
                      ISessionParticipantRepository participantRepo,
                      IServiceManager services,
                      IPairSessionService pairSessionService )
    {
        _state = state;
        _sessionRepo = sessionRepo;
        _participantRepo = participantRepo;
        _services = services;
        _pairSessionService = pairSessionService;
    }

    public async Task JoinSession(Guid sessionId)
    {
        var userId = _pairSessionService.GetCurrentUserId();

        if (!await _pairSessionService.ValidateActiveAndParticipantAsync(sessionId, userId))
            return;

        await Groups.AddToGroupAsync(Context.ConnectionId, sessionId.ToString());
        await Clients.Group(sessionId.ToString())
            .SendAsync("UserJoined", Context.UserIdentifier ?? Context.User?.Identity?.Name, DateTime.Now);
    }

    public async Task LeaveSession(Guid sessionId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, sessionId.ToString());
        await Clients.Group(sessionId.ToString())
            .SendAsync("UserLeft", Context.UserIdentifier ?? Context.User?.Identity?.Name, DateTime.Now);
    }
  
    public async Task RequestControl(Guid sessionId)
    {
        var userId = _pairSessionService.GetCurrentUserId();

        if (!await _pairSessionService.ValidateActiveAndParticipantAsync(sessionId, userId))
        {
            await Clients.Caller.SendAsync("ControlDenied", userId);
            return;
        }

        if (_state.TryRequestControl(sessionId, userId))
            await Clients.Group(sessionId.ToString()).SendAsync("ControlGranted", userId);
        else
            await Clients.Caller.SendAsync("ControlDenied", userId);
    }

    public async Task ReleaseControl(Guid sessionId)
    {
        var userId = _pairSessionService.GetCurrentUserId();

        if (_state.ReleaseControl(sessionId, userId))
            await Clients.Group(sessionId.ToString()).SendAsync("ControlReleased", userId);
    }

    public async Task UpdateCursor(Guid sessionId, CursorPayload payload)
    {
        var userId = _pairSessionService.GetCurrentUserId();
        if (await _pairSessionService.ValidateActiveAndParticipantAsync(sessionId, userId))
            await Clients.OthersInGroup(sessionId.ToString()).SendAsync("CursorUpdated", userId, payload);
    }

    public async Task ApplyChange(Guid sessionId, CodeChange change)
    {
        var userId = _pairSessionService.GetCurrentUserId();

        if (!await _pairSessionService.ValidateActiveAndParticipantAsync(sessionId, userId))
            return;

        var editor = _state.GetEditor(sessionId);
        if (editor.HasValue && editor.Value != userId)
        {
            await Clients.Caller.SendAsync("ChangeRejected", new { reason = "no_control" });
            return;
        }

        var currentVersion = _state.GetVersion(sessionId);
        if (change.Version != currentVersion)
        {
            await Clients.Caller.SendAsync("ChangeRejected", new { reason = "version_mismatch", expected = currentVersion });
            return;
        }

        var newVersion = _state.IncrementVersion(sessionId);
        await Clients.OthersInGroup(sessionId.ToString())
            .SendAsync("ChangeApplied", new { version = newVersion, change, author = userId });
    }

    public async Task SendMessage(Guid sessionId, string message)
    {
        var userId = _pairSessionService.GetCurrentUserId();

        if (await _pairSessionService.ValidateActiveAndParticipantAsync(sessionId, userId))
            await Clients.OthersInGroup(sessionId.ToString())
                .SendAsync("MessageReceived", new { userId, message, at = DateTime.Now });
    }
}
