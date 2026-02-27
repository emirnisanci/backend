using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace PlanIn.Entities.DTOs.Users
{
    public class UpdateUserProfileDto
    {
        [Required]
        public int Id { get; set; }

        [MaxLength(200)]
        public string? FullName { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }

        public int? CityId { get; set; }

        [MaxLength(150)]
        public string? Profession { get; set; }

        public bool? IsCommunity { get; set; }

        public string? CommunityName { get; set; }
        public string? CommunityArea { get; set; }
        public string? CommunityDescription { get; set; }

        public string? InstagramUrl { get; set; }
        public string? FacebookUrl { get; set; }
        public string? LinkedinUrl { get; set; }
        public string? WebsiteUrl { get; set; }

        public IFormFile? ProfileImage { get; set; }
    }
}