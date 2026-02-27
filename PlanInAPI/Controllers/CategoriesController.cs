using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlanIn.DataAccess.EF.Contexts;
using PlanIn.Entities.DTOs.Categories;
using PlanIn.Entities.Entity;
using System;

namespace PlanIn.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly BaseContext _context;

        public CategoriesController(BaseContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _context.Categories.Include(x => x.Themes).ToListAsync());

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest(new { success = false, message = "Kategori adı zorunludur." });

            var category = new EventCategory
            {
                Name = dto.Name,
                Description = dto.Description,
                IconUrl = dto.IconUrl,
                ColorCode = dto.ColorCode
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Kategori başarıyla oluşturuldu.",
                data = new
                {
                    id = category.Id,
                    name = category.Name,
                    description = category.Description,
                    iconUrl = category.IconUrl,
                    colorCode = category.ColorCode
                }
            });
        }

        [HttpPost("{categoryId}/theme")]
        public async Task<IActionResult> AddTheme(int categoryId, [FromBody] CreateThemeDto dto)
        {
            var category = await _context.Categories.FindAsync(categoryId);
            if (category == null)
                return NotFound($"Kategori bulunamadı (ID: {categoryId})");

            var theme = new EventTheme
            {
                Name = dto.Name,
                Description = dto.Description,
                ColorCode = dto.ColorCode,
                CategoryId = categoryId
            };

            _context.Themes.Add(theme);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Tema başarıyla oluşturuldu.",
                data = new
                {
                    id = theme.Id,
                    name = theme.Name,
                    description = theme.Description,
                    colorCode = theme.ColorCode,
                    categoryId = theme.CategoryId
                }
            });
        }
    }
}
