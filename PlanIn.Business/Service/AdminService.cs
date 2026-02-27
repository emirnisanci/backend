using PlanIn.Business.Interface;
using PlanIn.Core.Exceptions;
using PlanIn.DataAccess.EF.Contexts;
using PlanIn.Entities.DTOs.Categories;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace PlanIn.Business.Service
{
    /// <summary>
    /// Service for admin-specific operations (category/theme management)
    /// </summary>
    public class AdminService : IAdminService
    {
        private readonly BaseContext _context;

        public AdminService(BaseContext context)
        {
            _context = context;
        }

        // ==================== CATEGORY MANAGEMENT ====================

        public async Task UpdateCategoryAsync(int id, UpdateCategoryRequest request)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                throw new NotFoundException("Kategori", id);

            if (string.IsNullOrWhiteSpace(request.Name))
                throw new ValidationException("Kategori adı zorunludur.");

            category.Name = request.Name;
            category.Description = request.Description;
            category.IconUrl = request.IconUrl;

            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCategoryAsync(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Themes)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                throw new NotFoundException("Kategori", id);

            // Kategoriye bağlı etkinlik var mı kontrol et
            var hasEvents = await _context.Events.AnyAsync(e => e.CategoryId == id);
            if (hasEvents)
                throw new BusinessException("Bu kategoriye bağlı etkinlikler var, silinemez.");

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }

        // ==================== THEME MANAGEMENT ====================

        public async Task UpdateThemeAsync(int categoryId, int themeId, UpdateThemeRequest request)
        {
            var theme = await _context.Themes
                .FirstOrDefaultAsync(t => t.Id == themeId && t.CategoryId == categoryId);

            if (theme == null)
                throw new NotFoundException($"Tema (CategoryId: {categoryId}, ThemeId: {themeId})");

            if (string.IsNullOrWhiteSpace(request.Name))
                throw new ValidationException("Tema adı zorunludur.");

            theme.Name = request.Name;
            theme.Description = request.Description;
            theme.ColorCode = request.ColorCode;

            _context.Themes.Update(theme);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteThemeAsync(int categoryId, int themeId)
        {
            var theme = await _context.Themes
                .FirstOrDefaultAsync(t => t.Id == themeId && t.CategoryId == categoryId);

            if (theme == null)
                throw new NotFoundException($"Tema (CategoryId: {categoryId}, ThemeId: {themeId})");

            // Temaya bağlı etkinlik var mı kontrol et
            var hasEvents = await _context.Events.AnyAsync(e => e.ThemeId == themeId);
            if (hasEvents)
                throw new BusinessException("Bu temaya bağlı etkinlikler var, silinemez.");

            _context.Themes.Remove(theme);
            await _context.SaveChangesAsync();
        }
    }
}
