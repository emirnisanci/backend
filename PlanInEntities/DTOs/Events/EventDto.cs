using PlanIn.Entities.DTOs.Users;

namespace PlanIn.Entities.DTOs.Events
{
    public class EventDto
    {
        public int Id { get; set; }

        // Temel Bilgiler
        public string Title { get; set; }
        public string Description { get; set; }

        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }

        public int ThemeId { get; set; }
        public string? ThemeName { get; set; }

        // Mekan / Online
        public bool IsOnline { get; set; }
        public int? PlatformId { get; set; }
        public string? PlatformName { get; set; }
        public string? PlatformIconUrl { get; set; }
        public string? PlatformUrl { get; set; }

        public int? LocationCity { get; set; }
        public int? LocationCountry { get; set; }
        public string? LocationAddressDirections { get; set; }
        public string? LocationAddress { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        // Tarih ve Saat
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }

        // Katılım Limiti ve Onay
        public bool HasLimit { get; set; }
        public int? ParticipantLimit { get; set; }
        public bool RequiresApproval { get; set; }

        // Organizasyon Sahibi
        public int CreatorId { get; set; }
        public string? CreatorName { get; set; }

        // Gider Yönetimi
        public int ExpenseType { get; set; }
        public int? CancellationType { get; set; }
        public int ParticipantsCount { get; set; }
        public double AverageRating { get; set; }
        
        public List<ParticipantDto> TopParticipants { get; set; }

        // Ek Bilgiler
        public List<string>? Participants { get; set; }
        public List<string>? Rules { get; set; }
        public List<string>? Photos { get; set; }
        
        public bool IsFinished => EndDate < DateTime.Now;
    }
}