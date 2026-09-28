using System.Net;
using System.Text.Json;
using FluentValidation;
using LinearFactory.Application.Exceptions;

namespace LinearFactory.Api.Middleware;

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
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        _logger.LogError(exception, "An unhandled exception occurred");

        var (statusCode, message, errors) = exception switch
        {
            NotFoundException ex => (HttpStatusCode.NotFound, ex.Message, (IEnumerable<string>?)null),
            BadRequestException ex => (HttpStatusCode.BadRequest, ex.Message, null),
            InsufficientStockException ex => (HttpStatusCode.Conflict, ex.Message, null),
            ForbiddenException ex => (HttpStatusCode.Forbidden, ex.Message, null),
            ValidationException ex => (HttpStatusCode.BadRequest, "Validation failed", ex.Errors.Select(e => e.ErrorMessage)),
            UnauthorizedAccessException ex => (HttpStatusCode.Unauthorized, ex.Message, null),
            _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred.", null)
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = new
        {
            statusCode = (int)statusCode,
            message,
            errors
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        }));
    }
}
