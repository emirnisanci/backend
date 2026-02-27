using PlanIn.Entities.Entity;

namespace PlanIn.Business.Interface
{
    public interface IBannedWordService
    {
        Task<bool> ContainsBannedWordAsync(string content);
        Task<BannedWord> AddWordAsync(string word);
        Task RemoveWordAsync(int id);
        Task<List<BannedWord>> GetAllAsync();
    }
}
