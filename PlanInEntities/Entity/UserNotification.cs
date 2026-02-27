using System.ComponentModel.DataAnnotations;

namespace PlanIn.Entities.Entity
{
    public class UserNotification : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Message { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsRead { get; set; } = false;

        public User User { get; set; }
    }
}
