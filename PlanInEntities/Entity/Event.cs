using System.ComponentModel.DataAnnotations;

namespace PlanIn.Entities.Entity
{
    public class Event : BaseEntity
    {
        [Key] public int Id { get; set; }

        // Temel Bilgiler
        public string Title { get; set; }
        public string Description { get; set; }

        public int CategoryId { get; set; }
        public int ThemeId { get; set; }
        public EventCategory Category { get; set; }
        public EventTheme Theme { get; set; }

        // Mekan / Online
        public bool IsOnline { get; set; }
        public int? PlatformId { get; set; }
        public EventPlatform? Platform { get; set; } // if online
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
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        // Katılım Limiti ve Onay
        public bool HasLimit { get; set; }
        public int? ParticipantLimit { get; set; }
        public bool RequiresApproval { get; set; }

        // Organizasyon Sahibi
        // base entityden gelecek.
        // Gider Yönetimi
        public int ExpenseType { get; set; } // Shared, PaidByCreator, NoExpense

        // İptal ve İade Koşulları

        public int? EventType { get; set; } // Free | Paid
        public decimal? TicketPrice { get; set; }

// Gider Yönetimi
        public decimal? AverageCost { get; set; }

// İptal tipi
        public int? CancellationType { get; set; }

        // Koleksiyonlar
        public ICollection<EventRule> Rules { get; set; }
        public ICollection<EventPhoto> Photos { get; set; }
        public ICollection<EventParticipant> Participants { get; set; }
        public ICollection<EventReview> EventReviews { get; set; }

        // Chat Room
        public ChatRoom ChatRoom { get; set; }
        public User CreatedUser { get; set; }
    }
}