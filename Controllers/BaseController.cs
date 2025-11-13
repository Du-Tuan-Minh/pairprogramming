
using Microsoft.AspNetCore.Mvc;
using RealTimeCollaborativeApp.Services.ServiceManager;
using System.Diagnostics;
using System.Security.Claims;

namespace RealTimeCollaborativeApp.Controllers;

[ApiController]
[Produces("application/json")]
public abstract class BaseController<T> : ControllerBase where T : class
{
    protected readonly IServiceManager _services;
    protected readonly ILogger<T> _logger;
    protected BaseController(IServiceManager services, ILogger<T> logger)
    {
        _services = services;
        _logger = logger;
    }

    protected string? CurrentUserId => User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    protected string? CurrentUserName => User?.Identity?.Name;
    protected IEnumerable<string> CurrentUserRoles =>
        User?.FindAll(ClaimTypes.Role)?.Select(r => r.Value) ?? Enumerable.Empty<string>();

    protected List<string> GetModelErrors()
    {
        return ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage)
                ? e.Exception?.Message ?? ""
                : e.ErrorMessage)
            .Where(m => !string.IsNullOrWhiteSpace(m))
            .ToList();
    }

    protected bool TryGetSessionIdFromCookie(out Guid sessionId, out IActionResult errorResult)
    {
        sessionId = Guid.Empty;
        errorResult = null;

        if (!Request.Cookies.TryGetValue("SessionId", out var sessionIdStr) ||
            !Guid.TryParse(sessionIdStr, out sessionId))
        {
            errorResult = BadRequest("SessionId cookie is missing or invalid.");
            return false;
        }

        return true;
    }
}