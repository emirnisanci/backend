using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlanIn.Business.Interface;
using PlanIn.Core.Helpers;

namespace PlanIn.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,User")]
    public class UserBlocksController : ControllerBase
    {
        private readonly IUserBlockService _userBlockService;

        public UserBlocksController(IUserBlockService userBlockService)
        {
            _userBlockService = userBlockService;
        }

        /// <summary>Kullanıcıyı engelle</summary>
        [HttpPost("block")]
        public async Task<IActionResult> Block([FromQuery] int blockedUserId)
        {
            int currentUserId = JwtHelper.GetUserId();
            if (currentUserId == 0)
                return Unauthorized(new { message = "Oturum açmanız gerekiyor." });

            try
            {
                await _userBlockService.BlockUserAsync(currentUserId, blockedUserId);
                return Ok(new { message = "Kullanıcı engellendi." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>Engeli kaldır</summary>
        [HttpDelete("unblock")]
        public async Task<IActionResult> Unblock([FromQuery] int blockedUserId)
        {
            int currentUserId = JwtHelper.GetUserId();
            if (currentUserId == 0)
                return Unauthorized(new { message = "Oturum açmanız gerekiyor." });

            await _userBlockService.UnblockUserAsync(currentUserId, blockedUserId);
            return Ok(new { message = "Engel kaldırıldı." });
        }

        /// <summary>Engellediğim kullanıcı ID listesi</summary>
        [HttpGet("list")]
        public async Task<IActionResult> GetBlockedList()
        {
            int currentUserId = JwtHelper.GetUserId();
            if (currentUserId == 0)
                return Unauthorized(new { message = "Oturum açmanız gerekiyor." });

            var ids = await _userBlockService.GetBlockedUserIdsAsync(currentUserId);
            return Ok(new { blockedUserIds = ids });
        }

        /// <summary>Engellediğim kullanıcılar (ad, profil resmi) – yönetim sayfası için</summary>
        [HttpGet("blocked-users")]
        public async Task<IActionResult> GetBlockedUsersWithDetails()
        {
            int currentUserId = JwtHelper.GetUserId();
            if (currentUserId == 0)
                return Unauthorized(new { message = "Oturum açmanız gerekiyor." });

            var list = await _userBlockService.GetBlockedUsersWithDetailsAsync(currentUserId);
            return Ok(list);
        }

        /// <summary>Bu kullanıcıyı engelledim mi?</summary>
        [HttpGet("check")]
        public async Task<IActionResult> CheckBlocked([FromQuery] int userId)
        {
            int currentUserId = JwtHelper.GetUserId();
            if (currentUserId == 0)
                return Unauthorized(new { message = "Oturum açmanız gerekiyor." });

            var isBlocked = await _userBlockService.IsBlockedAsync(currentUserId, userId);
            return Ok(new { isBlocked });
        }
    }
}
