using Microsoft.AspNetCore.SignalR;
using PlanIn.Core.Hubs;
using PlanIn.Core.Exceptions;

namespace PlanIn.API.Hubs
{
    public class ChatHub : Hub
    {
        private readonly IChatClient _chatClient;
        public ChatHub(IChatClient chatClient)
        {
            _chatClient = chatClient;
        }

        // 🟢 Odadaki herkese mesaj gönder
        public async Task<object> SendMessageAsync(int roomId, int senderId, string message)
        {
            var (success, resultMessage) = await _chatClient.SendMessageAsync(roomId, senderId, message);
            
            if (!success)
            {
                // Frontend'e structured response dön
                return new
                {
                    success = false,
                    message = resultMessage
                };
            }
            
            return new
            {
                success = true,
                message = resultMessage
            };
        }

        public async Task AddToGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        }

        public async Task RemoveFromGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        }
    }
}