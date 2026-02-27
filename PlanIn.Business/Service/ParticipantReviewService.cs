using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PlanIn.Business.Interface;
using PlanIn.Core.Helpers;
using PlanIn.DataAccess.EF.Contexts;
using PlanIn.Entities.DTOs.Events;
using PlanIn.Entities.Entity;

namespace PlanIn.Business.Service;

public class ParticipantReviewService : IParticipantReviewService
{
    private readonly BaseContext _context;
    private readonly IBannedWordService _bannedWordService;
    private readonly ILogger<ParticipantReviewService> _logger;

    public ParticipantReviewService(
        BaseContext context,
        IBannedWordService bannedWordService,
        ILogger<ParticipantReviewService> logger)
    {
        _context = context;
        _bannedWordService = bannedWordService;
        _logger = logger;
    }

    public async Task<(bool success, string message)> AddOrUpdateReviewAsync(CreateParticipantReviewRequest request)
    {
        int reviewerUserId = JwtHelper.GetUserId();
        if (reviewerUserId == 0)
            return (false, "Kullanıcı kimliği doğrulanamadı. Lütfen tekrar giriş yapın.");

        if (request.ReviewedUserId == reviewerUserId)
            return (false, "Kendinizi değerlendiremezsiniz.");

        if (!string.IsNullOrWhiteSpace(request.Comment) &&
            await _bannedWordService.ContainsBannedWordAsync(request.Comment))
        {
            _logger.LogWarning("Banned word in participant review ReviewerId: {Reviewer} ReviewedId: {Reviewed} EventId: {EventId}",
                reviewerUserId, request.ReviewedUserId, request.EventId);
            return (false, "Yorumunuz uygunsuz kelime içerdiği için gönderilemedi.");
        }

        var evt = await _context.Events
            .Include(e => e.Participants)
            .FirstOrDefaultAsync(e => e.Id == request.EventId && e.Deleted_at == null);
        if (evt == null)
            return (false, "Etkinlik bulunamadı.");

        if (evt.EndDate > DateTime.Now)
            return (false, "Etkinlik henüz bitmedi. Değerlendirme yapabilmek için etkinliğin bitmesini bekleyin.");

        bool reviewerApproved = evt.Participants.Any(p => p.UserId == reviewerUserId && p.IsApproved);
        bool isEventCreator = evt.Created_user == reviewerUserId;
        bool reviewedApproved = evt.Participants.Any(p => p.UserId == request.ReviewedUserId && p.IsApproved);
        if (!reviewerApproved && !isEventCreator)
            return (false, "Bu etkinliğe katılmadığınız için katılımcı değerlendiremezsiniz.");
        if (!reviewedApproved)
            return (false, "Değerlendirdiğiniz kişi bu etkinliğe onaylı katılımcı değil.");

        var existing = await _context.ParticipantReviews
            .FirstOrDefaultAsync(r =>
                r.EventId == request.EventId &&
                r.ReviewerUserId == reviewerUserId &&
                r.ReviewedUserId == request.ReviewedUserId);

        if (existing != null)
            return (false, "Bu kişiyi zaten değerlendirdiniz. Değerlendirme yalnızca bir kez yapılabilir.");

        _context.ParticipantReviews.Add(new ParticipantReview
        {
            EventId = request.EventId,
            ReviewerUserId = reviewerUserId,
            ReviewedUserId = request.ReviewedUserId,
            Rating = request.Rating,
            Comment = request.Comment,
            Created_at = DateTime.Now,
            Created_user = reviewerUserId
        });
        await _context.SaveChangesAsync();
        return (true, "Değerlendirmeniz kaydedildi.");
    }

    public async Task<List<ParticipantReviewDto>> GetReviewsForUserAsync(int userId, int pageNumber = 1, int pageSize = 20)
    {
        int skip = (pageNumber - 1) * pageSize;
        return await _context.ParticipantReviews
            .AsNoTracking()
            .Where(r => r.ReviewedUserId == userId)
            .OrderByDescending(r => r.Created_at)
            .Skip(skip)
            .Take(pageSize)
            .Select(r => new ParticipantReviewDto
            {
                Id = r.Id,
                ReviewerUserId = r.ReviewerUserId,
                ReviewerName = r.Reviewer.FullName ?? r.Reviewer.CommunityName ?? "",
                ReviewerProfileImageUrl = r.Reviewer.ProfileImageUrl,
                ReviewedUserId = r.ReviewedUserId,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.Created_at,
                EventId = r.EventId,
                EventTitle = r.Event.Title
            })
            .ToListAsync();
    }

    public async Task<double> GetAverageRatingForUserAsync(int userId)
    {
        var avg = await _context.ParticipantReviews
            .Where(r => r.ReviewedUserId == userId)
            .Select(r => (double?)r.Rating)
            .AverageAsync();
        return avg ?? 0;
    }

    public async Task<int> GetReviewCountForUserAsync(int userId)
    {
        return await _context.ParticipantReviews
            .CountAsync(r => r.ReviewedUserId == userId);
    }

    public async Task<List<ParticipantDto>> GetReviewableParticipantsAsync(int eventId)
    {
        int currentUserId = JwtHelper.GetUserId();
        if (currentUserId == 0)
            return new List<ParticipantDto>();

        var evt = await _context.Events
            .Include(e => e.Participants).ThenInclude(p => p.User).ThenInclude(u => u.Followers)
            .FirstOrDefaultAsync(e => e.Id == eventId && e.Deleted_at == null);
        if (evt == null || evt.EndDate > DateTime.Now)
            return new List<ParticipantDto>();

        bool isApprovedParticipant = evt.Participants.Any(p => p.UserId == currentUserId && p.IsApproved);
        bool isEventCreator = evt.Created_user == currentUserId;
        if (!isApprovedParticipant && !isEventCreator)
            return new List<ParticipantDto>();

        return evt.Participants
            .Where(p => p.IsApproved && p.UserId != currentUserId)
            .Select(p => new ParticipantDto
            {
                UserId = p.UserId,
                FullName = p.User.FullName ?? p.User.CommunityName ?? "",
                IsApproved = p.IsApproved,
                ProfileImageUrl = p.User.ProfileImageUrl ?? "",
                FollowersCount = p.User.Followers != null ? p.User.Followers.Count : 0
            })
            .ToList();
    }
}
