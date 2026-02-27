using Microsoft.EntityFrameworkCore;
using PlanIn.Business.Interface;
using PlanIn.Core.Helpers;
using PlanIn.DataAccess.EF.Contexts;
using PlanIn.Entities.DTOs.Events;
using PlanIn.Entities.DTOs.UserEvent;

namespace PlanIn.Business.Service
{
    public class UserEventService : IUserEventService
    {
        private readonly BaseContext _context;

        public UserEventService(BaseContext context)
        {
            _context = context;
        }

        public async Task<UserEventHistoryDto> GetUserEventHistoryAsync()
        {
            int userId = JwtHelper.GetUserId();
            if (userId == 0)
                throw new UnauthorizedAccessException("Kullanıcı kimliği doğrulanamadı.");

            // Kullanıcının katıldığı etkinlikler (silinen etkinlikler hariç)
            var joined = await _context.Participants
                .Where(x => x.UserId == userId && x.IsApproved && x.Event.Deleted_at == null)
                .Include(x => x.Event).ThenInclude(e => e.Platform)
                .Select(x => x.Event)
                .ToListAsync();

            // Eğer ileride kendi oluşturduğu etkinlikleri de eklemek istersen:
            // var created = await _context.Events.Where(e => e.CreatorId == userId).ToListAsync();

            return new UserEventHistoryDto
            {
                UserId = userId,
                Joined = joined
                // Created = created
            };
        }
    }
}