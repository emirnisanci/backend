using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlanIn.Business.Interface;
using PlanIn.DataAccess.EF.Contexts;
using PlanIn.Entities.DTOs.Categories;
using PlanIn.Entities.DTOs.Notifications;
using PlanIn.Entities.DTOs.Users;
using PlanIn.Entities.DTOs.Common;

namespace PlanIn.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly INotificationService _notificationService;
        private readonly IAdminService _adminService;

        public AdminController(
            IUserService userService, 
            INotificationService notificationService,
            IAdminService adminService)
        {
            _userService = userService;
            _notificationService = notificationService;
            _adminService = adminService;
        }

        // ==================== USER MANAGEMENT ====================

        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers(
            [FromQuery] int pageNumber = 1, 
            [FromQuery] int pageSize = 10, 
            [FromQuery] string? searchKey = null)
        {
            try
            {
                var result = await _userService.GetAllUsersAsync(pageNumber, pageSize, searchKey);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("users/{id}")]
        public async Task<IActionResult> GetUserDetails(int id)
        {
            try
            {
                var user = await _userService.GetUserDetailsByIdAsync(id);
                return Ok(user);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost("users/{id}/ban")]
        public async Task<IActionResult> BanUser(int id, [FromBody] BanUserRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Reason))
                    return BadRequest(new { message = "Ban nedeni zorunludur." });

                await _userService.BanUserAsync(id, request.Reason);
                return Ok(new { message = "Kullanıcı başarıyla banlandı." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost("users/{id}/unban")]
        public async Task<IActionResult> UnbanUser(int id)
        {
            try
            {
                await _userService.UnbanUserAsync(id);
                return Ok(new { message = "Kullanıcının banı başarıyla kaldırıldı." });
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPut("users/{id}/role")]
        public async Task<IActionResult> ChangeUserRole(int id, [FromBody] ChangeRoleRequest request)
        {
            try
            {
                await _userService.ChangeUserRoleAsync(id, request.IsAdmin);
                var message = request.IsAdmin 
                    ? "Kullanıcı admin yapıldı." 
                    : "Kullanıcının admin yetkisi kaldırıldı.";
                return Ok(new { message });
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // ==================== CATEGORY MANAGEMENT ====================

        [HttpPut("categories/{id}")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryRequest request)
        {
            await _adminService.UpdateCategoryAsync(id, request);
            return Ok(new { message = "Kategori başarıyla güncellendi." });
        }

        [HttpDelete("categories/{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            await _adminService.DeleteCategoryAsync(id);
            return Ok(new { message = "Kategori başarıyla silindi." });
        }

        [HttpPut("categories/{categoryId}/themes/{themeId}")]
        public async Task<IActionResult> UpdateTheme(int categoryId, int themeId, [FromBody] UpdateThemeRequest request)
        {
            await _adminService.UpdateThemeAsync(categoryId, themeId, request);
            return Ok(new { message = "Tema başarıyla güncellendi." });
        }

        [HttpDelete("categories/{categoryId}/themes/{themeId}")]
        public async Task<IActionResult> DeleteTheme(int categoryId, int themeId)
        {
            await _adminService.DeleteThemeAsync(categoryId, themeId);
            return Ok(new { message = "Tema başarıyla silindi." });
        }

        // ==================== NOTIFICATION MANAGEMENT ====================

        [HttpPost("notifications/broadcast")]
        public async Task<IActionResult> BroadcastNotification([FromBody] BroadcastNotificationRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Message))
                    return BadRequest(new { message = "Başlık ve mesaj zorunludur." });

                await _notificationService.BroadcastToAllUsersAsync(request.Title, request.Message, request.Data);
                return Ok(new { message = "Duyuru tüm kullanıcılara başarıyla gönderildi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost("notifications/send")]
        public async Task<IActionResult> SendNotification([FromBody] SendNotificationRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Message))
                    return BadRequest(new { message = "Başlık ve mesaj zorunludur." });

                if (request.UserId <= 0)
                    return BadRequest(new { message = "Geçerli bir kullanıcı ID'si gereklidir." });

                await _notificationService.SendNotificationToUserAsync(request.UserId, request.Title, request.Message, request.Data);
                return Ok(new { message = "Bildirim başarıyla gönderildi." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // ==================== PLATFORM MANAGEMENT ====================

        [HttpGet("platforms")]
        public async Task<IActionResult> GetAllPlatforms([FromServices] IPlatformService platformService)
        {
            var platforms = await platformService.GetAllPlatformsAsync();
            return Ok(platforms);
        }

        [HttpPost("platforms")]
        public async Task<IActionResult> CreatePlatform([FromBody] CreatePlatformRequest request, [FromServices] IPlatformService platformService)
        {
            try
            {
                await platformService.CreatePlatformAsync(request);
                return Ok(new { message = "Platform başarıyla oluşturuldu." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("platforms/{id}")]
        public async Task<IActionResult> UpdatePlatform(int id, [FromBody] UpdatePlatformRequest request, [FromServices] IPlatformService platformService)
        {
            try
            {
                await platformService.UpdatePlatformAsync(id, request);
                return Ok(new { message = "Platform başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("platforms/{id}")]
        public async Task<IActionResult> DeletePlatform(int id, [FromServices] IPlatformService platformService)
        {
            try
            {
                await platformService.DeletePlatformAsync(id);
                return Ok(new { message = "Platform silindi veya pasife alındı." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // ==================== DASHBOARD ====================

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetAdminData([FromServices] BaseContext context)
        {
            var totalUsers = await context.Users.CountAsync();
            var totalEvents = await context.Events.CountAsync();
            var totalCommunities = await context.Users.CountAsync(u => u.IsCommunity);
            var bannedUsers = await context.Users.CountAsync(u => u.IsBanned);
            var activeEvents = await context.Events.CountAsync(e => e.StartDate > DateTime.Now);

            return Ok(new
            {
                success = true,
                data = new
                {
                    totalUsers,
                    totalEvents,
                    totalCommunities,
                    bannedUsers,
                    activeEvents,
                    timestamp = DateTime.UtcNow
                }
            });
        }
    }
}
