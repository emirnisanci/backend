using Mailjet.Client;
using Mailjet.Client.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using PlanIn.Business.Interface;
using PlanIn.Core.Hubs;
using PlanIn.DataAccess.EF.Contexts;
using PlanIn.Entities.Entity;

namespace PlanIn.Business.Service
{
    public class NotificationService : INotificationService
    {
        private readonly BaseContext _context;
        private readonly INotificationClient _client;
        private readonly IExpoPushNotificationService _expoPushService;
        private readonly MailjetClient _mailjetClient;
        private readonly string _sourceEmail;
        private readonly string _sourceName;
        private readonly ILogger<NotificationService> _logger;
        
        public NotificationService(
            BaseContext context, 
            INotificationClient client,
            IExpoPushNotificationService expoPushService,
            IConfiguration configuration,
            ILogger<NotificationService> logger)
        {
            _context = context;
            _client = client;
            _expoPushService = expoPushService;
            _logger = logger;
            var publicKey = configuration["Mailjet:PublicKey"];
            var privateKey = configuration["Mailjet:PrivateKey"];
            _sourceEmail = configuration["Mailjet:SourceEmail"];
            _sourceName = configuration["Mailjet:SourceName"];

            // ✅ Doğru kullanım (v3.0)
            _mailjetClient = new MailjetClient(publicKey, privateKey);
        }

        public async Task NotifyUserAsync(int userId, string message)
        {
            var notif = new UserNotification
            {
                UserId = userId,
                Message = message,
                CreatedAt = DateTime.UtcNow
            };
            await _context.UserNotifications.AddAsync(notif);
            await _context.SaveChangesAsync();
            await _client.SendToClientAsync(userId, message);
        }

        public async Task NotifyUserWithPushAsync(int userId, string title, string message, object? data = null)
        {
            // Save notification to database
            var notif = new UserNotification
            {
                UserId = userId,
                Message = message,
                CreatedAt = DateTime.UtcNow
            };
            await _context.UserNotifications.AddAsync(notif);
            await _context.SaveChangesAsync();
            
            // Send via SignalR
            await _client.SendToClientAsync(userId, message);
            
            // Send via Expo push notification
            await _expoPushService.SendPushNotificationToUserAsync(userId, title, message, data);
        }

        /// <summary>
        /// Sadece push notification gönderir, database'e kayıt atmaz
        /// Chat mesajları için kullanılır - mesajlar zaten chat tablosunda
        /// </summary>
        public async Task SendPushNotificationOnlyAsync(int userId, string title, string message, object? data = null)
        {
            // ✅ Sadece push notification gönder, database'e kayıt atma
            await _expoPushService.SendPushNotificationToUserAsync(userId, title, message, data);
        }

        public async Task<bool> NotifyUserByEmailOrSms(string toEmail, string subject, string htmlBody)
        {
            try
            {
                var request = new MailjetRequest
                    {
                        Resource = Send.Resource
                    }
                    .Property(Send.FromEmail, _sourceEmail)
                    .Property(Send.FromName, _sourceName)
                    .Property(Send.Subject, subject)
                    .Property(Send.TextPart, "HTML desteklemeyen istemciler için içerik.")
                    .Property(Send.HtmlPart, htmlBody)
                    .Property(Send.Recipients, new JArray
                    {
                        new JObject
                        {
                            { "Email", toEmail },
                            { "Name", toEmail }
                        }
                    });

                var response = await _mailjetClient.PostAsync(request);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Mail gönderme hatası. ToEmail: {ToEmail}, Subject: {Subject}", toEmail, subject);
                return false;
            }
        }

        // ==================== ADMIN METHODS ====================

        public async Task BroadcastToAllUsersAsync(string title, string message, object? data = null)
        {
            // Tüm aktif kullanıcıları al
            var users = await _context.Users
                .Where(u => !u.IsBanned)
                .Select(u => u.Id)
                .ToListAsync();

            // Her kullanıcıya bildirim gönder
            foreach (var userId in users)
            {
                try
                {
                    await NotifyUserWithPushAsync(userId, title, message, data);
                }
                catch (Exception ex)
                {
                    // Hata durumunda log'la ama devam et
                    _logger.LogError(ex, "Kullanıcıya bildirim gönderilemedi. UserId: {UserId}", userId);
                }
            }
        }

        public async Task SendNotificationToUserAsync(int userId, string title, string message, object? data = null)
        {
            // Kullanıcının var olduğunu ve banlı olmadığını kontrol et
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new InvalidOperationException("Kullanıcı bulunamadı.");

            if (user.IsBanned)
                throw new InvalidOperationException("Banlı kullanıcıya bildirim gönderilemez.");

            await NotifyUserWithPushAsync(userId, title, message, data);
        }

        // ==================== USER METHODS ====================

        public async Task<List<UserNotification>> GetUserNotificationsAsync(int userId)
        {
            return await _context.UserNotifications
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task<int> GetUnreadCountAsync(int userId)
        {
            return await _context.UserNotifications
                .Where(x => x.UserId == userId && !x.IsRead)
                .CountAsync();
        }

        public async Task MarkNotificationAsReadAsync(int notificationId, int userId)
        {
            var notification = await _context.UserNotifications
                .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId);

            if (notification == null)
                throw new UnauthorizedAccessException("Bu bildirimi görüntüleme yetkiniz yok.");

            notification.IsRead = true;
            await _context.SaveChangesAsync();
        }
    }
}
