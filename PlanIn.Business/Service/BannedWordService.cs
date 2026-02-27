using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using PlanIn.Business.Interface;
using PlanIn.DataAccess.EF.Contexts;
using PlanIn.Entities.Entity;

namespace PlanIn.Business.Service
{
    public class BannedWordService : IBannedWordService
    {
        private readonly BaseContext _context;
        private readonly IMemoryCache _cache;
        private const string CacheKey = "BannedWordsList";

        public BannedWordService(BaseContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        private async Task<List<string>> GetBannedWordsCachedAsync()
        {
            return await _cache.GetOrCreateAsync(CacheKey, async entry =>
            {
                // Cache for 1 hour, but we invalidate it manually on Add/Remove
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);
                
                return await _context.BannedWords
                    .AsNoTracking()
                    .Select(bw => bw.Word.ToLower())
                    .ToListAsync();
            }) ?? new List<string>();
        }

        public async Task<bool> ContainsBannedWordAsync(string content)
        {
            if (string.IsNullOrWhiteSpace(content)) return false;

            var bannedWords = await GetBannedWordsCachedAsync();
            var contentLower = content.ToLower();

            // ✅ Word boundary check: Sadece TAM kelime eşleşmesi
            // "am" kelimesi "ama", "amaç", "aman", "amiral" gibi kelimelerde eşleşmez
            // Regex pattern: \b kelime \b (word boundary)
            
            foreach (var word in bannedWords)
            {
                // Regex pattern with word boundaries
                // \b = word boundary (kelime sınırı)
                // Bu sayede "am" sadece bağımsız "am" kelimesini yakalar
                var pattern = $@"\b{Regex.Escape(word)}\b";
                
                if (Regex.IsMatch(contentLower, pattern, RegexOptions.IgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        public async Task<BannedWord> AddWordAsync(string word)
        {
            var wordLower = word.ToLower().Trim();
            
            // Check if already exists
            if (await _context.BannedWords.AnyAsync(w => w.Word == wordLower))
            {
                throw new InvalidOperationException("Bu kelime zaten yasaklı listesinde mevcut.");
            }

            var bannedWord = new BannedWord { Word = wordLower };
            _context.BannedWords.Add(bannedWord);
            await _context.SaveChangesAsync();

            // Invalidate cache
            _cache.Remove(CacheKey);

            return bannedWord;
        }

        public async Task RemoveWordAsync(int id)
        {
            var word = await _context.BannedWords.FindAsync(id);
            if (word != null)
            {
                _context.BannedWords.Remove(word);
                await _context.SaveChangesAsync();
                
                // Invalidate cache
                _cache.Remove(CacheKey);
            }
        }

        public async Task<List<BannedWord>> GetAllAsync()
        {
            return await _context.BannedWords
                .AsNoTracking()
                .OrderByDescending(w => w.CreatedAt)
                .ToListAsync();
        }
    }
}
