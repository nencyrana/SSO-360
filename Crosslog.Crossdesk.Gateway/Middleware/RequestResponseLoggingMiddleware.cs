using Serilog;

namespace Crosslog.Crossdesk.Gateway.Middleware;

internal class RequestResponseLoggingMiddleware(RequestDelegate next)
{
    private readonly RequestDelegate _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        // Log Incoming Request
        Log.Information("Incoming Request: {Method} {Path}", context.Request.Method, context.Request.Path);

        await _next(context);

        // Log Outgoing Response
        Log.Information("Outgoing Response: {StatusCode}", context.Response.StatusCode);
    }
}