using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlanIn.DataAccess.EF.Contexts;

namespace PlanIn.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminStatsController : ControllerBase
    {
        private readonly BaseContext _context;
        public AdminStatsController(BaseContext context) => _context = context;

        [HttpGet("metrics")]
        public async Task<IActionResult> GetMetrics()
        {
            var totalUsers = await _context.Users.CountAsync();
            var totalEvents = await _context.Events.CountAsync();
            var totalMessages = await _context.ChatMessages.CountAsync();
            var totalNotifications = await _context.UserNotifications.CountAsync();


            return Ok(new
            {
                totalUsers,
                totalEvents,
                totalMessages,
                totalNotifications
            });
        }
    }
}
