using System.ComponentModel.DataAnnotations;

namespace PlanIn.Entities.Entity;

public class EventReview : BaseEntity
{
    [Key]
    public int Id { get; set; }
    public int EventId { get; set; }
    public int UserId { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; } // 1-5 arası puan

    public string? Comment { get; set; }

    public Event Event { get; set; }
    public User User { get; set; }
}