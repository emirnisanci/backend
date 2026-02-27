namespace PlanIn.Business.Interface
{
    public interface IExpoPushNotificationService
    {
        /// <summary>
        /// Sends a push notification to a specific Expo push token
        /// </summary>
        Task<bool> SendPushNotificationAsync(string expoPushToken, string title, string body, object? data = null);
        
        /// <summary>
        /// Sends a push notification to a user by their userId (looks up their Expo token)
        /// </summary>
        Task<bool> SendPushNotificationToUserAsync(int userId, string title, string body, object? data = null);
        
        /// <summary>
        /// Sends push notifications to multiple users
        /// </summary>
        Task<bool> SendPushNotificationToMultipleUsersAsync(List<int> userIds, string title, string body, object? data = null);
    }
}
