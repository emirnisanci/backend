using PlanIn.Entities.Entity;

namespace PlanIn.Entities.DTOs.UserEvent;

public class UserEventHistoryDto
{
    public int UserId { get; set; }
    public List<Event> Joined { get; set; } = new();
    // public List<Event> Created { get; set; } = new(); // ileriye dönük
}