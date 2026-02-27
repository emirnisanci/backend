using Microsoft.AspNetCore.Mvc;
using PlanIn.Business.Interface;
using PlanIn.Entities.DTOs.Users;

namespace PlanIn.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IParticipantReviewService _participantReviewService;

        public UsersController(IUserService userService, IParticipantReviewService participantReviewService)
        {
            _userService = userService;
            _participantReviewService = participantReviewService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProfile(int id)
        {
            var user = await _userService.GetProfileAsync(id);
            if (user == null)
                return NotFound(new { message = "Kullanıcı bulunamadı." });
            return Ok(user);
        }

        /// <summary>Kullanıcıya verilen katılımcı değerlendirmeleri (kim kaç puan vermiş, yorumu ne).</summary>
        [HttpGet("{id}/participant-reviews")]
        public async Task<IActionResult> GetParticipantReviews(int id, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var reviews = await _participantReviewService.GetReviewsForUserAsync(id, pageNumber, pageSize);
            return Ok(reviews);
        }

        [HttpPost("follow")]
        public async Task<IActionResult> Follow([FromQuery] int followerId, [FromQuery] int followedId)
        {
            await _userService.FollowAsync(followerId, followedId);
            return Ok(new { message = "Takip edildi." });
        }

        [HttpPost("unfollow")]
        public async Task<IActionResult> Unfollow([FromQuery] int followerId, [FromQuery] int followedId)
        {
            await _userService.UnfollowAsync(followerId, followedId);
            return Ok(new { message = "Takipten çıkıldı." });
        }

        [HttpGet("followers")]
        public async Task<IActionResult> GetFollowers()
        {
            try
            {
                var followers = await _userService.GetFollowersAsync();
                return Ok(followers);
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

        [HttpGet("following")]
        public async Task<IActionResult> GetFollowing()
        {
            try
            {
                var following = await _userService.GetFollowingAsync();
                return Ok(following);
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

        
        [HttpPut("update-profile")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateProfile([FromForm] UpdateUserProfileDto dto)
        {
            try
            {
                await _userService.UpdateProfileAsync(dto);
                return Ok(new { message = "Profil başarıyla güncellendi." });
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "Profil güncellenirken bir hata oluştu." });
            }
        }
        
        [HttpGet("past-events")]
        public async Task<IActionResult> GetPastEvents([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                var result = await _userService.GetPastEventsAsync(pageNumber, pageSize);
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

        // 🔹 Katılacağım (gelecek) etkinlikler
        [HttpGet("upcoming-events")]
        public async Task<IActionResult> GetUpcomingEvents([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                var result = await _userService.GetUpcomingEventsAsync(pageNumber, pageSize);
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
        
        [HttpGet("getuser")]
        public async Task<IActionResult> GetUser()
        {
            var user = await _userService.GetUser();
            if (user == null)
                return NotFound(new { message = "Kullanıcı bulunamadı." });
            return Ok(user);
        }
        [HttpDelete("delete-account")]
        public async Task<IActionResult> DeleteAccount()
        {
            try
            {
                int userId = Core.Helpers.JwtHelper.GetUserId();
                if (userId == 0) return Unauthorized(new { message = "Kullanıcı doğrulanamadı." });

                await _userService.DeleteAccountAsync(userId);
                return Ok(new { message = "Hesap ve ilgili tüm veriler başarıyla silindi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}