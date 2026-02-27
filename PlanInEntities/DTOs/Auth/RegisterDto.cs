using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace PlanIn.Entities.DTOs.Auth;

public class RegisterDto
{
    public string? Email { get; set; }
    public string? PasswordHash { get; set; }
    public string? FullName { get; set; } // For Individual
    public string? Phone { get; set; }
    public int? CityId { get; set; }
    public string? Profession { get; set; } // For Individual
    public string? ProfileImageUrl { get; set; }
    public bool IsCommunity { get; set; } // true: Community, false: Individual
    public string? CommunityName { get; set; }
    public string? CommunityArea { get; set; } // (Education, Science, etc.)
    public string? CommunityDescription { get; set; }
    public string? InstagramUrl { get; set; }
    public string? FacebookUrl { get; set; }
    public string? LinkedinUrl { get; set; }
    public string? WebsiteUrl { get; set; }
    /// <summary>EULA/Kullanım koşulları kabulü (App Store Guideline 1.2)</summary>
    public bool TermsAccepted { get; set; }
    [NotMapped]  // DB’ye gitmesin
    public IFormFile? ProfileImage { get; set; }
}