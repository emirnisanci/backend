namespace PlanIn.Entities.DTOs.User
{
    public class BlockedUserDto
    {
        public int UserId { get; set; }
        public string? FullName { get; set; }
        public string? CommunityName { get; set; }
        public string? ProfileImageUrl { get; set; }
    }
}
