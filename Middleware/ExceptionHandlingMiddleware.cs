
using RealTimeCollaborativeApp.Constants;
using RealTimeCollaborativeApp.Dtos;
using System.Net;
using System.Text.Json;

namespace RealTimeCollaborativeApp.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ApiMessages.UnexpectedError);

            var response = new ApiResponse<object>(
                success: false,
                statusCode: (int)HttpStatusCode.InternalServerError,
                message: ex.Message,
                data: null,
                errors: new List<string> { ex.StackTrace ?? "" }
            );

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            await context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
        }
    }
}