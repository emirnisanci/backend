using Microsoft.EntityFrameworkCore;
using PlanIn.Business.Interface;
using PlanIn.DataAccess.EF.Contexts;
using PlanIn.Entities.DTOs.User;
using PlanIn.Entities.Entity;

namespace PlanIn.Business.Service
{
    public class UserBlockService : IUserBlockService
    {
        private readonly BaseContext _context;

        public UserBlockService(BaseContext context)
        {
            _context = context;
        }

        public async Task BlockUserAsync(int blockerId, int blockedId)
        {
            if (blockerId == blockedId)
                throw new ArgumentException("Kendinizi engelleyemezsiniz.");

            var exists = await _context.UserBlocks
                .AnyAsync(ub => ub.BlockerId == blockerId && ub.BlockedId == blockedId);
            if (exists)
                return;

            _context.UserBlocks.Add(new UserBlock
            {
                BlockerId = blockerId,
                BlockedId = blockedId,
                CreatedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
        }

        public async Task UnblockUserAsync(int blockerId, int blockedId)
        {
            var block = await _context.UserBlocks
                .FirstOrDefaultAsync(ub => ub.BlockerId == blockerId && ub.BlockedId == blockedId);
            if (block != null)
            {
                _context.UserBlocks.Remove(block);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> IsBlockedAsync(int blockerId, int blockedId)
        {
            return await _context.UserBlocks
                .AnyAsync(ub => ub.BlockerId == blockerId && ub.BlockedId == blockedId);
        }

        public async Task<List<int>> GetBlockedUserIdsAsync(int userId)
        {
            return await _context.UserBlocks
                .Where(ub => ub.BlockerId == userId)
                .Select(ub => ub.BlockedId)
                .ToListAsync();
        }

        public async Task<List<BlockedUserDto>> GetBlockedUsersWithDetailsAsync(int blockerId)
        {
            return await _context.UserBlocks
                .Where(ub => ub.BlockerId == blockerId)
                .Join(_context.Users,
                    ub => ub.BlockedId,
                    u => u.Id,
                    (ub, u) => new BlockedUserDto
                    {
                        UserId = u.Id,
                        FullName = u.FullName,
                        CommunityName = u.CommunityName,
                        ProfileImageUrl = u.ProfileImageUrl
                    })
                .ToListAsync();
        }
    }
}
