using System.ComponentModel.DataAnnotations;

namespace PlanIn.Entities.Entity
{
    public class ChatMessage : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public int ChatRoomId { get; set; }
        public int SenderId { get; set; }
        public string Message { get; set; }
        public DateTime SentAt { get; set; }
        public ChatRoom ChatRoom { get; set; }
        public User Sender { get; set; }
    }
}
