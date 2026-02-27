using Microsoft.AspNetCore.Http;
using PlanIn.Entities.DTOs;
using PlanIn.Entities.DTOs.Events;
using PlanIn.Entities.Entity;
using PlanIn.Entities.Enums;

namespace PlanIn.Business.Interface
{
    public interface IEventService
    {
        Task<PagedResult<EventDto>> GetEventsByLocationAndDateAsync(
            double? lat,
            double? lon,
            int? cityId,
            int? countryId,
            DateTime? startDate,
            DateTime? endDate,
            string? searchKey,
            int? categoryId,
            int pageNumber = 1,
            int? pageSize = null,
            int? currentUserId = null);
        Task<EventDto> GetEventByIdAsync(int id);

        Task CreateEventAsync(CreateEventRequest newEvent, IFormFileCollection files);
        Task UpdateEventAsync(UpdateEventRequest updatedEvent, IFormFileCollection? files);
        Task DeleteEventAsync(int id);

        Task<JoinResult> AddParticipant(int eventId);
        Task ApproveParticipants(int eventId, List<int> userIds); // yeni çoklu method

        Task<List<ParticipantDto>> GetPendingParticipants(int eventId);

        Task<IEnumerable<EventDto>> GetFollowedEventsAsync(); // takip edilen etkinlikler
        Task LeaveEventAsync(int eventId); // etkinlikten çıkış
        
        Task<(bool success, string message)> AddReviewAsync(CreateReviewRequest review);
        Task<(bool success, string message)> UpdateReviewAsync(CreateReviewRequest review);
        Task<IEnumerable<ReviewDto>> GetReviewsAsync(int eventId);
        Task<double> GetAverageRatingAsync(int eventId);
        
        Task<EventDetailDto> GetEventDetailAsync(int id);
        
    }

}