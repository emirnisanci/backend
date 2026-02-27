namespace PlanIn.Entities.DTOs.Chat;

public class ChatMessageDto
{
    public int Id { get; set; }
    public int ChatRoomId { get; set; }
    public int SenderId { get; set; }
    public string Message { get; set; } = null!;
    public DateTime SentAt { get; set; }
    public ChatSenderDto Sender { get; set; } = null!;
}