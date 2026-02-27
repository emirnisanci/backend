using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlanIn.Business.Interface;

namespace PlanIn.API.Controllers
{
    [ApiController]
    [Route("api/Admin/banned-words")]
    [Authorize(Roles = "Admin")] // Only Admin can manage banned words
    public class AdminBannedWordsController : ControllerBase
    {
        private readonly IBannedWordService _bannedWordService;

        public AdminBannedWordsController(IBannedWordService bannedWordService)
        {
            _bannedWordService = bannedWordService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _bannedWordService.GetAllAsync();
            return Ok(new
            {
                success = true,
                data = list,
                count = list.Count
            });
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] AddBannedWordDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Word))
                return BadRequest(new { message = "Kelime boş olamaz." });

            try
            {
                var bannedWord = await _bannedWordService.AddWordAsync(dto.Word);
                return Ok(new
                {
                    success = true,
                    message = "Yasaklı kelime eklendi.",
                    data = bannedWord
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _bannedWordService.RemoveWordAsync(id);
            return Ok(new
            {
                success = true,
                message = "Yasaklı kelime silindi."
            });
        }
    }

    // DTO class within the same file for simplicity (or move to DTOs project)
    public class AddBannedWordDto
    {
        public string Word { get; set; } = string.Empty;
    }
}
