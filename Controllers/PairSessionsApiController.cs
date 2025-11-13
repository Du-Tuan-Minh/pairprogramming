using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealTimeCollaborativeApp.Dtos.Pairprogramming;
using RealTimeCollaborativeApp.Models;
using RealTimeCollaborativeApp.Services.Implementations;
using RealTimeCollaborativeApp.Services.Interfaces;
using RealTimeCollaborativeApp.Services.ServiceManager;

namespace RealTimeCollaborativeApp.Controllers
{
    [Route("api/PairSessions")]
    [ApiController]
    public class PairSessionsApiController : BaseController<PairSessionsApiController>
    {
        private readonly IPairSessionService _pairSessionService;

        public PairSessionsApiController(
            IServiceManager services,
            IPairSessionService pairSessionService,
            ILogger<PairSessionsApiController> logger
        ) : base(services, logger)
        {
            _pairSessionService = pairSessionService;
        }

        // Create session
        [HttpPost]
        [Authorize(Roles = "Practicer")]
        public async Task<IActionResult> Create()
        {
            var input = new PairSessionCreateDto
            {
                HostUserId = _pairSessionService.GetCurrentUserId(),
                ExpireMinutes = 60
            };

            var dto = await _pairSessionService.CreateAsync(input);

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,  
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddMinutes(input.ExpireMinutes) 
            };

            Response.Cookies.Append("SessionId", dto.SessionId.ToString(), cookieOptions);
            return Ok(dto);
        }

        // Join by invite code
        [HttpPost("join")]
        [Authorize(Roles = "Practicer")]
        public async Task<IActionResult> Join([FromBody] PairSessionJoinDto input)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var UserId = _pairSessionService.GetCurrentUserId();

            var dto = await _pairSessionService.JoinAsync(input, UserId);
            return Ok(dto);
        }

        // Send invitation to join session
        [HttpPost("invite")]
        [Authorize(Roles = "Practicer")]
        public async Task<IActionResult> SendInvitation([FromBody] SessionInvitationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var senderId = _pairSessionService.GetCurrentUserId();

            if (!TryGetSessionIdFromCookie(out var sessionId, out var errorResult))
                return errorResult;

            var accessToken = Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

            try
            {
                await _pairSessionService.SendInvitationAsync(dto, senderId, sessionId, accessToken);
                return Ok(200);
            }
            catch (KeyNotFoundException)
            {
                return BadRequest("Session not found.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send invitation");
                return StatusCode(500, "Internal server error");
            }
        }

        // Leave session
        [HttpPost("leave")]
        [Authorize(Roles = "Practicer")]
        public async Task<IActionResult> Leave()
        {
            Guid currentUserId = _pairSessionService.GetCurrentUserId();

            if (!TryGetSessionIdFromCookie(out var sessionId, out var errorResult))
                return errorResult;

            var ok = await _pairSessionService.LeaveAsync(sessionId, currentUserId);
            if (!ok) return NotFound(404);
            return Ok(200);
        }

        // View history
        [HttpGet("history")]
        [Authorize(Roles = "Practicer")]
        public async Task<IActionResult> History()
        {
            var effectiveUserId = _pairSessionService.GetCurrentUserId();

            var items = await _pairSessionService.GetHistoryAsync(effectiveUserId);
            return Ok(items);
        }


        [HttpGet("practices")]
        [Authorize(Roles = "Practicer")]
        public async Task<IActionResult> GetPractices()
        {

            if (!TryGetSessionIdFromCookie(out var sessionId, out var errorResult))
                return errorResult;

            var items = await _pairSessionService.GetPracticesInSessionAsync(sessionId);
            return Ok(items);
        }

        [HttpGet("practices/detail")]
        [Authorize(Roles = "Practicer")]
        public async Task<IActionResult> GetPracticesWithSubmissions()
        {
            if (!TryGetSessionIdFromCookie(out var sessionId, out var errorResult))
                return errorResult;

            var items = await _pairSessionService.GetPracticesWithSubmissionsInSessionAsync(sessionId);
            return Ok(items);
        }


        [HttpGet("pair-programming")]
        public async Task<IActionResult> GetPairProgrammingUsers(PairProgrammingUserQueryParams queryParams)
        {
            try
            {
                var result = await _pairSessionService.GetPairProgrammingUsersAsync(queryParams);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting pair programming users list");
                return StatusCode(500, "An error occurred while fetching pair programming users");
            }
        }
    }
}
