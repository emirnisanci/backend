using System.ComponentModel.DataAnnotations;

namespace PlanIn.Entities.DTOs.Events;

public class CreateParticipantReviewRequest
{
    [Required]
    public int EventId { get; set; }

    [Required]
    public int ReviewedUserId { get; set; }

    [Range(1, 5, ErrorMessage = "Puan 1 ile 5 arasında olmalıdır.")]
    public int Rating { get; set; }

    [MaxLength(1000)]
    public string? Comment { get; set; }
}
