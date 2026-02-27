using System.ComponentModel.DataAnnotations;

namespace PlanIn.Entities.Entity
{
    public class EventTheme : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? ColorCode { get; set; }
        
        public int CategoryId { get; set; }
        public virtual EventCategory? Category { get; set; }
    }
}
