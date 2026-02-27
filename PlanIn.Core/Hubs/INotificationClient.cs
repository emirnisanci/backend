namespace PlanIn.Core.Hubs
{
    public interface INotificationClient
    {
        Task SendToClientAsync(int userId, string message);
    }
}
