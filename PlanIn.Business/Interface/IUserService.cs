using PlanIn.Entities.DTOs;
using PlanIn.Entities.DTOs.Users;

namespace PlanIn.Business.Interface
{
    public interface IUserService
    {
        Task<UserProfileDto?> GetProfileAsync(int id);
        Task FollowAsync(int followerId, int followedId);
        Task UnfollowAsync(int followerId, int followedId);
        Task<IEnumerable<UserFollowerDto>> GetFollowersAsync();   // 👈 userId artık içeriden
        Task<IEnumerable<UserFollowerDto>> GetFollowingAsync();   // 👈 aynı şekilde
        Task UpdateProfileAsync(UpdateUserProfileDto dto);
        Task<PagedResult<EventWithCountDto>> GetPastEventsAsync(int pageNumber = 1, int pageSize = 10);
        Task<PagedResult<EventWithCountDto>> GetUpcomingEventsAsync(int pageNumber = 1, int pageSize = 10);
        Task<UserProfileDto?> GetUser();
        Task DeleteAccountAsync(int userId);
        
        // Admin Methods
        Task<PagedResult<AdminUserListDto>> GetAllUsersAsync(int pageNumber, int pageSize, string? searchKey);
        Task BanUserAsync(int userId, string reason);
        Task UnbanUserAsync(int userId);
        Task ChangeUserRoleAsync(int userId, bool isAdmin);
        Task<AdminUserDetailDto> GetUserDetailsByIdAsync(int userId);
    }
}