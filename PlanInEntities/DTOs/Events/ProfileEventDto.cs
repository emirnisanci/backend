using System.Text.Json.Serialization;

namespace PlanIn.Entities.DTOs.Events;

public class ProfileEventDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string CategoryName { get; set; }
    public bool IsOnline { get; set; }
    public string? EventImageUrl { get; set; }
    public int? PlatformId { get; set; }
    public string? PlatformName { get; set; }
    public string? PlatformIconUrl { get; set; }
    
    public int? LocationCity { get; set; }
    public int? LocationCountry { get; set; }
    public string? LocationAddress { get; set; }
    public string? LocationAddressDirections { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    /// <summary>Biten etkinlikler için ortalama puan (1-5).</summary>
    [JsonPropertyName("averageRating")]
    public double AverageRating { get; set; }
}