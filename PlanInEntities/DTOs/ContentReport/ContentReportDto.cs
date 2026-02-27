namespace PlanIn.Entities.DTOs.ContentReport
{
    public class ContentReportDto
    {
        public int Id { get; set; }
        public string ReportType { get; set; } = null!;
        public int ReportedEntityId { get; set; }
        /// <summary>Şikayet eden kullanıcının adı soyadı (admin panelde gösterim için).</summary>
        public string? ReporterFullName { get; set; }
        /// <summary>Şikayet edilen kullanıcı adı soyadı veya etkinlik başlığı (admin panelde gösterim için).</summary>
        public string? ReportedEntityDisplayName { get; set; }
        public int ReporterUserId { get; set; }
        public string? Reason { get; set; }
        public string Status { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public int? ResolvedByUserId { get; set; }
    }
}
