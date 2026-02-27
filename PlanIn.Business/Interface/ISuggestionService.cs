using PlanIn.Entities.DTOs.Suggestions;
using PlanIn.Entities.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PlanIn.Business.Interface
{
    public interface ISuggestionService
    {
        Task CreateAsync(CreateSuggestionRequest request);
        Task<IEnumerable<Suggestion>> GetAllAsync();
        Task DeleteAsync(int id);
    }
}