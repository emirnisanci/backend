using Microsoft.AspNetCore.Mvc;
using PlanIn.Business.Interface;

namespace PlanIn.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlatformsController : ControllerBase
    {
        private readonly IPlatformService _platformService;

        public PlatformsController(IPlatformService platformService)
        {
            _platformService = platformService;
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetActivePlatforms()
        {
            var platforms = await _platformService.GetActivePlatformsAsync();
            return Ok(platforms);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPlatformById(int id)
        {
            var platform = await _platformService.GetPlatformByIdAsync(id);
            if (platform == null)
                return NotFound(new { message = "Platform bulunamadı." });
                
            return Ok(platform);
        }
    }
}
