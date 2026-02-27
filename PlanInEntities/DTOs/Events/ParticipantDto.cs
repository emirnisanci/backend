namespace PlanIn.Entities.DTOs.Events;

public class ParticipantDto
{
    public int UserId { get; set; }
    public string FullName { get; set; }
    public bool IsApproved { get; set; }
    public string ProfileImageUrl { get; set; }
    public int FollowersCount { get; set; } 
}