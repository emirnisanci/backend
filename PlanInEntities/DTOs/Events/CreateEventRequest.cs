using System.ComponentModel.DataAnnotations;

namespace PlanIn.Entities.DTOs.Events
{
    public class CreateEventRequest
    {
        // Temel Bilgiler
        [Required(ErrorMessage = "Etkinlik başlığı zorunludur")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Başlık 3-200 karakter arasında olmalıdır")]
        public string Title { get; set; }
        
        [Required(ErrorMessage = "Açıklama zorunludur")]
        [StringLength(2000, MinimumLength = 10, ErrorMessage = "Açıklama 10-2000 karakter arasında olmalıdır")]
        public string Description { get; set; }
        
        [Required(ErrorMessage = "Kategori seçimi zorunludur")]
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir kategori seçiniz")]
        public int CategoryId { get; set; }
        
        [Required(ErrorMessage = "Tema seçimi zorunludur")]
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir tema seçiniz")]
        public int ThemeId { get; set; }

        // Mekan / Online
        public bool IsOnline { get; set; }
        
        public int? PlatformId { get; set; }
        
        [Url(ErrorMessage = "Geçerli bir URL giriniz")]
        [StringLength(500, ErrorMessage = "URL en fazla 500 karakter olabilir")]
        public string? PlatformUrl { get; set; }
        
        public int? LocationCity { get; set; }
        public int? LocationCountry { get; set; }
        
        [StringLength(500, ErrorMessage = "Adres tarifi en fazla 500 karakter olabilir")]
        public string? LocationAddressDirections { get; set; }
        
        [StringLength(500, ErrorMessage = "Adres en fazla 500 karakter olabilir")]
        public string? LocationAddress { get; set; }
        
        [Range(-90, 90, ErrorMessage = "Geçersiz enlem değeri")]
        public double Latitude { get; set; }
        
        [Range(-180, 180, ErrorMessage = "Geçersiz boylam değeri")]
        public double Longitude { get; set; }

        // Tarih ve Saat
        [Required(ErrorMessage = "Başlangıç tarihi zorunludur")]
        public DateTime StartDate { get; set; }
        
        [Required(ErrorMessage = "Bitiş tarihi zorunludur")]
        public DateTime EndDate { get; set; }
        
        [Required(ErrorMessage = "Başlangıç saati zorunludur")]
        public string StartTime { get; set; }
        
        [Required(ErrorMessage = "Bitiş saati zorunludur")]
        public string EndTime { get; set; }

        // Katılım Limiti ve Onay
        public bool HasLimit { get; set; }
        
        [Range(1, 10000, ErrorMessage = "Katılımcı limiti 1-10000 arasında olmalıdır")]
        public int? ParticipantLimit { get; set; }
        
        public bool RequiresApproval { get; set; }

        // 💰 Ücretlendirme
        public int? EventType { get; set; } // "Free" | "Paid"
        
        [Range(0, 999999, ErrorMessage = "Bilet fiyatı 0-999999 arasında olmalıdır")]
        public decimal? TicketPrice { get; set; }

        // Gider Yönetimi
        public int ExpenseType { get; set; } // "Shared" | "PaidByCreator" | "NoExpense"
        
        [Range(0, 999999, ErrorMessage = "Ortalama maliyet 0-999999 arasında olmalıdır")]
        public decimal? AverageCost { get; set; } // Ortalama gider kişi başı TL

        // İptal ve İade Koşulları
        public int? CancellationType { get; set; } // "Flexible" | "Moderate" | "Strict" | "VeryStrict"

        // Ek Bilgiler
        public List<string>? Rules { get; set; }
        public List<string>? Photos { get; set; }
    }
}