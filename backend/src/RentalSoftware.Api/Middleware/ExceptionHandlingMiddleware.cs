using System.Text.Json;
using FluentValidation;
using RentalSoftware.Domain.Exceptions;

namespace RentalSoftware.Api.Middleware;

public class ExceptionHandlingMiddleware
{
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
        catch (Exception ex)
        {
            await HandleAsync(context, ex);
        }
    }

    private async Task HandleAsync(HttpContext context, Exception ex)
    {
        var (status, body) = ex switch
        {
            ValidationException v => (StatusCodes.Status400BadRequest,
                (object)new
                {
                    error = "Validation failed",
                    details = v.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(g => g.Key, g => g.Select(x => x.ErrorMessage).ToArray())
                }),

            NotFoundException nf => (StatusCodes.Status404NotFound,
                (object)new { error = nf.Message }),

            ConflictException c => (StatusCodes.Status409Conflict,
                (object)new { error = c.Message }),

            UnauthorizedException u => (StatusCodes.Status401Unauthorized,
                (object)new { error = u.Message }),

            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized,
                (object)new { error = "Unauthorized" }),

            _ => (StatusCodes.Status500InternalServerError,
                (object)new { error = "Internal server error" })
        };

        if (status == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(ex, "Unhandled exception on {Path}", context.Request.Path);
        }
        else
        {
            _logger.LogWarning("{Status} on {Path}: {Message}", status, context.Request.Path, ex.Message);
        }

        if (context.Response.HasStarted)
        {
            _logger.LogWarning("Response already started; cannot write error payload.");
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json";

        var json = JsonSerializer.Serialize(body);
        await context.Response.WriteAsync(json);
    }
}