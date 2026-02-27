using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http;

namespace PlanIn.Entities.Entity
{
    public class User : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public string? Email { get; set; }
        public string? PasswordHash { get; set; }
        public string? FullName { get; set; } // For Individual
        public string? Phone { get; set; }
        
        // Foreign key
        public int? CityId { get; set; }

        [ForeignKey(nameof(CityId))]
        public City? City { get; set; }   // Navigation property
        
        public int? CountryId { get; set; }

        [ForeignKey(nameof(CountryId))]
        public Country? Country { get; set; }   // Navigation property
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
        public string? ExpoPushToken { get; set; } // For Expo push notifications
        [NotMapped]  // DB’ye gitmesin
        public IFormFile? ProfileImage { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsBanned { get; set; }
        public string? BanReason { get; set; }
        public DateTime? BannedAt { get; set; }
        /// <summary>EULA/Kullanım koşulları kabul tarihi (App Store Guideline 1.2)</summary>
        public DateTime? AcceptedTermsAt { get; set; }

        [JsonIgnore]
        public ICollection<EventParticipant>? EventParticipants { get; set; } = null!;
        [JsonIgnore]
        public ICollection<Event>? CreatedEvents { get; set; } = null!;
        [JsonIgnore]
        public ICollection<UserFollower>? Followers { get; set; } = null!;
        [JsonIgnore]
        public ICollection<UserFollower>? Following { get; set; } = null!;
        [JsonIgnore]
        public ICollection<UserBlock>? BlockedUsers { get; set; } = null!;  // Benim engellediklerim
        [JsonIgnore]
        public ICollection<UserBlock>? BlockedByUsers { get; set; } = null!; // Beni engelleyenler

    }
}
