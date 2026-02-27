using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PlanIn.Business.Interface;
using PlanIn.Core.Helpers;
using PlanIn.DataAccess.EF.Contexts;
using PlanIn.Entities.DTOs.Auth;
using PlanIn.Entities.Entity;

namespace PlanIn.Business.Service;

public class AuthService : IAuthService
{
    private readonly BaseContext _context;
    private readonly IConfiguration _config;
    private readonly IS3Service _s3Service;
    private readonly INotificationService _notificationService; // mail/sms için kullanılacak

    public AuthService(BaseContext context, IConfiguration config, IS3Service s3Service,
        INotificationService notificationService)
    {
        _context = context;
        _config = config;
        _s3Service = s3Service;
        _notificationService = notificationService;
    }

    public async Task<User> RegisterAsync(RegisterDto dto)
    {
        try
        {
            // email zorunlu olmalı
            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new ArgumentException("Email zorunludur.");

            // Email format kontrolü
            if (!dto.Email.Contains("@"))
                throw new ArgumentException("Geçerli bir email adresi giriniz.");

            // aynı email varsa hata dön
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (existingUser != null)
                throw new InvalidOperationException("Bu email ile zaten bir hesap mevcut.");

            var user = new User
            {
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.PasswordHash), // plain şifre geliyor
                
                // Bireysel alanlar (Topluluk ise null olmalı)
                FullName = !dto.IsCommunity ? dto.FullName : null,
                Profession = !dto.IsCommunity ? dto.Profession : null,
                
                IsCommunity = dto.IsCommunity,
                CountryId = 1, // sabit 1 Türkiye
                
                // Topluluk alanları (Bireysel ise null olmalı)
                CommunityName = dto.IsCommunity ? dto.CommunityName : null,
                CommunityArea = dto.IsCommunity ? dto.CommunityArea : null,
                CommunityDescription = dto.IsCommunity ? dto.CommunityDescription : null,

                CityId = dto.CityId,
                Phone = dto.Phone,
                
                InstagramUrl = dto.InstagramUrl,
                FacebookUrl = dto.FacebookUrl,
                LinkedinUrl = dto.LinkedinUrl,
                WebsiteUrl = dto.WebsiteUrl,
                AcceptedTermsAt = dto.TermsAccepted ? DateTime.UtcNow : null,
                Created_at = DateTime.Now,
            };

            // ProfileImage upload
            if (dto.ProfileImage != null)
            {
                try
                {
                    Console.WriteLine($"Uploading profile image: {dto.ProfileImage.FileName}, Size: {dto.ProfileImage.Length} bytes");
                    var url = await _s3Service.UploadFileAsync(dto.ProfileImage, "Users");
                    user.ProfileImageUrl = url;
                    Console.WriteLine($"Profile image uploaded successfully: {url}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Profile image upload error: {ex.Message}");
                    // Resim yüklenemese bile kullanıcı kaydı devam etsin
                    // throw; // Bu satırı uncomment edersen resim zorunlu olur
                }
            }

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            Console.WriteLine($"User registered successfully: {user.Email}, ID: {user.Id}");
            return user;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"RegisterAsync Error: {ex.Message}");
            Console.WriteLine($"StackTrace: {ex.StackTrace}");
            throw;
        }
    }

    public async Task<string> LoginAsync(LoginDto dto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == dto.Email);
        if (user == null || string.IsNullOrEmpty(user.PasswordHash) || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Kullanıcı Bulunamadı. Lütfen Giriş Bilgilerinizi Kontrol Ediniz.");

        // Ban kontrolü
        if (user.IsBanned)
        {
            var banMessage = string.IsNullOrEmpty(user.BanReason)
                ? "Hesabınız yönetici tarafından engellenmiştir. Detaylı bilgi için destek ekibiyle iletişime geçin."
                : $"Hesabınız yönetici tarafından engellenmiştir. Sebep: {user.BanReason}";
            
            throw new UnauthorizedAccessException(banMessage);
        }

        var claims = new List<Claim>
        {
            new Claim("Id", user.Id.ToString()),
            new Claim("FullName", user.FullName ?? user.CommunityName ?? ""),
            new Claim("Email", user.Email),
            new Claim("IsBanned", user.IsBanned.ToString()),
            new Claim("role", user.IsAdmin ? "Admin" : "User"),
            new Claim(ClaimTypes.Role, user.IsAdmin ? "Admin" : "User")
        };

        return JwtHelper.GenerateJwtToken(user.Email,
            _config["JwtSettings:Secret"],
            _config["JwtSettings:Issuer"],
            Convert.ToDouble(_config["JwtSettings:ExpirationInDays"]),
            claims);
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(x => x.Email == email);
    }

    public async Task<bool> GenerateOtpAsync(ForgotPasswordDto dto)
    {
        var otp = new Random().Next(100000, 999999).ToString();

        var record = new OTPRecord
        {
            EmailOrPhone = dto.EmailOrPhone,
            Code = otp,
            ExpireAt = DateTime.UtcNow.AddMinutes(10)
        };

        _context.OTPRecords.Add(record);
        await _context.SaveChangesAsync();

        // entegrasyon belirsiz → generic notification
        return await _notificationService.NotifyUserByEmailOrSms(dto.EmailOrPhone, "Şifre Sıfırlama",
            $"Şifre sıfırlama kodunuz: {otp}");
    }

    public async Task<bool> VerifyOtpAndResetPasswordAsync(VerifyOtpDto dto)
    {
        var otp = await _context.OTPRecords
            .Where(o => o.EmailOrPhone == dto.EmailOrPhone && o.Code == dto.Code && o.ExpireAt > DateTime.UtcNow)
            .OrderByDescending(o => o.Id)
            .FirstOrDefaultAsync();

        if (otp == null) return false;

        var user = await _context.Users.FirstOrDefaultAsync(u =>
            u.Email == dto.EmailOrPhone || u.Phone == dto.EmailOrPhone);
        if (user == null) return false;

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        _context.Users.Update(user);

        // OTP kodunu invalidate et
        _context.OTPRecords.Remove(otp);

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdatePasswordAsync(UpdatePasswordDto dto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.UserId);
        if (user == null) return false;

        // Eski şifre doğru mu?
        bool isOldCorrect = BCrypt.Net.BCrypt.Verify(dto.OldPassword, user.PasswordHash);
        if (!isOldCorrect)
            throw new InvalidOperationException("Eski şifre hatalı.");

        // Yeni şifreyi hashle
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

        _context.Users.Update(user);
        await _context.SaveChangesAsync();

        return true;
    }

}