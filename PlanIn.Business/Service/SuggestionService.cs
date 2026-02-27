using Microsoft.EntityFrameworkCore;
using PlanIn.Business.Interface;
using PlanIn.DataAccess.EF.Contexts;
using PlanIn.Entities.DTOs.Suggestions;
using PlanIn.Entities.Entity;

namespace PlanIn.Business.Service
{
    public class SuggestionService : ISuggestionService
    {
        private readonly BaseContext _context;

        public SuggestionService(BaseContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(CreateSuggestionRequest request)
        {
            var entity = new Suggestion
            {
                Type = request.Type,
                Message = request.Message,
                Name = request.Name,
                Surname = request.Surname,
                Email = request.Email
            };

            _context.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Suggestion>> GetAllAsync()
        {
            return await _context.Set<Suggestion>()
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var suggestion = await _context.Set<Suggestion>().FindAsync(id);
            if (suggestion != null)
            {
                _context.Remove(suggestion);
                await _context.SaveChangesAsync();
            }
        }
    }
}