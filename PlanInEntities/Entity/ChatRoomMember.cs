using System.ComponentModel.DataAnnotations;

namespace PlanIn.Entities.Entity
{
    public class ChatRoomMember : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        public int ChatRoomId { get; set; }
        public int UserId { get; set; }
        public DateTime JoinedAt { get; set; }

        // Navigation
        public ChatRoom ChatRoom { get; set; }
        public User User { get; set; }
    }
}