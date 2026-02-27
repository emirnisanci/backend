using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PlanIn.API.Middleware
{
    /// <summary>
    /// Simple rate limiting middleware to prevent abuse and DDoS attacks
    /// </summary>
    public class RateLimitingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RateLimitingMiddleware> _logger;
        private static readonly Dictionary<string, (DateTime firstRequest, int count)> _requests = new();
        private static readonly object _lock = new object();
        
        // Configuration: Normal kullanımda Home tek seferde 7+ istek atıyor; kullanıcı bazlı limit
        private const int MaxRequestsPerMinute = 200;
        private const int TimeWindowSeconds = 60;

        public RateLimitingMiddleware(RequestDelegate next, ILogger<RateLimitingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var clientId = GetClientIdentifier(context);
            
            if (IsRateLimitExceeded(clientId))
            {
                _logger.LogWarning("Rate limit exceeded for client: {ClientId}", clientId);
                
                context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync("{\"success\":false,\"message\":\"Çok fazla istek gönderildi. Lütfen bir süre bekleyin.\"}");
                return;
            }

            await _next(context);
        }

        private string GetClientIdentifier(HttpContext context)
        {
            // JWT'deki claim "Id" (AuthService'de new Claim("Id", user.Id.ToString()))
            var userId = context.User?.FindFirst("Id")?.Value;
            if (!string.IsNullOrEmpty(userId))
                return $"user_{userId}";

            // Giriş yapmamış: IP ile sınırla
            var ipAddress = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            return $"ip_{ipAddress}";
        }

        private bool IsRateLimitExceeded(string clientId)
        {
            lock (_lock)
            {
                var now = DateTime.UtcNow;
                
                // Clean up old entries
                var keysToRemove = new List<string>();
                foreach (var kvp in _requests)
                {
                    if ((now - kvp.Value.firstRequest).TotalSeconds > TimeWindowSeconds)
                        keysToRemove.Add(kvp.Key);
                }
                foreach (var key in keysToRemove)
                    _requests.Remove(key);

                // Check current client
                if (_requests.TryGetValue(clientId, out var requestData))
                {
                    if ((now - requestData.firstRequest).TotalSeconds <= TimeWindowSeconds)
                    {
                        if (requestData.count >= MaxRequestsPerMinute)
                            return true;
                        
                        _requests[clientId] = (requestData.firstRequest, requestData.count + 1);
                    }
                    else
                    {
                        _requests[clientId] = (now, 1);
                    }
                }
                else
                {
                    _requests[clientId] = (now, 1);
                }

                return false;
            }
        }
    }
}
