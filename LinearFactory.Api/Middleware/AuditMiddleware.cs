using System.Security.Claims;
using LinearFactory.Application.Interfaces;
using LinearFactory.Domain.Entities;

namespace LinearFactory.Api.Middleware;

public class AuditMiddleware
{
    private readonly RequestDelegate _next;

    public AuditMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IApplicationDbContext dbContext)
    {
        await _next(context);

        if (context.Request.Method != HttpMethods.Get && context.Response.StatusCode < 400)
        {
            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId != null)
            {
                var segments = context.Request.Path.Value?.Split('/').Where(s => !string.IsNullOrEmpty(s)).ToArray();
                var entityName = segments?.Length > 1 ? segments[1] : "Unknown";

                var audit = new AuditLog
                {
                    UserId = userId,
                    Action = context.Request.Method,
                    EntityName = entityName,
                    Timestamp = DateTime.UtcNow
                };

                dbContext.AuditLogs.Add(audit);
                await dbContext.SaveChangesAsync();
            }
        }
    }
}
