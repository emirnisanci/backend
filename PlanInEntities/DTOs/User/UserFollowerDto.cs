namespace PlanIn.Entities.DTOs.Users
{
    public class UserFollowerDto
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? ProfileImageUrl { get; set; }
        public int FollowersCount { get; set; }
    }
}