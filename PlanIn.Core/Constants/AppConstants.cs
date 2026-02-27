namespace PlanIn.Core.Constants
{
    /// <summary>
    /// Application-wide constant values
    /// </summary>
    public static class AppConstants
    {
        /// <summary>
        /// User role constants
        /// </summary>
        public static class Roles
        {
            public const string Admin = "Admin";
            public const string User = "User";
        }

        /// <summary>
        /// JWT claim type constants
        /// </summary>
        public static class ClaimTypes
        {
            public const string UserId = "userId";
            public const string Email = "email";
            public const string Role = "role";
            public const string FullName = "fullName";
        }

        /// <summary>
        /// SignalR hub paths
        /// </summary>
        public static class HubPaths
        {
            public const string Chat = "/hubs/chat";
            public const string Notification = "/hubs/notification";
        }

        /// <summary>
        /// Cache key prefixes
        /// </summary>
        public static class CacheKeys
        {
            public const string UserPrefix = "user_";
            public const string EventPrefix = "event_";
            public const string CategoryPrefix = "category_";
            public const string CityPrefix = "city_";
        }

        /// <summary>
        /// Pagination defaults
        /// </summary>
        public static class Pagination
        {
            public const int DefaultPageSize = 10;
            public const int MaxPageSize = 100;
        }

        /// <summary>
        /// Notification types
        /// </summary>
        public static class NotificationTypes
        {
            public const string EventInvite = "event_invite";
            public const string EventUpdate = "event_update";
            public const string EventCancellation = "event_cancellation";
            public const string NewFollower = "new_follower";
            public const string JoinRequest = "join_request";
            public const string JoinApproved = "join_approved";
            public const string NewMessage = "new_message";
        }
    }
}
