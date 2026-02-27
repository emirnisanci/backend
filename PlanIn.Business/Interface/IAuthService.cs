using PlanIn.Entities.DTOs.Auth;
using PlanIn.Entities.Entity;

namespace PlanIn.Business.Interface;

public interface IAuthService
{
    Task<User> RegisterAsync(RegisterDto dto);
    Task<string> LoginAsync(LoginDto dto);
    Task<User?> GetUserByEmailAsync(string email);
    Task<bool> GenerateOtpAsync(ForgotPasswordDto dto);   // forgot password
    Task<bool> VerifyOtpAndResetPasswordAsync(VerifyOtpDto dto); // new password
    
    Task<bool> UpdatePasswordAsync(UpdatePasswordDto dto);
}