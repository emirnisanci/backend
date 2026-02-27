using System.ComponentModel.DataAnnotations;

namespace PlanIn.Entities.Entity
{
    public class UserFollower : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public int FollowerId { get; set; }
        public int FollowedId { get; set; }
        public User Follower { get; set; }
        public User Followed { get; set; }
    }
}
