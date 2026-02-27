using PlanIn.Entities.DTOs.Events;

namespace PlanIn.Entities.DTOs.Users
{
    public class UserProfileDto
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Profession { get; set; }
        public string? CityName { get; set; }
        public string? CountryName { get; set; }
        public bool IsCommunity { get; set; }
        public string? CommunityName { get; set; }
        public string? CommunityArea { get; set; }
        public string? ProfileImageUrl { get; set; }

        // 👇 yeni alanlar
        public List<ProfileEventDto> JoinedEvents { get; set; }
        public List<ProfileEventDto> CreatedEvents { get; set; }
        public int FollowerCount { get; set; }
        public int FollowingCount { get; set; }
        public int? CountryId { get; set; }
        public int? CityId { get; set; }
        public double AverageRating { get; set; }
        /// <summary>Katılımcı olarak aldığı ortalama puan (etkinlikte birlikte olan kişilerin değerlendirmesi)</summary>
        public double ParticipantAverageRating { get; set; }
        /// <summary>Kaç kişi tarafından değerlendirilmiş (katılımcı puanı)</summary>
        public int ParticipantReviewCount { get; set; }
    }
}