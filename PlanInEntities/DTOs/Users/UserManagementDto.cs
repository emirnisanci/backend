namespace PlanIn.Entities.DTOs.Users
{
    public class AdminUserListDto
    {
        public int Id { get; set; }
        public string? Email { get; set; }
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public bool IsCommunity { get; set; }
        public string? CommunityName { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsBanned { get; set; }
        public string? BanReason { get; set; }
        public DateTime? BannedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int TotalEvents { get; set; }
        public int TotalFollowers { get; set; }
        public int TotalFollowing { get; set; }
    }

    public class AdminUserDetailDto
    {
        public int Id { get; set; }
        public string? Email { get; set; }
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public string? ProfileImageUrl { get; set; }
        public bool IsCommunity { get; set; }
        public string? CommunityName { get; set; }
        public string? CommunityArea { get; set; }
        public string? CommunityDescription { get; set; }
        public string? Profession { get; set; }
        public string? InstagramUrl { get; set; }
        public string? FacebookUrl { get; set; }
        public string? LinkedinUrl { get; set; }
        public string? WebsiteUrl { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsBanned { get; set; }
        public string? BanReason { get; set; }
        public DateTime? BannedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        // İstatistikler
        public int TotalEventsCreated { get; set; }
        public int TotalEventsJoined { get; set; }
        public int TotalFollowers { get; set; }
        public int TotalFollowing { get; set; }
        
        // Şehir ve Ülke Bilgileri
        public int? CityId { get; set; }
        public string? CityName { get; set; }
        public int? CountryId { get; set; }
        public string? CountryName { get; set; }
    }

    public class BanUserRequest
    {
        public string Reason { get; set; } = string.Empty;
    }

    public class ChangeRoleRequest
    {
        public bool IsAdmin { get; set; }
    }
}
