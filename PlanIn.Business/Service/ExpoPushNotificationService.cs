using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PlanIn.Business.Interface;
using PlanIn.DataAccess.EF.Contexts;

namespace PlanIn.Business.Service
{
    public class ExpoPushNotificationService : IExpoPushNotificationService
    {
        private readonly HttpClient _httpClient;
        private readonly BaseContext _context;
        private readonly ILogger<ExpoPushNotificationService> _logger;
        private readonly string _expoPushUrl;
        private readonly string? _accessToken;

        public ExpoPushNotificationService(
            HttpClient httpClient, 
            BaseContext context, 
            IConfiguration configuration,
            ILogger<ExpoPushNotificationService> logger)
        {
            _httpClient = httpClient;
            _context = context;
            _logger = logger;
            _expoPushUrl = configuration["Expo:PushApiUrl"] ?? "https://exp.host/--/api/v2/push/send";
            _accessToken = configuration["Expo:AccessToken"];
            
            // Set up HttpClient headers
            if (!string.IsNullOrEmpty(_accessToken))
            {
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_accessToken}");
            }
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            _httpClient.DefaultRequestHeaders.Add("Accept-Encoding", "gzip, deflate");
        }

        public async Task<bool> SendPushNotificationAsync(string expoPushToken, string title, string body, object? data = null)
        {
            if (string.IsNullOrEmpty(expoPushToken) || !IsValidExpoPushToken(expoPushToken))
            {
                _logger.LogWarning("Invalid Expo push token: {Token}", expoPushToken);
                return false;
            }

            try
            {
                var message = new
                {
                    to = expoPushToken,
                    sound = "default",
                    title = title,
                    body = body,
                    data = data ?? new { }
                };

                var response = await _httpClient.PostAsJsonAsync(_expoPushUrl, new[] { message });
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Failed to send push notification. Status: {Status}, Error: {Error}", 
                        response.StatusCode, errorContent);
                    return false;
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                _logger.LogInformation("Push notification sent successfully. Response: {Response}", responseContent);
                
                // Check for errors in the response
                var responseData = JsonSerializer.Deserialize<ExpoResponse>(responseContent);
                if (responseData?.data != null && responseData.data.Length > 0)
                {
                    var ticketData = responseData.data[0];
                    if (ticketData.status == "error")
                    {
                        _logger.LogError("Expo returned error: {Error}, Details: {Details}", 
                            ticketData.message, ticketData.details);
                        
                        // If token is invalid, we might want to clear it from the database
                        if (ticketData.details?.error == "DeviceNotRegistered")
                        {
                            await InvalidateTokenInDatabase(expoPushToken);
                        }
                        
                        return false;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending push notification to {Token}", expoPushToken);
                return false;
            }
        }

        public async Task<bool> SendPushNotificationToUserAsync(int userId, string title, string body, object? data = null)
        {
            var user = await _context.Users.FindAsync(userId);
            
            if (user == null || string.IsNullOrEmpty(user.ExpoPushToken))
            {
                _logger.LogWarning("User {UserId} not found or has no Expo push token", userId);
                return false;
            }

            return await SendPushNotificationAsync(user.ExpoPushToken, title, body, data);
        }

        public async Task<bool> SendPushNotificationToMultipleUsersAsync(List<int> userIds, string title, string body, object? data = null)
        {
            var users = await _context.Users
                .Where(u => userIds.Contains(u.Id) && !string.IsNullOrEmpty(u.ExpoPushToken))
                .ToListAsync();

            if (!users.Any())
            {
                _logger.LogWarning("No users found with valid Expo push tokens");
                return false;
            }

            var messages = users.Select(u => new
            {
                to = u.ExpoPushToken,
                sound = "default",
                title = title,
                body = body,
                data = data ?? new { }
            }).ToList();

            try
            {
                // Expo supports batch sending (max 100 messages per request)
                const int batchSize = 100;
                var batches = messages.Chunk(batchSize);
                var allSuccessful = true;

                foreach (var batch in batches)
                {
                    var response = await _httpClient.PostAsJsonAsync(_expoPushUrl, batch);
                    
                    if (!response.IsSuccessStatusCode)
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        _logger.LogError("Failed to send batch push notification. Status: {Status}, Error: {Error}", 
                            response.StatusCode, errorContent);
                        allSuccessful = false;
                    }
                    else
                    {
                        _logger.LogInformation("Batch push notification sent successfully to {Count} users", batch.Count());
                    }
                }

                return allSuccessful;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending batch push notifications");
                return false;
            }
        }

        private bool IsValidExpoPushToken(string token)
        {
            // Expo push tokens start with ExponentPushToken[ or ExpoPushToken[
            return token.StartsWith("ExponentPushToken[") || token.StartsWith("ExpoPushToken[");
        }

        private async Task InvalidateTokenInDatabase(string expoPushToken)
        {
            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.ExpoPushToken == expoPushToken);
                if (user != null)
                {
                    user.ExpoPushToken = null;
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Invalidated Expo push token for user {UserId}", user.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to invalidate token in database");
            }
        }

        // Response models for Expo API
        private class ExpoResponse
        {
            public ExpoTicket[]? data { get; set; }
        }

        private class ExpoTicket
        {
            public string? status { get; set; }
            public string? id { get; set; }
            public string? message { get; set; }
            public ExpoErrorDetails? details { get; set; }
        }

        private class ExpoErrorDetails
        {
            public string? error { get; set; }
        }
    }
}
