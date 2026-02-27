using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace PlanIn.API.Hubs
{
    public class NotificationHub : Hub
    {
        private readonly IHubContext<ChatHub> _hub;

        public NotificationHub(IHubContext<ChatHub> hub)
        {
            _hub = hub;
        }

        public async Task SendToGroupAsync(string groupName, int senderId, string message)
        {
            await _hub.Clients.Group(groupName).SendAsync("ReceiveMessage", senderId, message);
        }

        public static Dictionary<int, string> UserConnections = new();

        public override Task OnConnectedAsync()
        {
            var httpContext = Context.GetHttpContext();
            var userId = httpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userId, out var uid))
                UserConnections[uid] = Context.ConnectionId;

            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userId, out var uid))
                UserConnections.Remove(uid);

            return base.OnDisconnectedAsync(exception);
        }
    }
}
