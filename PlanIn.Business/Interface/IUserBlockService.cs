using PlanIn.Entities.DTOs.User;

namespace PlanIn.Business.Interface
{
    public interface IUserBlockService
    {
        Task BlockUserAsync(int blockerId, int blockedId);
        Task UnblockUserAsync(int blockerId, int blockedId);
        Task<bool> IsBlockedAsync(int blockerId, int blockedId);
        Task<List<int>> GetBlockedUserIdsAsync(int userId);
        Task<List<BlockedUserDto>> GetBlockedUsersWithDetailsAsync(int blockerId);
    }
}
