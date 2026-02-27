using PlanIn.Entities.DTOs.Events;

namespace PlanIn.Entities.DTOs.Users;

public class EventWithCountDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string CategoryName { get; set; }
    public string ThemeName { get; set; }
    public int CategoryId { get; set; }
    public int ThemeId { get; set; }
    public bool IsOnline { get; set; }
    public int? PlatformId { get; set; }
    public string? PlatformName { get; set; }
    public string? PlatformIconUrl { get; set; }
    public string? PlatformUrl { get; set; }
    
    public int? LocationCity { get; set; }
    public int? LocationCountry { get; set; }
    public string? LocationAddress { get; set; }
    public string? LocationAddressDirections { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    
    public int? ParticipantLimit { get; set; }
    public int ParticipantsCount { get; set; }  // 👈 Katılımcı sayısı
    
    public List<ParticipantDto> TopParticipants { get; set; }
    
    public double AverageRating { get; set; }      // 👈 1–5 arası ortalama
    public string? EventPhotoUrl { get; set; }

}