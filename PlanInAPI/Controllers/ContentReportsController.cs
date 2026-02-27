using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlanIn.Business.Interface;
using PlanIn.Core.Helpers;
using PlanIn.Entities.DTOs.ContentReport;

namespace PlanIn.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,User")]
    public class ContentReportsController : ControllerBase
    {
        private readonly IContentReportService _contentReportService;

        public ContentReportsController(IContentReportService contentReportService)
        {
            _contentReportService = contentReportService;
        }

        /// <summary>İçerik şikayet et (etkinlik veya kullanıcı) - Guideline 1.2</summary>
        [HttpPost("report")]
        public async Task<IActionResult> Report([FromBody] CreateContentReportRequest request)
        {
            int currentUserId = JwtHelper.GetUserId();
            if (currentUserId == 0)
                return Unauthorized(new { message = "Oturum açmanız gerekiyor." });

            if (string.IsNullOrWhiteSpace(request?.ReportType) || request.ReportedEntityId <= 0)
                return BadRequest(new { message = "ReportType ve ReportedEntityId zorunludur." });

            try
            {
                await _contentReportService.ReportAsync(currentUserId, request);
                return Ok(new { message = "Şikayetiniz alındı. İnceleme sürecinde size dönüş yapılacaktır." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>Benim gönderdiğim şikayetler</summary>
        [HttpGet("my-reports")]
        public async Task<IActionResult> GetMyReports()
        {
            int currentUserId = JwtHelper.GetUserId();
            if (currentUserId == 0)
                return Unauthorized(new { message = "Oturum açmanız gerekiyor." });

            var list = await _contentReportService.GetMyReportsAsync(currentUserId);
            return Ok(list);
        }

        /// <summary>Tüm şikayetler (Admin) - 24 saat içinde işlem yapılmalı</summary>
        [HttpGet("admin/all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllReports()
        {
            var list = await _contentReportService.GetAllReportsAsync();
            return Ok(list);
        }

        /// <summary>Şikayeti çöz (Admin): Resolved veya Rejected</summary>
        [HttpPatch("admin/{reportId}/resolve")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ResolveReport(int reportId, [FromQuery] string status)
        {
            int adminUserId = JwtHelper.GetUserId();
            if (adminUserId == 0)
                return Unauthorized();

            try
            {
                await _contentReportService.ResolveReportAsync(reportId, status, adminUserId);
                return Ok(new { message = status == "Resolved" ? "Şikayet çözüldü." : "Şikayet reddedildi." });
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
