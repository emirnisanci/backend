using System.ComponentModel.DataAnnotations;

namespace PlanIn.Entities.Entity
{
    public class EventParticipant : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public int EventId { get; set; }
        public int UserId { get; set; }
        public bool IsApproved { get; set; }
        public Event Event { get; set; }
        public User User { get; set; }
    }
}
