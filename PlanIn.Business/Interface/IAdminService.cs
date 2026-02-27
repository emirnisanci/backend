using PlanIn.Entities.DTOs.Categories;
using System.Threading.Tasks;

namespace PlanIn.Business.Interface
{
    /// <summary>
    /// Interface for admin-specific operations
    /// </summary>
    public interface IAdminService
    {
        // Category management
        Task UpdateCategoryAsync(int id, UpdateCategoryRequest request);
        Task DeleteCategoryAsync(int id);

        // Theme management
        Task UpdateThemeAsync(int categoryId, int themeId, UpdateThemeRequest request);
        Task DeleteThemeAsync(int categoryId, int themeId);
    }
}
