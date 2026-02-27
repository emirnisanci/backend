using Microsoft.EntityFrameworkCore;
using PlanIn.Business.Interface;
using PlanIn.Core.Helpers;
using PlanIn.DataAccess.EF.Contexts;
using PlanIn.Entities.DTOs.Common;
using PlanIn.Entities.Entity;

namespace PlanIn.Business.Service
{
    public class PlatformService : IPlatformService
    {
        private readonly BaseContext _context;

        public PlatformService(BaseContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PlatformDto>> GetAllPlatformsAsync()
        {
            return await _context.EventPlatforms
                .OrderBy(p => p.Name)
                .Select(p => new PlatformDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    IconUrl = p.IconUrl,
                    IsActive = p.IsActive
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<PlatformDto>> GetActivePlatformsAsync()
        {
            return await _context.EventPlatforms
                .Where(p => p.IsActive)
                .OrderBy(p => p.Name)
                .Select(p => new PlatformDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    IconUrl = p.IconUrl,
                    IsActive = p.IsActive
                })
                .ToListAsync();
        }

        public async Task<PlatformDto?> GetPlatformByIdAsync(int id)
        {
            return await _context.EventPlatforms
                .Where(p => p.Id == id)
                .Select(p => new PlatformDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    IconUrl = p.IconUrl,
                    IsActive = p.IsActive
                })
                .FirstOrDefaultAsync();
        }

        public async Task CreatePlatformAsync(CreatePlatformRequest request)
        {
            // İsim kontrolü
            if (await _context.EventPlatforms.AnyAsync(p => p.Name == request.Name))
                throw new InvalidOperationException("Bu isimde bir platform zaten mevcut.");

            var platform = new EventPlatform
            {
                Name = request.Name,
                Description = request.Description,
                IconUrl = request.IconUrl,
                IsActive = true,
                Created_at = DateTime.Now,
                Created_user = JwtHelper.GetUserId()
            };

            _context.EventPlatforms.Add(platform);
            await _context.SaveChangesAsync();
        }

        public async Task UpdatePlatformAsync(int id, UpdatePlatformRequest request)
        {
            var platform = await _context.EventPlatforms.FindAsync(id);
            if (platform == null)
                throw new InvalidOperationException("Platform bulunamadı.");

            // İsim değişiyorsa benzersizlik kontrolü
            if (platform.Name != request.Name && 
                await _context.EventPlatforms.AnyAsync(p => p.Name == request.Name))
                throw new InvalidOperationException("Bu isimde başka bir platform zaten mevcut.");

            platform.Name = request.Name;
            platform.Description = request.Description;
            platform.IconUrl = request.IconUrl;
            platform.IsActive = request.IsActive;
            platform.Updated_at = DateTime.Now;
            platform.Updated_user = JwtHelper.GetUserId();

            await _context.SaveChangesAsync();
        }

        public async Task DeletePlatformAsync(int id)
        {
            var platform = await _context.EventPlatforms.FindAsync(id);
            if (platform == null) return; // Silent fail or throw

            // Eğer bu platforma bağlı etkinlikler varsa silmeyi engelleyebiliriz veya soft delete yapabiliriz
            // Şimdilik direkt silme (ReferentialAction.SetNull sayesinde etkinliklerdeki ID null'a düşecek
            // Ancak bu durumda eski etkinliklerde platform bilgisi tamamen kaybolur.
            // Bu nedenle soft delete daha iyi olabilir ama BaseEntity'de Deleted_at var.
            
            // Soft delete
            platform.Deleted_at = DateTime.Now;
            platform.Deleted_user = JwtHelper.GetUserId();
            platform.IsActive = false; // Soft delete ile pasife çek
            // _context.EventPlatforms.Remove(platform); // Hard delete yerine update
            await _context.SaveChangesAsync();
        }
    }
}
