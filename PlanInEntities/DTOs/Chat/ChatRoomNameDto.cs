namespace PlanIn.Entities.DTOs.Chat;

public class ChatRoomNameDto
{
    public int ChatRoomId { get; set; }
    public string RoomName { get; set; } = null!;
    public int EventId { get; set; }
    public DateTime EventEndDate { get; set; }
}