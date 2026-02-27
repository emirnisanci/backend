using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlanIn.DataAccess.EF.Contexts;

namespace PlanIn.API.Controllers
{
    /// <summary>
    /// Health check endpoints for monitoring application status
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly BaseContext _context;
        private readonly ILogger<HealthController> _logger;

        public HealthController(BaseContext context, ILogger<HealthController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Basic health check - returns 200 if application is running
        /// </summary>
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                status = "healthy",
                timestamp = DateTime.UtcNow,
                application = "PlanIn.API"
            });
        }

        /// <summary>
        /// Readiness check - verifies database connectivity
        /// </summary>
        [HttpGet("ready")]
        public async Task<IActionResult> Ready()
        {
            try
            {
                // Check database connection
                await _context.Database.CanConnectAsync();
                
                return Ok(new
                {
                    status = "ready",
                    timestamp = DateTime.UtcNow,
                    database = "connected"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Readiness check failed");
                return StatusCode(503, new
                {
                    status = "not_ready",
                    timestamp = DateTime.UtcNow,
                    error = "Database connection failed"
                });
            }
        }

        /// <summary>
        /// Liveness check - verifies application is alive
        /// </summary>
        [HttpGet("live")]
        public IActionResult Live()
        {
            return Ok(new
            {
                status = "alive",
                timestamp = DateTime.UtcNow
            });
        }
    }
}
