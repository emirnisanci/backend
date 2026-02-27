using Microsoft.AspNetCore.SignalR;
using PlanIn.API.Hubs;
using PlanIn.Core.Hubs;

namespace PlanIn.Core.Client
{
    public class NotificationClient : INotificationClient
    {
        private readonly IHubContext<NotificationHub> _hubContext;

        public NotificationClient(IHubContext<NotificationHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task SendToClientAsync(int userId, string message)
        {
            if (NotificationHub.UserConnections.TryGetValue(userId, out var connectionId))
            {
                await _hubContext.Clients.Client(connectionId).SendAsync("ReceiveNotification", message);
            }
        }
    }
}
