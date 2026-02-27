namespace PlanIn.Core.Hubs
{
    public interface IChatClient
    {
        Task<(bool success, string message)> SendMessageAsync(int roomId, int senderId, string message);
    }
}
