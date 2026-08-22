using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SceneSense.Application.Exceptions;

namespace SceneSense.API.Middleware;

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
        catch (MediaProcessingUnavailableException ex)
        {
            _logger.LogInformation(ex, "Processing requested for an external-only source");
            await WriteProblemDetailsAsync(context, StatusCodes.Status409Conflict, "Media processing unavailable", ex.Message, ex.SourceType);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Validation error");
            await WriteProblemDetailsAsync(context, StatusCodes.Status400BadRequest, "Validation error", ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            await WriteProblemDetailsAsync(context, StatusCodes.Status500InternalServerError, "An unexpected error occurred.", "The request could not be completed.");
        }
    }

    private static async Task WriteProblemDetailsAsync(HttpContext context, int status, string title, string detail, string? sourceType = null)
    {
        var problem = new ProblemDetails { Status = status, Title = title, Detail = detail };
        if (!string.IsNullOrWhiteSpace(sourceType))
            problem.Extensions["sourceType"] = sourceType;

        context.Response.StatusCode = status;
        context.Response.ContentType = "application/problem+json";
        await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
    }
}
