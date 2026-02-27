using PlanIn.Entities.DTOs.Common;

namespace PlanIn.Business.Interface
{
    public interface IPlatformService
    {
        Task<IEnumerable<PlatformDto>> GetAllPlatformsAsync();
        Task<IEnumerable<PlatformDto>> GetActivePlatformsAsync();
        Task<PlatformDto?> GetPlatformByIdAsync(int id);
        Task CreatePlatformAsync(CreatePlatformRequest request);
        Task UpdatePlatformAsync(int id, UpdatePlatformRequest request);
        Task DeletePlatformAsync(int id);
    }
}
