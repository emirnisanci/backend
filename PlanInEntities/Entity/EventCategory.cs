using System.ComponentModel.DataAnnotations;

namespace PlanIn.Entities.Entity
{
    public class EventCategory : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? IconUrl { get; set; }
        public string? ColorCode { get; set; }
        public virtual ICollection<EventTheme> Themes { get; set; } = new List<EventTheme>();
    }
}
