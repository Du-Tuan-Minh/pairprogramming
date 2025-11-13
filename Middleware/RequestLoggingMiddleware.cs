
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace RealTimeCollaborativeApp.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    // ✅ Limit read sizes to prevent large payload memory pressure
    private const int MaxLogBodySize = 1024 * 8; // 8 KB
    private const long MaxSkipSize = 1024 * 50; // 50 KB — skip logging if body larger

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var request = context.Request;
        string requestBody = string.Empty;

        // ✅ Read request body safely (skip or truncate large payloads)
        if (request.ContentLength is > 0 && request.ContentLength <= MaxSkipSize)
        {
            request.EnableBuffering();
            using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
            var buffer = await reader.ReadToEndAsync();
            requestBody = buffer.Length > MaxLogBodySize
                ? buffer[..MaxLogBodySize] + "…(truncated)"
                : buffer;
            request.Body.Position = 0;
        }
        else if (request.ContentLength > MaxSkipSize)
        {
            requestBody = $"[Skipped body: {request.ContentLength / 1024:N0} KB file upload]";
        }

        // ✅ Avoid buffering large responses entirely
        bool shouldBufferResponse = !IsStreamResponse(context);
        var originalBody = context.Response.Body;

        if (shouldBufferResponse)
        {
            await using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            await _next(context);

            // ✅ Skip writing to body for 204/304
            if (context.Response.StatusCode == StatusCodes.Status204NoContent ||
                context.Response.StatusCode == StatusCodes.Status304NotModified)
            {
                stopwatch.Stop();
          
                context.Response.Body = originalBody;
                return;
            }

            // ✅ Read response body safely
            context.Response.Body.Seek(0, SeekOrigin.Begin);
            var responseText = await new StreamReader(context.Response.Body).ReadToEndAsync();
            if (responseText.Length > MaxLogBodySize)
                responseText = responseText[..MaxLogBodySize] + "…(truncated)";
            context.Response.Body.Seek(0, SeekOrigin.Begin);

            stopwatch.Stop();

         

            await responseBody.CopyToAsync(originalBody);
        }
        else
        {
            // ✅ For streaming / large files
            await _next(context);
            stopwatch.Stop();

         
        }
    }

    /// <summary>
    /// Checks if the response is a large stream (e.g., file, binary, etc.)
    /// </summary>
    private static bool IsStreamResponse(HttpContext context)
    {
        // Skip buffering for file downloads or large binary content types
        if (context.Response.ContentType == null) return false;

        return context.Response.ContentType.Contains("application/octet-stream", StringComparison.OrdinalIgnoreCase)
            || context.Response.ContentType.Contains("multipart/", StringComparison.OrdinalIgnoreCase)
            || context.Response.ContentType.Contains("video/", StringComparison.OrdinalIgnoreCase)
            || context.Response.ContentType.Contains("image/", StringComparison.OrdinalIgnoreCase)
            || context.Response.ContentType.Contains("application/pdf", StringComparison.OrdinalIgnoreCase);
    }
}
