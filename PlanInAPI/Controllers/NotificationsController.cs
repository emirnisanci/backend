using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlanIn.Business.Interface;
using PlanIn.Core.Helpers;
using PlanIn.DataAccess.EF.Contexts;
using PlanIn.Entities.DTOs;
using PlanIn.Entities.Entity;
using System;

namespace PlanIn.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,User")]
    public class NotificationsController : ControllerBase
    {
        private readonly BaseContext _context;
        private readonly IExpoPushNotificationService _expoPushService;
        private readonly INotificationService _notificationService;
        
        public NotificationsController(
            BaseContext context, 
            IExpoPushNotificationService expoPushService,
            INotificationService notificationService)
        {
            _context = context;
            _expoPushService = expoPushService;
            _notificationService = notificationService;
        }

        /// <summary>
        /// ✅ Kullanıcı sadece kendi bildirimlerini görebilir
        /// Token'dan userId alınır, URL'den değil
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetNotifications()
        {
            int userId = JwtHelper.GetUserId();
            var notifications = await _notificationService.GetUserNotificationsAsync(userId);
            var unreadCount = await _notificationService.GetUnreadCountAsync(userId);
            
            return Ok(new 
            { 
                notifications, 
                unreadCount 
            });
        }

        /// <summary>
        /// ✅ Okunmamış bildirim sayısını getir (Badge için)
        /// </summary>
        [HttpGet("unread-count")]
        public async Task<IActionResult> GetUnreadCount()
        {
            int userId = JwtHelper.GetUserId();
            var unreadCount = await _notificationService.GetUnreadCountAsync(userId);
            return Ok(new { unreadCount });
        }

        /// <summary>
        /// ✅ Bildirimi okundu olarak işaretle
        /// Sadece kendi bildirimini işaretleyebilir
        /// </summary>
        [HttpPut("{notificationId}/read")]
        public async Task<IActionResult> MarkAsRead(int notificationId)
        {
            try
            {
                int userId = JwtHelper.GetUserId();
                await _notificationService.MarkNotificationAsReadAsync(notificationId, userId);
                return Ok(new { success = true, message = "Bildirim okundu olarak işaretlendi." });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Bir hata oluştu." });
            }
        }

        [HttpPost("register-token")]
        public async Task<IActionResult> RegisterExpoPushToken([FromBody] RegisterTokenRequest request)
        {
            if (string.IsNullOrEmpty(request.ExpoPushToken))
            {
                return BadRequest(new { message = "Expo push token is required" });
            }

            // JWT token'dan userId al
            int userId = JwtHelper.GetUserId();
            
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            user.ExpoPushToken = request.ExpoPushToken;
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpPost("send-test-push")]
        public async Task<IActionResult> SendTestPushNotification([FromBody] TestPushRequest request)
        {
            var user = await _context.Users
                .AsNoTracking()
                .Select(u => new { u.Id, u.ExpoPushToken })
                .FirstOrDefaultAsync(u => u.Id == request.UserId);

            if (user == null)
            {
                return NotFound(new { message = "User not found." });
            }

            if (string.IsNullOrEmpty(user.ExpoPushToken))
            {
                return BadRequest(new
                {
                    message = "Failed to send push notification",
                    reason = "User has no push token registered. The user must open the PlanIn app and allow notifications so the token is saved."
                });
            }

            var success = await _expoPushService.SendPushNotificationToUserAsync(
                request.UserId,
                request.Title ?? "Test",
                request.Body ?? "Test notification",
                request.Data);

            if (success)
            {
                return Ok(new { message = "Push notification sent successfully" });
            }

            return BadRequest(new
            {
                message = "Failed to send push notification",
                reason = "Expo API error or invalid/expired token. Check server logs for details."
            });
        }
    }

    public class RegisterTokenRequest
    {
        public string ExpoPushToken { get; set; } = string.Empty;
    }

    public class TestPushRequest
    {
        public int UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public object? Data { get; set; }
    }
}
