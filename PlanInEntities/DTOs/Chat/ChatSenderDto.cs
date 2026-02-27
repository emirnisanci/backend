namespace PlanIn.Entities.DTOs.Chat;

public class ChatSenderDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string? ProfileImageUrl { get; set; }
    public bool IsCommunity { get; set; }
    public string? CommunityName { get; set; }
    public bool IsAdmin { get; set; }
}