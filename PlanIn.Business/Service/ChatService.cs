using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PlanIn.API.Hubs;
using PlanIn.Business.Interface;
using PlanIn.Core.Exceptions;
using PlanIn.Core.Helpers;
using PlanIn.Core.Hubs;
using PlanIn.DataAccess.EF.Contexts;
using PlanIn.Entities.DTOs.Chat;
using PlanIn.Entities.Entity;

namespace PlanIn.Business.Service
{
    public class ChatService : IChatService, IChatClient
    {
        private readonly BaseContext _context;
        private readonly IHubContext<ChatHub> _hubContext;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly IBannedWordService _bannedWordService; // 👈 Yeni
        private readonly ILogger<ChatService> _logger;

        public ChatService(
            BaseContext context, 
            IHubContext<ChatHub> hubContext, 
            IServiceScopeFactory serviceScopeFactory,
            IBannedWordService bannedWordService, // 👈 Yeni
            ILogger<ChatService> logger)
        {
            _context = context;
            _hubContext = hubContext;
            _serviceScopeFactory = serviceScopeFactory;
            _bannedWordService = bannedWordService;
            _logger = logger;
        }

        public async Task<(bool success, string message)> SendMessageAsync(int roomId, int senderId, string messageContent)
        {
            // 🚫 Banned Word Check
            if (await _bannedWordService.ContainsBannedWordAsync(messageContent))
            {
                _logger.LogWarning("Banned word detected in message from SenderId: {SenderId}", senderId);
                return (false, "Mesajınız uygunsuz kelime içerdiği için gönderilemedi. Lütfen mesajınızı düzenleyip tekrar deneyin.");
            }

            // 🔹 Get chat room
            var chatroom = await _context.ChatRooms
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.EventId == roomId);

            if (chatroom == null)
            {
                _logger.LogWarning("Chat room not found for EventId: {EventId}", roomId);
                return (false, "Chat odası bulunamadı.");
            }

            // 🔹 Get sender info with AsNoTracking
            var sender = await _context.Users
                .AsNoTracking()
                .Where(u => u.Id == senderId)
                .Select(u => new ChatSenderDto
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    ProfileImageUrl = u.ProfileImageUrl,
                    IsCommunity = u.IsCommunity,
                    CommunityName = u.CommunityName,
                    IsAdmin = u.IsAdmin
                })
                .FirstOrDefaultAsync();

            if (sender == null)
            {
                _logger.LogWarning("Sender not found. SenderId: {SenderId}", senderId);
                return (false, "Kullanıcı bulunamadı.");
            }

            // Save message to database
            var chatMsg = new ChatMessage
            {
                ChatRoomId = chatroom.Id,
                SenderId = senderId,
                Message = messageContent,
                SentAt = DateTime.UtcNow
            };

            await _context.ChatMessages.AddAsync(chatMsg);
            await _context.SaveChangesAsync();

            // Fetch all necessary data BEFORE starting background task to avoid DbContext disposal issues
            _logger.LogInformation("🔔 [CHAT] Starting notification for EventId: {EventId}, SenderId: {SenderId}", roomId, senderId);
            
            var roomMembers = await _context.ChatRoomMembers
                .AsNoTracking()
                .Where(m => m.ChatRoomId == chatroom.Id && m.UserId != senderId)
                .Select(m => m.UserId)
                .Distinct()
                .ToListAsync();

            _logger.LogInformation("🔔 [CHAT] Found {Count} room members for ChatRoomId: {ChatRoomId}", roomMembers.Count, chatroom.Id);
            
            var eventTitle = await _context.Events
                .AsNoTracking()
                .Where(e => e.Id == roomId)
                .Select(e => e.Title)
                .FirstOrDefaultAsync();

            _logger.LogInformation("🔔 [CHAT] Event title: '{EventTitle}'", eventTitle ?? "NULL");

            var senderName = sender.IsCommunity ? sender.CommunityName : sender.FullName;
            var messageText = messageContent; // Capture for background task

            // Now send notifications in background with new DbContext scope
            _ = Task.Run(async () =>
            {
                try
                {
                    // Create a new scope to get a fresh DbContext for background task
                    using (var scope = _serviceScopeFactory.CreateScope())
                    {
                        var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();
                        
                        foreach (var userId in roomMembers)
                        {
                            try
                            {
                                _logger.LogInformation("🔔 [CHAT] Sending push notification to UserId: {UserId}, Sender: {SenderName}", userId, senderName);
                                
                                // ✅ Chat mesajları için sadece push notification gönder, database'e kayıt atma
                                await notificationService.SendPushNotificationOnlyAsync(
                                    userId,
                                    $"Yeni mesaj: {eventTitle}",
                                    $"{senderName}: {messageText}",
                                    new { eventId = roomId, chatRoomId = chatroom.Id }
                                );
                                
                                _logger.LogInformation("✅ [CHAT] Push notification sent to UserId: {UserId}", userId);
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "❌ [CHAT] Push notification failed for UserId: {UserId}, EventId: {EventId}", userId, roomId);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Notification task failed for EventId: {EventId}", roomId);
                }
            });

            // Send SignalR message to group
            await _hubContext.Clients
                .Group($"Room-{roomId}")
                .SendAsync("ReceiveMessage", senderId, sender.FullName, sender.ProfileImageUrl, messageContent, DateTime.UtcNow);
            
            return (true, "Mesaj başarıyla gönderildi.");
        }

        public async Task<List<ChatMessageDto>> GetMessagesAsync(int roomId)
        {
            try
            {
                var chatroom = await _context.ChatRooms
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.EventId == roomId);
                    
                if (chatroom is null)
                    return new List<ChatMessageDto>();
                
                return await _context.ChatMessages
                    .AsNoTracking()
                    .Where(m => m.ChatRoomId == chatroom.Id)
                    .OrderBy(m => m.SentAt)
                    .Select(m => new ChatMessageDto
                    {
                        Id = m.Id,
                        ChatRoomId = m.ChatRoomId,
                        SenderId = m.SenderId,
                        Message = m.Message,
                        SentAt = m.SentAt,
                        Sender = new ChatSenderDto
                        {
                            Id = m.Sender.Id,
                            FullName = m.Sender.FullName,
                            ProfileImageUrl = m.Sender.ProfileImageUrl,
                            IsCommunity = m.Sender.IsCommunity,
                            CommunityName = m.Sender.CommunityName,
                            IsAdmin = m.Sender.IsAdmin
                        }
                    })
                    .ToListAsync();
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Mesajları getirirken hata oluştu. RoomId: {RoomId}", roomId);
                throw;
            }
        }

        public async Task<bool> RoomJoin(int eventId) // Parametre ismini karışıklık olmasın diye eventId olarak düşünebiliriz ama Controller'dan roomId geliyor, mantık aşağıda:
        {
            try
            {
                int userId = JwtHelper.GetUserId();
                if (userId == 0)
                    throw new UnauthorizedAccessException("Kullanıcı kimliği doğrulanamadı.");

                // 1. ADIM: Gelen ID (EventId) ile ChatRoom'u bul.
                // Çünkü Controller'da "room/{roomId}/join" denilse de diğer metodlarda buraya EventId gönderildiği görülüyor.
                var chatRoom = await _context.ChatRooms.FirstOrDefaultAsync(x => x.EventId == eventId);

                if (chatRoom == null)
                {
                    // Eğer bu etkinlik için henüz bir chat odası yoksa (belki otomatik oluşmadı), burada oluşturabiliriz veya hata dönebiliriz.
                    // Genelde etkinlik oluşurken oda da oluşmalı.
                    return false; 
                }

                // 2. ADIM: Kullanıcı zaten odaya ekli mi kontrol et?
                var alreadyJoined = await _context.ChatRoomMembers
                    .AnyAsync(x => x.ChatRoomId == chatRoom.Id && x.UserId == userId);

                if (alreadyJoined)
                {
                    // Zaten ekliyse hata verme, işlem başarılı kabul et.
                    return true;
                }

                // 3. ADIM: ChatRoomMembers tablosuna, bulduğumuz ChatRoom.Id ile ekle.
                var chatMember = new ChatRoomMember
                {
                    ChatRoomId = chatRoom.Id, // DİKKAT: Parametre olarak gelen eventId değil, tablodan çektiğimiz Id
                    UserId = userId,
                    JoinedAt = DateTime.UtcNow
                };

                await _context.ChatRoomMembers.AddAsync(chatMember);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {
                // Loglama yapabilirsiniz
                return false;
            }
        }

        public async Task<List<ChatRoomNameDto>> GetJoinedRoomsAsync()
        {
            var userId = JwtHelper.GetUserId();

            if (userId == 0)
                return new List<ChatRoomNameDto>();

            var rooms = await _context.ChatRoomMembers
                .AsNoTracking()
                .Where(m => m.UserId == userId)
                .Select(m => new ChatRoomNameDto
                {
                    ChatRoomId = m.ChatRoomId,
                    RoomName = m.ChatRoom.Event.Title,
                    EventId = m.ChatRoom.EventId,
                    EventEndDate = m.ChatRoom.Event.EndDate,
                })
                .Distinct()
                .ToListAsync();

            return rooms;
        }
    }
}