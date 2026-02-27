using PlanIn.Entities.Entity;

namespace PlanIn.Entities.DTOs.Events
{
    public class EventDetailDto : BaseEntity
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public int CategoryId { get; set; }
        public string CategoryName { get; set; }

        public int ThemeId { get; set; }
        public string ThemeName { get; set; }

        public bool IsOnline { get; set; }
        public int? PlatformId { get; set; }
        public string? PlatformName { get; set; }
        public string? PlatformIconUrl { get; set; }
        public string PlatformUrl { get; set; }

        public int? LocationCity { get; set; }
        public int? LocationCountry { get; set; }
        public string LocationAddress { get; set; }
        public string LocationAddressDirections { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }

        public bool HasLimit { get; set; }
        public int? ParticipantLimit { get; set; }
        public bool RequiresApproval { get; set; }

        public int? ExpenseType { get; set; }
        public int? EventType { get; set; }
        public decimal? TicketPrice { get; set; }
        public decimal? AverageCost { get; set; }
        public int? CancellationType { get; set; }

        public List<string> Rules { get; set; }
        public List<string> Photos { get; set; }

        public List<ParticipantDto> Participants { get; set; }
        public List<ReviewDto> Reviews { get; set; }

        public double AverageRating { get; set; }
        public int ParticipantsCount { get; set; }
        public CreatorDto CreatedUser { get; set; }

        public bool IsChatActive { get; set; }
    }


    public class CreatorDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string PhotoUrl { get; set; }
    }
}