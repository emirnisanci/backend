using Microsoft.EntityFrameworkCore;
using PlanIn.DataAccess.EF.Contexts;
using System.Security.Claims;

namespace PlanIn.API.Middleware;

/// <summary>
/// Middleware that checks if authenticated users are banned on every request.
/// If a user is banned after logging in, their token is invalidated and they receive 401.
/// </summary>
public class BanCheckMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<BanCheckMiddleware> _logger;

    public BanCheckMiddleware(RequestDelegate next, ILogger<BanCheckMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, BaseContext dbContext)
    {
        // Only check authenticated users
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var userIdClaim = context.User.FindFirst("Id")?.Value;
            
            if (int.TryParse(userIdClaim, out int userId))
            {
                // Check if user is banned in database
                var user = await dbContext.Users
                    .AsNoTracking()
                    .Where(u => u.Id == userId)
                    .Select(u => new { u.IsBanned, u.BanReason })
                    .FirstOrDefaultAsync();

                if (user != null && user.IsBanned)
                {
                    _logger.LogWarning("🚫 Banned user attempted to access API. UserId: {UserId}", userId);
                    
                    context.Response.StatusCode = 401;
                    context.Response.ContentType = "application/json";
                    
                    var banMessage = string.IsNullOrEmpty(user.BanReason)
                        ? "Hesabınız yönetici tarafından engellenmiştir. Lütfen yeniden giriş yapın."
                        : $"Hesabınız engellenmiştir. Sebep: {user.BanReason}";
                    
                    await context.Response.WriteAsJsonAsync(new
                    {
                        statusCode = 401,
                        message = banMessage,
                        isBanned = true
                    });
                    
                    return; // Don't continue pipeline
                }
            }
        }

        await _next(context);
    }
}
