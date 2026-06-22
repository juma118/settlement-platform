using System.Net;
using System.Text.Json;
using SettlementPlatform.Application.Common.Exceptions;

namespace SettlementPlatform.Api.Middleware;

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
            var (status, title) = ex switch
            {
                NotFoundException => (HttpStatusCode.NotFound, "Resource not found"),
                ValidationException => (HttpStatusCode.BadRequest, "Validation failed"),
                ConflictException => (HttpStatusCode.Conflict, "Conflict"),
                _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred")
            };

            if (status == HttpStatusCode.InternalServerError)
                _logger.LogError(ex, "Unhandled exception");

            context.Response.StatusCode = (int)status;
            context.Response.ContentType = "application/problem+json";

            var payload = JsonSerializer.Serialize(new
            {
                type = $"https://httpstatuses.io/{(int)status}",
                title,
                status = (int)status,
                detail = status == HttpStatusCode.InternalServerError ? "See server logs for details." : ex.Message
            });

            await context.Response.WriteAsync(payload);
        }
    }
}
