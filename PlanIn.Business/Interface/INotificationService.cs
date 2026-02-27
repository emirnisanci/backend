using PlanIn.Entities.Entity;

namespace PlanIn.Business.Interface
{
    public interface INotificationService
    {
        Task NotifyUserAsync(int userId, string message);
        
        Task NotifyUserWithPushAsync(int userId, string title, string message, object? data = null);
        
        /// <summary>
        /// Sadece push notification gönderir, database'e kayıt atmaz (Chat mesajları için)
        /// </summary>
        Task SendPushNotificationOnlyAsync(int userId, string title, string message, object? data = null);
        
        Task<bool> NotifyUserByEmailOrSms(string toEmail, string subject, string body);
        
        // Admin Methods
        Task BroadcastToAllUsersAsync(string title, string message, object? data = null);
        Task SendNotificationToUserAsync(int userId, string title, string message, object? data = null);
        
        // User Methods
        Task<List<UserNotification>> GetUserNotificationsAsync(int userId);
        Task<int> GetUnreadCountAsync(int userId);
        Task MarkNotificationAsReadAsync(int notificationId, int userId);
    }
}
