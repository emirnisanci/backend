using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PlanIn.Entities.Entity
{
    public class EventPlatform : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } // Örn: "Zoom", "Google Meet", "Microsoft Teams"
        
        [StringLength(500)]
        public string? Description { get; set; }
        
        [StringLength(500)]
        public string? IconUrl { get; set; } // Platform logosu/ikonu
        
        public bool IsActive { get; set; } = true;
        
        [JsonIgnore]
        public ICollection<Event>? Events { get; set; }
    }
}
