using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlanIn.Business.Interface;
using PlanIn.DataAccess.EF.Contexts;
using System;

namespace PlanIn.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly BaseContext _context;
        private readonly IReportService _reportService;

        public ReportsController(BaseContext context, IReportService reportService)
        {
            _context = context;
            _reportService = reportService;
        }

        [HttpGet("events")]
        public async Task<IActionResult> ExportEvents([FromQuery] string format = "csv")
        {
            var events = await _context.Events.ToListAsync();
            var bytes = _reportService.GenerateEventReport(events, format);

            var contentType = format == "pdf" ? "application/pdf" :
                              format == "excel" ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" :
                              "text/csv";

            var fileName = format == "pdf" ? "events.pdf" :
                            format == "excel" ? "events.xlsx" : "events.csv";

            return File(bytes, contentType, fileName);
        }
    }
}
