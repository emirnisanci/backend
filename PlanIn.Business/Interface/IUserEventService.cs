using PlanIn.Entities.DTOs.UserEvent;

namespace PlanIn.Business.Interface;

public interface IUserEventService
{
    Task<UserEventHistoryDto> GetUserEventHistoryAsync();
}