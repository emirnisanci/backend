using System.ComponentModel.DataAnnotations;

namespace PlanIn.Entities.Entity
{
    public class EventPhoto : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public string Url { get; set; }
        public int EventId { get; set; }
        public Event Event { get; set; }
    }
}
