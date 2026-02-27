using PlanIn.Business.Service;
using PlanIn.Entities.DTOs.Chat;
using PlanIn.Entities.Entity;

namespace PlanIn.Business.Interface
{
    public interface IChatService
    {
        Task<(bool success, string message)> SendMessageAsync(int roomId, int senderId, string message);
        Task<List<ChatMessageDto>> GetMessagesAsync(int roomId);
        Task<bool> RoomJoin(int roomId);
        Task<List<ChatRoomNameDto>> GetJoinedRoomsAsync();
    }
}
