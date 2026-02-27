using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlanIn.Business.Interface;
using PlanIn.Business.Service;
using PlanIn.Core.Helpers;
using PlanIn.Entities.DTOs;
using PlanIn.Entities.DTOs.Events;
using PlanIn.Entities.Enums;

namespace PlanIn.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,User")]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _eventService;
        private readonly INotificationService _notificationService;
        private readonly RedisCacheService _cacheService;
        private readonly IParticipantReviewService _participantReviewService;

        public EventsController(IEventService eventService, INotificationService notificationService,
            RedisCacheService cacheService, IParticipantReviewService participantReviewService)
        {
            _eventService = eventService;
            _notificationService = notificationService;
            _cacheService = cacheService;
            _participantReviewService = participantReviewService;
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetEvents([FromQuery] double? lat, [FromQuery] double? lon,
            [FromQuery] int? cityId, [FromQuery] int? countryId, [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate, [FromQuery] string? searchKey,[FromQuery] int? categoryId, [FromQuery] int pageNumber = 1,
            [FromQuery] int? pageSize = null)
        {
            int uid = JwtHelper.GetUserId();
            int? currentUserId = uid == 0 ? null : uid;
            var events =
                await _eventService.GetEventsByLocationAndDateAsync(lat, lon, cityId, countryId, startDate, endDate,
                    searchKey, categoryId, pageNumber, pageSize, currentUserId);
            return Ok(events);
        }

        // Create
        [HttpPost("create")]
        public async Task<IActionResult> CreateWithPhotos([FromForm] IFormFileCollection files,
            [FromForm] CreateEventRequest req)
        {
            try
            {
                // Model validation kontrolü
                if (!ModelState.IsValid)
                {
                    var errors = ModelState
                        .Where(x => x.Value.Errors.Any())
                        .Select(x => new
                        {
                            field = x.Key,
                            errors = x.Value.Errors.Select(e => e.ErrorMessage).ToList()
                        })
                        .ToList();

                    var firstError = errors.FirstOrDefault()?.errors.FirstOrDefault() ?? "Geçersiz veri girişi.";
                    
                    return BadRequest(new
                    {
                        success = false,
                        message = firstError,
                        validationErrors = errors
                    });
                }

                // Online event ise platform kontrolü
                if (req.IsOnline && (!req.PlatformId.HasValue || req.PlatformId <= 0))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Online etkinlik için platform seçimi zorunludur.",
                        field = "PlatformId"
                    });
                }

                // Fiziksel event ise konum kontrolü
                if (!req.IsOnline && (req.Latitude == 0 && req.Longitude == 0))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Fiziksel etkinlik için konum bilgisi zorunludur.",
                        field = "Location"
                    });
                }

                // Tarih kontrolü
                if (req.EndDate < req.StartDate)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Bitiş tarihi, başlangıç tarihinden önce olamaz.",
                        field = "EndDate"
                    });
                }

                await _eventService.CreateEventAsync(req, files);
                
                return Ok(new
                {
                    success = true,
                    message = "Etkinlik başarıyla oluşturuldu."
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Etkinlik oluşturulurken bir hata oluştu. Lütfen tekrar deneyin."
                });
            }
        }

        // Update
        [HttpPut("update")]
        public async Task<IActionResult> UpdateWithPhotos([FromForm] IFormFileCollection? files,
            [FromForm] UpdateEventRequest req)
        {
            try
            {
                // Model validation kontrolü
                if (!ModelState.IsValid)
                {
                    var errors = ModelState
                        .Where(x => x.Value.Errors.Any())
                        .Select(x => new
                        {
                            field = x.Key,
                            errors = x.Value.Errors.Select(e => e.ErrorMessage).ToList()
                        })
                        .ToList();

                    var firstError = errors.FirstOrDefault()?.errors.FirstOrDefault() ?? "Geçersiz veri girişi.";
                    
                    return BadRequest(new
                    {
                        success = false,
                        message = firstError,
                        validationErrors = errors
                    });
                }

                await _eventService.UpdateEventAsync(req, files);
                
                return Ok(new
                {
                    success = true,
                    message = "Etkinlik başarıyla güncellendi."
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Etkinlik güncellenirken bir hata oluştu. Lütfen tekrar deneyin."
                });
            }
        }

        // Delete
        [HttpDelete("delete")]
        public async Task<IActionResult> Delete([FromBody] DeleteEventRequest req)
        {
            await _eventService.DeleteEventAsync(req.Id);
            return Ok(new { message = "Etkinlik başarıyla silindi." });
        }

        [HttpPost("{eventId}/join")]
        public async Task<IActionResult> JoinEvent(int eventId)
        {
            var result = await _eventService.AddParticipant(eventId);

            return result switch
            {
                JoinResult.AutoApproved => Ok(new { status = true, message = "Etkinliğe katıldınız." }),
                JoinResult.PendingApproval => Ok(new { status = true, message = "Katılım isteğiniz iletildi, onay bekliyor." }),
                JoinResult.AlreadyJoined => BadRequest(new { status = false, message = "Zaten katıldınız." }),
                JoinResult.NotFound => NotFound(new { status = false, message = "Etkinlik bulunamadı." }),
                JoinResult.Unauthorized => Unauthorized(new { status = false, message = "Giriş yapmanız gerekiyor." }),
                _ => StatusCode(500, new { status = false, message = "Bir hata oluştu." })
            };
        }

        // Katılımcı onaylama (tek değil, toplu)
        [HttpPost("{eventId}/approve")]
        public async Task<IActionResult> Approve(int eventId, [FromBody] List<int> userIds)
        {
            await _eventService.ApproveParticipants(eventId, userIds);
            return Ok(new { message = "Katılımcılar onaylandı." });
        }

        // Kullanıcının takip ettiği etkinlikler
        [HttpGet("followed")]
        public async Task<IActionResult> GetFollowedEvents()
        {
            var events = await _eventService.GetFollowedEventsAsync();
            return Ok(events);
        }

        // Etkinlikten çıkma
        [HttpPost("{eventId}/leave")]
        public async Task<IActionResult> LeaveEvent(int eventId)
        {
            await _eventService.LeaveEventAsync(eventId);
            return Ok(new { message = "Etkinlikten çıkıldı." });
        }
        
        [HttpGet("{eventId}/pending-participants")]
        public async Task<IActionResult> GetPendingParticipants(int eventId)
        {
            var pending = await _eventService.GetPendingParticipants(eventId);
            return Ok(pending);
        }

        // Yorumları listeleme
        [HttpGet("{eventId}/reviews")]
        public async Task<IActionResult> GetReviews(int eventId)
        {
            var reviews = await _eventService.GetReviewsAsync(eventId);
            return Ok(reviews);
        }

        // Ortalama puan
        [HttpGet("{eventId}/average-rating")]
        public async Task<IActionResult> GetAverageRating(int eventId)
        {
            var avg = await _eventService.GetAverageRatingAsync(eventId);
            return Ok(new { averageRating = avg });
        }

        [HttpPost("{eventId}/review")]
        public async Task<IActionResult> AddReview(int eventId, [FromBody] CreateReviewRequest req)
        {
            if (eventId != req.EventId) 
                return BadRequest(new { success = false, message = "EventId eşleşmiyor." });

            var (success, message) = await _eventService.AddReviewAsync(req);
            
            if (!success)
                return BadRequest(new { success = false, message });
            
            return Ok(new { success = true, message });
        }

        [HttpPut("{eventId}/review")]
        public async Task<IActionResult> UpdateReview(int eventId, [FromBody] CreateReviewRequest req)
        {
            if (eventId != req.EventId)
                return BadRequest(new { success = false, message = "EventId eşleşmiyor." });

            var (success, message) = await _eventService.UpdateReviewAsync(req);

            if (!success)
                return BadRequest(new { success = false, message });

            return Ok(new { success = true, message });
        }

        [HttpGet("{eventId}/detail")]
        public async Task<IActionResult> GetEventDetail(int eventId)
        {
            var eventDetail = await _eventService.GetEventDetailAsync(eventId);
            return Ok(eventDetail);
        }

        /// <summary>Etkinlik bittikten sonra değerlendirilebilecek katılımcı listesi (kendisi hariç).</summary>
        [HttpGet("{eventId}/participant-reviews/reviewable")]
        public async Task<IActionResult> GetReviewableParticipants(int eventId)
        {
            var list = await _participantReviewService.GetReviewableParticipantsAsync(eventId);
            return Ok(list);
        }

        /// <summary>Bir katılımcıyı değerlendir veya güncelle (etkinlik bitmiş olmalı).</summary>
        [HttpPost("{eventId}/participant-reviews")]
        public async Task<IActionResult> AddOrUpdateParticipantReview(int eventId, [FromBody] CreateParticipantReviewRequest req)
        {
            if (eventId != req.EventId)
                return BadRequest(new { success = false, message = "EventId eşleşmiyor." });
            var (success, message) = await _participantReviewService.AddOrUpdateReviewAsync(req);
            if (!success)
                return BadRequest(new { success = false, message });
            return Ok(new { success = true, message });
        }
    }
}