using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PlanIn.Entities.Entity
{
    /// <summary>
    /// İçerik şikayeti: etkinlik veya kullanıcı raporlama (Guideline 1.2).
    /// </summary>
    public class ContentReport
    {
        [Key]
        public int Id { get; set; }

        /// <summary>Event veya User</summary>
        [Required]
        [MaxLength(20)]
        public string ReportType { get; set; } = null!;

        public int ReportedEntityId { get; set; }
        public int ReporterUserId { get; set; }

        [MaxLength(500)]
        public string? Reason { get; set; }

        /// <summary>Pending, Resolved, Rejected</summary>
        [MaxLength(20)]
        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ResolvedAt { get; set; }
        public int? ResolvedByUserId { get; set; }

        [ForeignKey(nameof(ReporterUserId))]
        [JsonIgnore]
        public User ReporterUser { get; set; } = null!;
    }
}
