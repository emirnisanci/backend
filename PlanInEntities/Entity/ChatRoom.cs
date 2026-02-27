using System.ComponentModel.DataAnnotations;

namespace PlanIn.Entities.Entity
{
    public class ChatRoom : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public int EventId { get; set; }
        public Event Event { get; set; }
        public ICollection<ChatMessage> Messages { get; set; }
        public ICollection<ChatRoomMember> Members { get; set; }
    }
}
