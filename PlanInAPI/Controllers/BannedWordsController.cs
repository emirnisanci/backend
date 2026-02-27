using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlanIn.Business.Interface;

namespace PlanIn.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class BannedWordsController : ControllerBase
    {
        private readonly IBannedWordService _bannedWordService;

        public BannedWordsController(IBannedWordService bannedWordService)
        {
            _bannedWordService = bannedWordService;
        }

        /// <summary>
        /// Tüm yasaklı kelimeleri listeler (Admin)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var words = await _bannedWordService.GetAllAsync();
                return Ok(new
                {
                    success = true,
                    data = words,
                    count = words.Count
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Yasaklı kelimeler listelenirken hata oluştu.",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Yeni yasaklı kelime ekler (Admin)
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] AddBannedWordRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Word))
                    return BadRequest(new
                    {
                        success = false,
                        message = "Kelime boş olamaz."
                    });

                var bannedWord = await _bannedWordService.AddWordAsync(request.Word);
                return Ok(new
                {
                    success = true,
                    message = "Yasaklı kelime başarıyla eklendi.",
                    data = bannedWord
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Yasaklı kelime eklenirken hata oluştu.",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Yasaklı kelime siler (Admin)
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(int id)
        {
            try
            {
                await _bannedWordService.RemoveWordAsync(id);
                return Ok(new
                {
                    success = true,
                    message = "Yasaklı kelime başarıyla kaldırıldı."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Yasaklı kelime silinirken hata oluştu.",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Bir metinde yasaklı kelime var mı kontrol eder (Test için)
        /// </summary>
        [HttpPost("check")]
        public async Task<IActionResult> Check([FromBody] CheckBannedWordRequest request)
        {
            try
            {
                var containsBanned = await _bannedWordService.ContainsBannedWordAsync(request.Content);
                return Ok(new
                {
                    success = true,
                    containsBannedWord = containsBanned,
                    message = containsBanned 
                        ? "Yasaklı kelime tespit edildi." 
                        : "Yasaklı kelime bulunamadı."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Kontrol sırasında hata oluştu.",
                    error = ex.Message
                });
            }
        }
    }

    // Request DTOs
    public class AddBannedWordRequest
    {
        public string Word { get; set; } = string.Empty;
    }

    public class CheckBannedWordRequest
    {
        public string Content { get; set; } = string.Empty;
    }
}
