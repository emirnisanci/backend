namespace PlanIn.Entities.DTOs.Events;

/// <summary>
/// Profilde gösterilecek: kim, kaç puan vermiş, yorumu ne (ve hangi etkinlikte).
/// </summary>
public class ParticipantReviewDto
{
    public int Id { get; set; }
    public int ReviewerUserId { get; set; }
    public string ReviewerName { get; set; } = null!;
    public string? ReviewerProfileImageUrl { get; set; }
    public int ReviewedUserId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
    public int EventId { get; set; }
    public string? EventTitle { get; set; }
}
