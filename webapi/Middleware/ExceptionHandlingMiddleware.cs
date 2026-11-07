using System.Text.Json;
using webapi.Application.Auth;
using webapi.Domain.Exceptions;

namespace webapi.Middleware;

/// <summary>
/// Translates known exception types into JSON error responses with a stable shape
/// ({ type, title, detail }) that the Blazor client deserialises into ApiError.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (InvalidCredentialsException ex)
        {
            await WriteError(context, StatusCodes.Status401Unauthorized, "authentication_error", "Authentication failed", ex.Message);
        }
        catch (DomainException ex)
        {
            await WriteError(context, StatusCodes.Status409Conflict, "domain_error", "Business rule violation", ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);
            await WriteError(context, StatusCodes.Status500InternalServerError, "server_error", "Unexpected error", "An unexpected error occurred.");
        }
    }

    private static Task WriteError(HttpContext context, int statusCode, string type, string title, string detail)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        return context.Response.WriteAsync(JsonSerializer.Serialize(new { type, title, detail }, JsonOptions));
    }
}
