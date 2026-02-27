using PlanIn.Entities.DTOs.ContentReport;

namespace PlanIn.Business.Interface
{
    public interface IContentReportService
    {
        Task ReportAsync(int reporterUserId, CreateContentReportRequest request);
        Task<List<ContentReportDto>> GetMyReportsAsync(int userId);
        Task<List<ContentReportDto>> GetAllReportsAsync(); // Admin
        Task ResolveReportAsync(int reportId, string status, int resolvedByUserId); // Admin: Resolved, Rejected
    }
}
