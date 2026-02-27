using PlanIn.Entities.DTOs.Events;

namespace PlanIn.Business.Interface;

public interface IParticipantReviewService
{
    /// <summary>
    /// Etkinlik katılımcısı başka bir katılımcıyı değerlendirir (veya günceller).
    /// Etkinlik bitmiş olmalı; her iki kullanıcı da onaylı katılımcı olmalı.
    /// </summary>
    Task<(bool success, string message)> AddOrUpdateReviewAsync(CreateParticipantReviewRequest request);

    /// <summary>
    /// Bir kullanıcıya verilen katılımcı değerlendirmeleri (profilde listeleme).
    /// </summary>
    Task<List<ParticipantReviewDto>> GetReviewsForUserAsync(int userId, int pageNumber = 1, int pageSize = 20);

    /// <summary>
    /// Kullanıcının katılımcı olarak aldığı ortalama puan.
    /// </summary>
    Task<double> GetAverageRatingForUserAsync(int userId);

    /// <summary>
    /// Kullanıcıya verilen katılımcı değerlendirme sayısı.
    /// </summary>
    Task<int> GetReviewCountForUserAsync(int userId);

    /// <summary>
    /// Etkinlik bittikten sonra değerlendirilebilecek katılımcı listesi (kendisi hariç, onaylı).
    /// </summary>
    Task<List<ParticipantDto>> GetReviewableParticipantsAsync(int eventId);
}
