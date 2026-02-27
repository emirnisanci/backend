using System.ComponentModel.DataAnnotations;

namespace PlanIn.Entities.DTOs.ContentReport
{
    public class CreateContentReportRequest
    {
        /// <summary>Event veya User</summary>
        [Required]
        [MaxLength(20)]
        public string ReportType { get; set; } = null!;

        public int ReportedEntityId { get; set; }

        [MaxLength(500)]
        public string? Reason { get; set; }
    }
}
