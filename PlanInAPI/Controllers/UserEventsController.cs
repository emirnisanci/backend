using Microsoft.AspNetCore.Mvc;
using PlanIn.Business.Interface;

namespace PlanIn.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserEventsController : ControllerBase
    {
        private readonly IUserEventService _userEventService;

        public UserEventsController(IUserEventService userEventService)
        {
            _userEventService = userEventService;
        }

        [HttpGet("history")]
        public async Task<IActionResult> GetUserEventHistory()
        {
            try
            {
                var result = await _userEventService.GetUserEventHistoryAsync();
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}