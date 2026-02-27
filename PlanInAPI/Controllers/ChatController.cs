using Microsoft.AspNetCore.Mvc;
using PlanIn.Business.Interface;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly IChatService _chatService;

    public ChatController(IChatService chatService)
    {
        _chatService = chatService;
    }

    [HttpGet("rooms/{roomId}/messages")]
    public async Task<IActionResult> GetMessages(int roomId)
    {
        var messages = await _chatService.GetMessagesAsync(roomId);
        return Ok(messages); // istersen DTO'ya map edebilirsin
    }
    
    [HttpPost("room/{roomId}/join")]
    public async Task<IActionResult> RoomJoin(int roomId)
    {
        var result = await _chatService.RoomJoin(roomId);
        if (!result)
            return BadRequest(new { message = "Odaya katılırken bir hata oluştu" ,status = "false" });

        return Ok(new { message = "Odaya katılındı", status = "true" });
    }

    [HttpGet("rooms")]
    public async Task<IActionResult> GetJoinedRooms()
    {
        var rooms = await _chatService.GetJoinedRoomsAsync();
        return Ok(rooms);
    }
    
}