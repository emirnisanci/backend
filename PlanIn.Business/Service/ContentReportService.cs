using Microsoft.EntityFrameworkCore;
using PlanIn.Business.Interface;
using PlanIn.DataAccess.EF.Contexts;
using PlanIn.Entities.DTOs.ContentReport;
using PlanIn.Entities.Entity;

namespace PlanIn.Business.Service
{
    public class ContentReportService : IContentReportService
    {
        private readonly BaseContext _context;

        public ContentReportService(BaseContext context)
        {
            _context = context;
        }

        public async Task ReportAsync(int reporterUserId, CreateContentReportRequest request)
        {
            if (request.ReportType != "Event" && request.ReportType != "User")
                throw new ArgumentException("ReportType 'Event' veya 'User' olmalıdır.");

            var entity = new ContentReport
            {
                ReportType = request.ReportType,
                ReportedEntityId = request.ReportedEntityId,
                ReporterUserId = reporterUserId,
                Reason = request.Reason,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };
            _context.ContentReports.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<List<ContentReportDto>> GetMyReportsAsync(int userId)
        {
            return await _context.ContentReports
                .AsNoTracking()
                .Where(r => r.ReporterUserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new ContentReportDto
                {
                    Id = r.Id,
                    ReportType = r.ReportType,
                    ReportedEntityId = r.ReportedEntityId,
                    ReporterUserId = r.ReporterUserId,
                    Reason = r.Reason,
                    Status = r.Status,
                    CreatedAt = r.CreatedAt,
                    ResolvedAt = r.ResolvedAt,
                    ResolvedByUserId = r.ResolvedByUserId
                })
                .ToListAsync();
        }

        public async Task<List<ContentReportDto>> GetAllReportsAsync()
        {
            return await _context.ContentReports
                .AsNoTracking()
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new ContentReportDto
                {
                    Id = r.Id,
                    ReportType = r.ReportType,
                    ReportedEntityId = r.ReportedEntityId,
                    ReporterUserId = r.ReporterUserId,
                    ReporterFullName = _context.Users
                        .Where(u => u.Id == r.ReporterUserId)
                        .Select(u => u.FullName)
                        .FirstOrDefault(),
                    ReportedEntityDisplayName = r.ReportType == "User"
                        ? _context.Users.Where(u => u.Id == r.ReportedEntityId).Select(u => u.FullName).FirstOrDefault()
                        : _context.Events.Where(e => e.Id == r.ReportedEntityId).Select(e => e.Title).FirstOrDefault(),
                    Reason = r.Reason,
                    Status = r.Status,
                    CreatedAt = r.CreatedAt,
                    ResolvedAt = r.ResolvedAt,
                    ResolvedByUserId = r.ResolvedByUserId
                })
                .ToListAsync();
        }

        public async Task ResolveReportAsync(int reportId, string status, int resolvedByUserId)
        {
            var report = await _context.ContentReports.FindAsync(reportId);
            if (report == null)
                throw new InvalidOperationException("Şikayet bulunamadı.");

            if (status != "Resolved" && status != "Rejected")
                throw new ArgumentException("Status 'Resolved' veya 'Rejected' olmalıdır.");

            report.Status = status;
            report.ResolvedAt = DateTime.UtcNow;
            report.ResolvedByUserId = resolvedByUserId;
            await _context.SaveChangesAsync();
        }
    }
}
