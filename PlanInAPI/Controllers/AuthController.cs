using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlanIn.Business.Interface;
using PlanIn.Core.Helpers;
using PlanIn.DataAccess.EF.Contexts;
using PlanIn.Entities.DTOs.Auth;
using PlanIn.Entities.Entity;

namespace PlanIn.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly BaseContext _context;
        private readonly IConfiguration _config;
        private readonly IS3Service _s3Service;
        private readonly IEmailService _emailService;

        private readonly IAuthService _authService;

        public AuthController(IAuthService authService,IEmailService emailService)
        {
            _authService = authService;
            _emailService = emailService;
        }

        [HttpPost("register")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Register([FromForm] RegisterDto dto)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(dto.Email))
                    return BadRequest(new { message = "Email zorunludur." });

                if (string.IsNullOrWhiteSpace(dto.PasswordHash))
                    return BadRequest(new { message = "Şifre zorunludur." });

                if (dto.IsCommunity && string.IsNullOrWhiteSpace(dto.CommunityName))
                    return BadRequest(new { message = "Topluluk adı zorunludur." });

                if (!dto.IsCommunity && string.IsNullOrWhiteSpace(dto.FullName))
                    return BadRequest(new { message = "Ad Soyad zorunludur." });

                if (!dto.TermsAccepted)
                    return BadRequest(new { message = "Kullanım koşullarını ve gizlilik politikasını kabul etmeniz gerekmektedir." });

                var user = await _authService.RegisterAsync(dto);
                return Ok(new { 
                    success = true,
                    message = "Kayıt başarılı.",
                    user = new
                    {
                        user.Id,
                        user.Email,
                        user.FullName,
                        user.CommunityName,
                        user.ProfileImageUrl,
                        user.IsCommunity
                    }
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                // Log the error for debugging
                Console.WriteLine($"Register Error: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                return StatusCode(500, new { 
                    success = false, 
                    message = "Beklenmeyen bir hata oluştu.",
                    error = ex.Message // Development için - production'da kaldır
                });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                var result = await _authService.LoginAsync(dto);
                var user = await _authService.GetUserByEmailAsync(dto.Email);
                if (user == null)
                    return StatusCode(500, new { success = false, message = "Kullanıcı bilgisi alınamadı. Lütfen tekrar deneyin." });

                return Ok(new {
                    token = result,
                    user = new {
                        id = user.Id,
                        email = user.Email,
                        fullName = user.FullName ?? user.CommunityName ?? "",
                        isAdmin = user.IsAdmin,
                        isCommunity = user.IsCommunity,
                        isBanned = user.IsBanned,
                        profileImageUrl = user.ProfileImageUrl
                    }
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new {
                    success = false,
                    message = "Bir hata oluştu. Lütfen daha sonra tekrar deneyin.",
                    error = ex.Message
                });
            }
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            var ok = await _authService.GenerateOtpAsync(dto);
            return Ok(new 
            { 
                status = ok,
                message = ok 
                    ? "OTP kodu gönderildi." 
                    : "OTP gönderilemedi."
            });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] VerifyOtpDto dto)
        {
            var result = await _authService.VerifyOtpAndResetPasswordAsync(dto);
            if (!result) return BadRequest("OTP geçersiz veya süresi dolmuş.");
            return Ok(new { message = "Şifre başarıyla güncellendi." });
        }
        
        [HttpPost("update-password")]
        public async Task<IActionResult> UpdatePassword([FromBody] UpdatePasswordDto dto)
        {
            try
            {
                var result = await _authService.UpdatePasswordAsync(dto);
                if (!result)
                    return NotFound(new { message = "Kullanıcı bulunamadı." });

                return Ok(new { message = "Şifre başarıyla güncellendi." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "Beklenmeyen bir hata oluştu." });
            }
        }
    }
}
