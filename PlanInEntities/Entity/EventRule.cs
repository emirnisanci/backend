using System.ComponentModel.DataAnnotations;

namespace PlanIn.Entities.Entity
{
    public class EventRule : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public int EventId { get; set; }
        public string RuleText { get; set; }
        public Event Event { get; set; }
    }
}
