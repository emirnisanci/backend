using System.ComponentModel.DataAnnotations;

public class UpdateEventRequest
{
    [Required(ErrorMessage = "Etkinlik ID'si zorunludur")]
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir etkinlik ID'si giriniz")]
    public int Id { get; set; }
    
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Başlık 3-200 karakter arasında olmalıdır")]
    public string? Title { get; set; }
    
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "Açıklama 10-2000 karakter arasında olmalıdır")]
    public string? Description { get; set; }
    
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir kategori seçiniz")]
    public int? CategoryId { get; set; }
    
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir tema seçiniz")]
    public int? ThemeId { get; set; }
    
    public bool? IsOnline { get; set; }
    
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
    public double? Latitude { get; set; }
    
    [Range(-180, 180, ErrorMessage = "Geçersiz boylam değeri")]
    public double? Longitude { get; set; }
    
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? StartTime { get; set; }
    public string? EndTime { get; set; }
    public bool? HasLimit { get; set; }
    
    [Range(1, 10000, ErrorMessage = "Katılımcı limiti 1-10000 arasında olmalıdır")]
    public int? ParticipantLimit { get; set; }
    
    public bool? RequiresApproval { get; set; }

    // Yeni Alanlar
    public int? EventType { get; set; } 
    
    [Range(0, 999999, ErrorMessage = "Bilet fiyatı 0-999999 arasında olmalıdır")]
    public decimal? TicketPrice { get; set; }
    
    public int ExpenseType { get; set; }
    
    [Range(0, 999999, ErrorMessage = "Ortalama maliyet 0-999999 arasında olmalıdır")]
    public decimal? AverageCost { get; set; }
    
    public int? CancellationType { get; set; }

    public List<string>? Rules { get; set; }
}