using System.ComponentModel.DataAnnotations;

namespace PlanIn.Entities.Entity;

/// <summary>
/// Etkinlik katılımcılarının birbirini değerlendirmesi (katılımcı → katılımcı puan/yorum).
/// Aynı etkinlikte birlikte olan iki onaylı katılımcı birbirini değerlendirebilir.
/// </summary>
public class ParticipantReview : BaseEntity
{
    [Key]
    public int Id { get; set; }

    public int EventId { get; set; }
    /// <summary>Değerlendiren kişi (etkinliğe katılan)</summary>
    public int ReviewerUserId { get; set; }
    /// <summary>Değerlendirilen kişi (etkinliğe katılan)</summary>
    public int ReviewedUserId { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    [MaxLength(1000)]
    public string? Comment { get; set; }

    public Event Event { get; set; }
    public User Reviewer { get; set; }
    public User Reviewed { get; set; }
}
