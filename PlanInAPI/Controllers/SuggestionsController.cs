using Microsoft.AspNetCore.Mvc;
using PlanIn.Business.Interface;
using PlanIn.Entities.DTOs.Suggestions;

namespace PlanIn.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SuggestionsController : ControllerBase
    {
        private readonly ISuggestionService _service;

        public SuggestionsController(ISuggestionService service)
        {
            _service = service;
        }

        /// <summary>
        /// Yeni şikayet veya öneri gönder
        /// </summary>
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateSuggestionRequest request)
        {
            await _service.CreateAsync(request);
            return Ok(new { message = "Teşekkürler! Mesajınız iletildi." });
        }

        /// <summary>
        /// Tüm şikayet/önerileri getir (admin panel için)
        /// </summary>
        [HttpGet("list")]
        public async Task<IActionResult> GetAll()
        {
            var suggestions = await _service.GetAllAsync();
            return Ok(suggestions);
        }

        /// <summary>
        /// Şikayet/öneriyi sil (admin)
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok(new { message = "Kayıt silindi." });
        }
    }
}