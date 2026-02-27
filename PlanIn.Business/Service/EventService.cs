using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PlanIn.Business.Interface;
using PlanIn.Core.Exceptions;
using PlanIn.Core.Helpers;
using PlanIn.DataAccess.EF.Contexts;
using PlanIn.Entities.DTOs;
using PlanIn.Entities.DTOs.Events;
using PlanIn.Entities.Entity;
using PlanIn.Entities.Enums;

namespace PlanIn.Business.Service
{
    public class EventService : IEventService
    {
        private readonly BaseContext _context;
        private readonly IS3Service _s3Service;
        private readonly INotificationService _notificationService;
        private readonly IBannedWordService _bannedWordService; // 👈 Yeni
        private readonly ILogger<EventService> _logger;

        public EventService(
            BaseContext context,
            IS3Service s3Service,
            INotificationService notificationService,
            IBannedWordService bannedWordService, // 👈 Yeni
            ILogger<EventService> logger)
        {
            _context = context;
            _s3Service = s3Service;
            _notificationService = notificationService;
            _bannedWordService = bannedWordService;
            _logger = logger;
        }

        public async Task<PagedResult<EventDto>> GetEventsByLocationAndDateAsync(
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
            int? currentUserId = null)
        {
            pageNumber = pageNumber <= 0 ? 1 : pageNumber;
            var now = DateTime.Now;
            var today = now.Date;
            // Bitiş anı (tarih + saat) geçmişte olan etkinlikleri gösterme
            var nowTimeOfDay = now.TimeOfDay;

            var query = _context.Events
                .Where(e => e.Deleted_at == null) // Silinen (admin) etkinlikler mobilde gözükmesin
                .AsNoTracking()  // 🔹 Read-only query optimization
                .Include(e => e.Category)
                .Include(e => e.Theme)
                .Include(e => e.Platform)
                .Include(e => e.Participants).ThenInclude(p => p.User)
                .Include(e => e.Participants).ThenInclude(p => p.User)
                .Include(e => e.EventReviews)
                .Include(e => e.Platform) // 👈 Platform bilgisini dahil et
                .AsQueryable();

            // Engellediğim + beni engelleyen kullanıcıların etkinliklerini gösterme (Guideline 1.2 / 5.1.2)
            if (currentUserId.HasValue && currentUserId.Value > 0)
            {
                var blockedByMeIds = await _context.UserBlocks
                    .Where(ub => ub.BlockerId == currentUserId.Value)
                    .Select(ub => ub.BlockedId)
                    .ToListAsync();
                var blockedMeIds = await _context.UserBlocks
                    .Where(ub => ub.BlockedId == currentUserId.Value)
                    .Select(ub => ub.BlockerId)
                    .ToListAsync();
                var excludedCreatorIds = blockedByMeIds.Union(blockedMeIds).ToList();
                if (excludedCreatorIds.Count > 0)
                    query = query.Where(e => e.Created_user == null || !excludedCreatorIds.Contains(e.Created_user.Value));
            }

            // Lokasyon filtreleri
            if (lat.HasValue && lon.HasValue)
            {
                double latitude = lat.Value;
                double longitude = lon.Value;

                var physicalEvents = query.Where(e => e.Latitude.HasValue && e.Longitude.HasValue && !e.IsOnline)
                    .Where(e =>
                        6371 * Math.Acos(
                            Math.Min(1,
                                Math.Cos(Math.PI * latitude / 180.0) *
                                Math.Cos(Math.PI * e.Latitude.Value / 180.0) *
                                Math.Cos(Math.PI * e.Longitude.Value / 180.0 - Math.PI * longitude / 180.0) +
                                Math.Sin(Math.PI * latitude / 180.0) *
                                Math.Sin(Math.PI * e.Latitude.Value / 180.0))
                        ) < 50
                    );

                var onlineEvents = query.Where(e => e.IsOnline && e.StartDate >= today
                    && (e.EndDate.Date > today || (e.EndDate.Date == today && e.EndTime > nowTimeOfDay)));
                query = physicalEvents.Union(onlineEvents);
            }
            else if (cityId.HasValue)
            {
                // ✅ Online eventleri her zaman dahil et, fiziksel eventler sadece belirtilen şehirden
                query = query.Where(e => e.IsOnline || e.LocationCity == cityId.Value);
                if (countryId.HasValue)
                    query = query.Where(e => e.IsOnline || e.LocationCountry == countryId.Value);
            }

            // Tarih & arama & kategori filtreleri (bitiş anı geçmişte olanları gösterme)
            query = query.Where(e => e.StartDate >= today
                && (e.EndDate.Date > today || (e.EndDate.Date == today && e.EndTime > nowTimeOfDay)));

            if (startDate.HasValue)
                query = query.Where(e => e.StartDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(e => e.EndDate <= endDate.Value);

            if (!string.IsNullOrEmpty(searchKey))
                query = query.Where(e => e.Title.Contains(searchKey) || e.Description.Contains(searchKey));

            if (categoryId.HasValue)
                query = query.Where(e => e.CategoryId == categoryId.Value);

            var totalCount = await query.CountAsync();

            // Ortak projection
            var projectedQuery = query
                .OrderBy(e => e.StartDate)
                .ThenBy(e => e.StartTime)
                .Select(e => new EventDto
                {
                    Id = e.Id,
                    Title = e.Title,
                    Description = e.Description,
                    LocationCity = e.LocationCity,
                    LocationCountry = e.LocationCountry,
                    StartDate = e.StartDate,
                    EndDate = e.EndDate,
                    StartTime = e.StartTime.ToString(@"hh\:mm"),
                    EndTime = e.EndTime.ToString(@"hh\:mm"),
                    Photos = e.Photos.Select(p => p.Url).ToList(),
                    CategoryName = e.Category.Name,
                    CategoryId = e.CategoryId,
                    ThemeId = e.ThemeId,
                    ThemeName = e.Theme.Name,
                    Latitude = e.Latitude,
                    RequiresApproval = e.RequiresApproval,
                    Longitude = e.Longitude,
                    IsOnline = e.IsOnline,
                    ParticipantLimit = e.ParticipantLimit,
                    ParticipantsCount = e.Participants.Count(p => p.IsApproved),
                    AverageRating = e.EventReviews
                        .Select(r => (double?)r.Rating)
                        .Average() ?? 0,
                    TopParticipants = e.Participants
                        .Where(p => p.IsApproved)
                        .OrderByDescending(p => p.Id)
                        .Take(3)
                        .Select(p => new ParticipantDto
                        {
                            UserId = p.UserId,
                            FullName = p.User.FullName ?? p.User.CommunityName,
                            ProfileImageUrl = p.User.ProfileImageUrl
                        })
                        .ToList()
                        .ToList(),
                    PlatformId = e.PlatformId,
                    PlatformName = e.Platform != null ? e.Platform.Name : null,
                    PlatformIconUrl = e.Platform != null ? e.Platform.IconUrl : null,
                    PlatformUrl = e.PlatformUrl
                });

            List<EventDto> items;
            int effectivePageSize;

            // pageSize > 0 ise sayfalama, yoksa tüm liste
            if (pageSize.HasValue && pageSize.Value > 0)
            {
                var skip = (pageNumber - 1) * pageSize.Value;

                items = await projectedQuery
                    .Skip(skip)
                    .Take(pageSize.Value)
                    .ToListAsync();

                effectivePageSize = pageSize.Value;
            }
            else
            {
                // Tüm kayıtlar
                items = await projectedQuery.ToListAsync();
                effectivePageSize = totalCount;
                pageNumber = 1; // mantıken tek "sayfa"
            }

            return new PagedResult<EventDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = effectivePageSize
            };
        }


        public async Task<EventDto> GetEventByIdAsync(int id)
        {
            var e = await _context.Events
                .Include(x => x.Participants)
                .Include(x => x.Theme)
                .Include(x => x.Category)
                .Include(x => x.Platform)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (e == null) return null;

            int currentUserId = JwtHelper.GetUserId();
            if (currentUserId > 0 && e.Created_user.HasValue)
            {
                bool creatorBlockedMe = await _context.UserBlocks
                    .AnyAsync(ub => ub.BlockerId == e.Created_user.Value && ub.BlockedId == currentUserId);
                if (creatorBlockedMe)
                    return null;
            }

            return new EventDto
            {
                Id = e.Id,
                Title = e.Title,
                Description = e.Description,
                CategoryId = e.CategoryId,
                CategoryName = e.Category.Name,
                ThemeId = e.ThemeId,
                ThemeName = e.Theme.Name,
                IsOnline = e.IsOnline,
                PlatformId = e.PlatformId,
                PlatformName = e.Platform?.Name,
                PlatformIconUrl = e.Platform?.IconUrl,
                PlatformUrl = e.PlatformUrl,
                LocationCity = e.LocationCity,
                LocationCountry = e.LocationCountry,
                LocationAddress = e.LocationAddress,
                LocationAddressDirections = e.LocationAddressDirections,
                Latitude = e.Latitude,
                Longitude = e.Longitude,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                StartTime = e.StartTime.ToString(@"hh\:mm"),
                EndTime = e.EndTime.ToString(@"hh\:mm"),
                HasLimit = e.HasLimit,
                ParticipantLimit = e.ParticipantLimit,
                RequiresApproval = e.RequiresApproval,
                ExpenseType = e.ExpenseType,
                CancellationType = e.CancellationType,
                Rules = e.Rules.Select(r => r.RuleText).ToList(),
                Photos = e.Photos.Select(p => p.Url).ToList(),
                AverageRating = e.EventReviews
                    .Select(r => (double?)r.Rating)
                    .Average() ?? 0, // 👈 review yoksa 0
            };
        }

        public async Task CreateEventAsync(CreateEventRequest req, IFormFileCollection files)
        {
            // Yasaklı kelime kontrolü: etkinlik adı ve açıklaması
            if (!string.IsNullOrWhiteSpace(req.Title) && await _bannedWordService.ContainsBannedWordAsync(req.Title))
                throw new InvalidOperationException("Etkinlik adı uygunsuz kelime içeriyor. Lütfen düzenleyin.");
            if (!string.IsNullOrWhiteSpace(req.Description) && await _bannedWordService.ContainsBannedWordAsync(req.Description))
                throw new InvalidOperationException("Etkinlik açıklaması uygunsuz kelime içeriyor. Lütfen düzenleyin.");

            var uploadedUrls = new List<string>();
            foreach (var file in files)
            {
                var url = await _s3Service.UploadFileAsync(file);
                uploadedUrls.Add(url);
            }

            var newEvent = new Event
            {
                Title = req.Title,
                Description = req.Description,
                CategoryId = req.CategoryId,
                ThemeId = req.ThemeId,
                IsOnline = req.IsOnline,
                PlatformId = req.PlatformId,
                PlatformUrl = req.PlatformUrl,
                LocationCity = req.LocationCity,
                LocationCountry = req.LocationCountry,
                LocationAddress = req.LocationAddress,
                LocationAddressDirections = req.LocationAddressDirections,
                Latitude = req.Latitude,
                Longitude = req.Longitude,
                StartDate = req.StartDate,
                EndDate = req.EndDate,
                StartTime = TimeSpan.ParseExact(req.StartTime, @"hh\:mm", CultureInfo.InvariantCulture),
                EndTime = TimeSpan.ParseExact(req.EndTime, @"hh\:mm", CultureInfo.InvariantCulture),
                HasLimit = req.HasLimit,
                ParticipantLimit = req.ParticipantLimit,
                RequiresApproval = req.RequiresApproval,

                // Yeni Alanlar
                EventType = req.EventType,
                TicketPrice = req.TicketPrice,
                ExpenseType = req.ExpenseType,
                AverageCost = req.AverageCost,
                CancellationType = req.CancellationType,

                Rules = req.Rules?.Select(r => new EventRule { RuleText = r }).ToList(),
                Photos = uploadedUrls.Select(url => new EventPhoto { Url = url }).ToList(),
                Created_at = DateTime.Now,
                Created_user = JwtHelper.GetUserId()
            };


            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();

            var room = new ChatRoom { EventId = newEvent.Id, Messages = new List<ChatMessage>() };
            await _context.ChatRooms.AddAsync(room);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateEventAsync(UpdateEventRequest req, IFormFileCollection? files)
        {
            var e = await _context.Events
                .Include(x => x.Photos)
                .Include(x => x.Rules)
                .FirstOrDefaultAsync(x => x.Id == req.Id);

            if (e == null) return;

            // Yasaklı kelime kontrolü: güncellenen etkinlik adı ve açıklaması
            if (req.Title != null && await _bannedWordService.ContainsBannedWordAsync(req.Title))
                throw new InvalidOperationException("Etkinlik adı uygunsuz kelime içeriyor. Lütfen düzenleyin.");
            if (req.Description != null && await _bannedWordService.ContainsBannedWordAsync(req.Description))
                throw new InvalidOperationException("Etkinlik açıklaması uygunsuz kelime içeriyor. Lütfen düzenleyin.");

            // Sadece gönderilen alanları güncelle
            if (req.Title != null) e.Title = req.Title;
            if (req.Description != null) e.Description = req.Description;
            if (req.CategoryId.HasValue) e.CategoryId = req.CategoryId.Value;
            if (req.ThemeId.HasValue) e.ThemeId = req.ThemeId.Value;
            if (req.IsOnline.HasValue) e.IsOnline = req.IsOnline.Value;
            if (req.PlatformId.HasValue) e.PlatformId = req.PlatformId.Value;
            if (req.PlatformUrl != null) e.PlatformUrl = req.PlatformUrl;
            if (req.LocationCity != null) e.LocationCity = req.LocationCity;
            if (req.LocationCountry != null) e.LocationCountry = req.LocationCountry;
            if (req.LocationAddress != null) e.LocationAddress = req.LocationAddress;
            if (req.LocationAddressDirections != null) e.LocationAddressDirections = req.LocationAddressDirections;
            if (req.Latitude.HasValue) e.Latitude = req.Latitude.Value;
            if (req.Longitude.HasValue) e.Longitude = req.Longitude.Value;
            if (req.StartDate.HasValue) e.StartDate = req.StartDate.Value;
            if (req.EndDate.HasValue) e.EndDate = req.EndDate.Value;
            if (!string.IsNullOrEmpty(req.StartTime)) e.StartTime = TimeSpan.Parse(req.StartTime);
            if (!string.IsNullOrEmpty(req.EndTime)) e.EndTime = TimeSpan.Parse(req.EndTime);
            if (req.HasLimit.HasValue) e.HasLimit = req.HasLimit.Value;
            if (req.ParticipantLimit.HasValue) e.ParticipantLimit = req.ParticipantLimit.Value;
            if (req.RequiresApproval.HasValue) e.RequiresApproval = req.RequiresApproval.Value;
            if (req.ExpenseType != null) e.ExpenseType = req.ExpenseType;
            if (req.EventType != null) e.EventType = req.EventType;
            if (req.TicketPrice.HasValue) e.TicketPrice = req.TicketPrice;
            if (req.AverageCost.HasValue) e.AverageCost = req.AverageCost;
            if (req.CancellationType != null) e.CancellationType = req.CancellationType;

            // Rules güncelle
            if (req.Rules != null)
                e.Rules = req.Rules.Select(r => new EventRule { RuleText = r }).ToList();

            // Fotoğraflar güncelle
            if (files != null && files.Count > 0)
            {
                var uploadedUrls = new List<string>();
                foreach (var file in files)
                {
                    var url = await _s3Service.UploadFileAsync(file);
                    uploadedUrls.Add(url);
                }

                e.Photos = uploadedUrls.Select(url => new EventPhoto { Url = url }).ToList();
            }

            e.Updated_at = DateTime.Now;
            e.Updated_user = JwtHelper.GetUserId();

            await _context.SaveChangesAsync();
        }

        public async Task DeleteEventAsync(int id)
        {
            var e = await _context.Events.FindAsync(id);
            if (e != null)
            {
                e.Deleted_at = DateTime.Now;
                e.Deleted_user = JwtHelper.GetUserId();
                _context.Events.Update(e);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<JoinResult> AddParticipant(int eventId)
        {
            int userId = JwtHelper.GetUserId();
            if (userId == 0)
                return JoinResult.Unauthorized;

            var evnt = await _context.Events
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == eventId);

            if (evnt == null || evnt.Deleted_at != null)
                return JoinResult.NotFound;

            bool exists = await _context.Participants
                .AnyAsync(p => p.EventId == eventId && p.UserId == userId);

            if (exists)
                return JoinResult.AlreadyJoined;

            bool autoApprove = !evnt.RequiresApproval;

            await _context.Participants.AddAsync(new EventParticipant
            {
                EventId = eventId,
                UserId = userId,
                IsApproved = autoApprove,
                Created_at = DateTime.Now
            });

            await _context.SaveChangesAsync();

            // Eğer onay gerekiyorsa, etkinlik sahibine bildirim gönder
            if (!autoApprove && evnt.Created_user > 0)
            {
                var user = await _context.Users
                    .Where(u => u.Id == userId)
                    .Select(u => new { u.FullName, u.CommunityName })
                    .FirstOrDefaultAsync();

                var userName = user?.FullName ?? user?.CommunityName ?? "Bir kullanıcı";

                try
                {
                    await _notificationService.NotifyUserWithPushAsync(
                        evnt.Created_user.Value,
                        "Yeni Katılma İsteği",
                        $"{userName}, '{evnt.Title}' etkinliğine katılmak istiyor.",
                        new { eventId = eventId, userId = userId }
                    );
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Etkinlik sahibine bildirim gönderme hatası. EventId: {EventId}, OwnerId: {OwnerId}", 
                        eventId, evnt.Created_user);
                }
            }

            // if (autoApprove)
            //     await AddUserToChatRoomAsync(eventId, userId);

            return autoApprove
                ? JoinResult.AutoApproved
                : JoinResult.PendingApproval;
        }


        public async Task<List<ParticipantDto>> GetPendingParticipants(int eventId)
        {
            return await _context.Participants
                .AsNoTracking()
                .Where(p => p.EventId == eventId && !p.IsApproved)
                .OrderByDescending(p => p.Id) // istersen sırala
                .Select(p => new ParticipantDto
                {
                    UserId = p.UserId,
                    FullName = p.User.FullName ?? p.User.CommunityName,
                    IsApproved = p.IsApproved,
                    ProfileImageUrl = p.User.ProfileImageUrl,
                    FollowersCount = p.User.Followers != null
                        ? p.User.Followers.Count()
                        : 0
                })
                .ToListAsync();
        }

        // Çoklu onay
        public async Task ApproveParticipants(int eventId, List<int> userIds)
        {
            var records = await _context.Participants
                .Where(p => p.EventId == eventId && userIds.Contains(p.UserId))
                .ToListAsync();

            foreach (var record in records)
            {
                record.IsApproved = true;
                record.Created_at = DateTime.Now;
                record.Created_user = JwtHelper.GetUserId();
            }

            await _context.SaveChangesAsync();

            // Onaylanan kullanıcılara bildirim gönder
            var eventTitle = await _context.Events
                .Where(e => e.Id == eventId)
                .Select(e => e.Title)
                .FirstOrDefaultAsync();

            foreach (var userId in userIds)
            {
                try
                {
                    await _notificationService.NotifyUserWithPushAsync(
                        userId,
                        "Katılım Onaylandı! 🎉",
                        $"'{eventTitle}' etkinliğine katılımınız onaylandı.",
                        new { eventId = eventId }
                    );
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Kullanıcıya bildirim gönderme hatası. UserId: {UserId}, EventId: {EventId}", 
                        userId, eventId);
                }
            }

            // // 🔹 ChatRoom erişimi tanımla
            // foreach (var userId in userIds)
            // {
            //     await AddUserToChatRoomAsync(eventId, userId);
            // }
        }

        
        private async Task AddUserToChatRoomAsync(int eventId, int userId)
        {
            var chatRoom = await _context.ChatRooms
                .Include(cr => cr.Members)
                .FirstOrDefaultAsync(cr => cr.EventId == eventId);

            if (chatRoom == null)
            {
                chatRoom = new ChatRoom
                {
                    EventId = eventId,
                    Messages = new List<ChatMessage>(),
                    Members = new List<ChatRoomMember>(),
                    Created_at = DateTime.Now,
                    Created_user = JwtHelper.GetUserId()
                };
                _context.ChatRooms.Add(chatRoom);
                await _context.SaveChangesAsync();
            }

            bool exists = chatRoom.Members.Any(m => m.UserId == userId);
            if (!exists)
            {
                chatRoom.Members.Add(new ChatRoomMember
                {
                    UserId = userId,
                    JoinedAt = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();
            }
        }

        // Takip edilen etkinlikler
        public async Task<IEnumerable<EventDto>> GetFollowedEventsAsync()
        {
            int userId = JwtHelper.GetUserId();
            if (userId == 0)
                throw new UnauthorizedAccessException("Kullanıcı kimliği doğrulanamadı.");

            // Get the IDs of users that the current user follows
            var followedUserIds = await _context.Follows
                .Where(f => f.FollowerId == userId)
                .Select(f => f.FollowedId)
                .ToListAsync();

            // Engellediğim + beni engelleyen kullanıcıları takip ettiklerimden çıkar – onların etkinlikleri gözükmesin
            var blockedByMeIds = await _context.UserBlocks
                .Where(ub => ub.BlockerId == userId)
                .Select(ub => ub.BlockedId)
                .ToListAsync();
            var blockedMeIds = await _context.UserBlocks
                .Where(ub => ub.BlockedId == userId)
                .Select(ub => ub.BlockerId)
                .ToListAsync();
            followedUserIds = followedUserIds.Except(blockedByMeIds).Except(blockedMeIds).ToList();

            // Get events created by followed users (engellenenler hariç, silinenler hariç; bitiş anı geçmişte olanlar hariç)
            var now = DateTime.Now;
            var today = now.Date;
            var nowTimeOfDay = now.TimeOfDay;
            var followedEvents = await _context.Events
                .Where(e => e.Deleted_at == null && e.Created_user.HasValue && followedUserIds.Contains(e.Created_user.Value)
                    && (e.EndDate.Date > today || (e.EndDate.Date == today && e.EndTime > nowTimeOfDay)))
                .Include(e => e.Photos)
                .Include(e => e.Category)
                .Include(e => e.Theme)
                .Include(e => e.Platform)
                .Include(e => e.Participants)
                    .ThenInclude(p => p.User)

                .ToListAsync();

            return followedEvents.Select(e => new EventDto
            {
                Id = e.Id,
                Title = e.Title,
                Description = e.Description,
                LocationCity = e.LocationCity,
                LocationCountry = e.LocationCountry,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                StartTime = e.StartTime.ToString(@"hh\:mm"),
                EndTime = e.EndTime.ToString(@"hh\:mm"),
                Photos = e.Photos != null ? e.Photos.Select(p => p.Url).ToList() : new List<string>(),
                CategoryName = e.Category != null ? e.Category.Name : null,
                ThemeName = e.Theme != null ? e.Theme.Name : null,
                IsOnline = e.IsOnline,
                PlatformId = e.PlatformId,
                PlatformName = e.Platform != null ? e.Platform.Name : null,
                PlatformIconUrl = e.Platform != null ? e.Platform.IconUrl : null,
                PlatformUrl = e.PlatformUrl,
                ParticipantsCount = e.Participants != null ? e.Participants.Count(p => p.IsApproved) : 0,
                TopParticipants = e.Participants != null ? e.Participants
                    .Where(p => p.IsApproved)
                    .OrderByDescending(p => p.Id)
                    .Take(3)
                    .Select(p => new ParticipantDto()
                    {
                        UserId = p.UserId,
                        FullName = p.User != null ? (p.User.FullName ?? p.User.CommunityName) : "Unknown",
                        ProfileImageUrl = p.User != null ? p.User.ProfileImageUrl : null
                    })
                    .ToList() : new List<ParticipantDto>()
            }).ToList();
        }

        // Etkinlikten çıkma
        public async Task LeaveEventAsync(int eventId)
        {
            int userId = JwtHelper.GetUserId();
            if (userId == 0)
                throw new UnauthorizedAccessException("Kullanıcı kimliği doğrulanamadı.");


            var participant = await _context.Participants
                .FirstOrDefaultAsync(p => p.EventId == eventId && p.UserId == userId);

            if (participant == null)
                throw new InvalidOperationException("Bu etkinliğe kayıtlı değilsiniz.");

            if (participant != null)
            {
                _context.Participants.Remove(participant);
                await _context.SaveChangesAsync();
            }
            
            var chatRoom = _context.ChatRoomMembers.FirstOrDefault(x => x.UserId == userId && x.ChatRoomId == eventId);
            if (chatRoom != null)
            {
                _context.ChatRoomMembers.Remove(chatRoom);
            }
            
            await _context.SaveChangesAsync();
        }


        public async Task<(bool success, string message)> AddReviewAsync(CreateReviewRequest review)
        {
            int userId = JwtHelper.GetUserId();
            if (userId == 0)
                return (false, "Kullanıcı kimliği doğrulanamadı. Lütfen tekrar giriş yapın.");

            // 🚫 Yasaklı Kelime Kontrolü
            if (!string.IsNullOrWhiteSpace(review.Comment))
            {
                if (await _bannedWordService.ContainsBannedWordAsync(review.Comment))
                {
                    _logger.LogWarning("Banned word detected in review from UserId: {UserId} for EventId: {EventId}", userId, review.EventId);
                    return (false, "Yorumunuz uygunsuz kelime içerdiği için gönderilemedi. Lütfen yorumunuzu düzenleyip tekrar deneyin.");
                }
            }

            var eventEntity = await _context.Events
                .Include(e => e.Participants)
                .FirstOrDefaultAsync(e => e.Id == review.EventId);

            if (eventEntity == null)
                return (false, "Etkinlik bulunamadı.");

            // 🎯 Etkinlik bitmiş olmalı
            if (eventEntity.EndDate > DateTime.Now)
                return (false, "Etkinlik henüz bitmedi, yorum yapılamaz.");

            // 🎯 Kullanıcı katılımcı olmalı
            var isParticipant = eventEntity.Participants.Any(p => p.UserId == userId && p.IsApproved);
            if (!isParticipant)
                return (false, "Bu etkinliğe katılmadığınız için yorum yapamazsınız.");

            // 🎯 Kullanıcı daha önce yorum yapmış mı?
            bool alreadyReviewed = await _context.EventReviews
                .AnyAsync(r => r.EventId == review.EventId && r.UserId == userId);
            if (alreadyReviewed)
                return (false, "Bu etkinlik için zaten bir yorum yapmışsınız.");

            // Kaydet
            var entity = new EventReview
            {
                EventId = review.EventId,
                UserId = userId,
                Rating = review.Rating,
                Comment = review.Comment,
                Created_at = DateTime.Now,
                Created_user = userId
            };

            _context.EventReviews.Add(entity);
            await _context.SaveChangesAsync();
            
            return (true, "Yorum ve puan başarıyla kaydedildi.");
        }

        public async Task<(bool success, string message)> UpdateReviewAsync(CreateReviewRequest review)
        {
            int userId = JwtHelper.GetUserId();
            if (userId == 0)
                return (false, "Kullanıcı kimliği doğrulanamadı. Lütfen tekrar giriş yapın.");

            if (!string.IsNullOrWhiteSpace(review.Comment))
            {
                if (await _bannedWordService.ContainsBannedWordAsync(review.Comment))
                {
                    _logger.LogWarning("Banned word in update review UserId: {UserId} EventId: {EventId}", userId, review.EventId);
                    return (false, "Yorumunuz uygunsuz kelime içerdiği için gönderilemedi.");
                }
            }

            var existing = await _context.EventReviews
                .FirstOrDefaultAsync(r => r.EventId == review.EventId && r.UserId == userId);
            if (existing == null)
                return (false, "Güncellenecek yorum bulunamadı.");

            existing.Rating = review.Rating;
            existing.Comment = review.Comment ?? existing.Comment;
            existing.Updated_at = DateTime.Now;
            existing.Updated_user = userId;
            _context.EventReviews.Update(existing);
            await _context.SaveChangesAsync();
            return (true, "Yorum ve puan güncellendi.");
        }

        public async Task<IEnumerable<ReviewDto>> GetReviewsAsync(int eventId)
        {
            return await _context.Set<EventReview>()
                .Where(r => r.EventId == eventId)
                .Include(r => r.User)
                .Select(r => new ReviewDto
                {
                    Id = r.Id,
                    UserId = r.UserId,
                    UserName = r.User.FullName ?? r.User.CommunityName,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.Created_at
                })
                .ToListAsync();
        }

        public async Task<double> GetAverageRatingAsync(int eventId)
        {
            return await _context.EventReviews
                .Where(r => r.EventId == eventId)
                .Select(r => (double?)r.Rating)
                .AverageAsync() ?? 0;
        }

        public async Task<EventDetailDto> GetEventDetailAsync(int id)
        {
            var e = await _context.Events.Include(x => x.CreatedUser)
                .Include(x => x.Participants).ThenInclude(p => p.User).ThenInclude(u => u.Followers)
                .Include(x => x.Theme)
                .Include(x => x.Category)
                .Include(x => x.Rules)
                .Include(x => x.Photos)
                .Include(x => x.EventReviews).ThenInclude(r => r.User)
                .Include(x => x.Platform)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (e == null || e.Deleted_at != null)
                throw new InvalidOperationException("Etkinlik bulunamadı.");

            int userId = JwtHelper.GetUserId();
            if (userId > 0 && e.Created_user.HasValue)
            {
                bool creatorBlockedMe = await _context.UserBlocks
                    .AnyAsync(ub => ub.BlockerId == e.Created_user.Value && ub.BlockedId == userId);
                if (creatorBlockedMe)
                    throw new InvalidOperationException("Etkinlik bulunamadı.");
            }

            var isChatActive = userId != 0 && await _context.ChatRoomMembers
                .AnyAsync(m =>
                    m.UserId == userId &&
                    _context.ChatRooms
                        .Where(r => r.EventId == id)
                        .Select(r => r.Id)
                        .Contains(m.ChatRoomId)
                );

            
            var avgRating = e.EventReviews.Any() ? e.EventReviews.Average(r => r.Rating) : 0;
            var owner = e.CreatedUser;
            return new EventDetailDto
            {
                Id = e.Id,
                Title = e.Title,
                Description = e.Description,
                CategoryId = e.CategoryId,
                CategoryName = e.Category?.Name,
                ThemeId = e.ThemeId,
                ThemeName = e.Theme?.Name,
                IsOnline = e.IsOnline,
                PlatformId = e.PlatformId,
                PlatformName = e.Platform?.Name,
                PlatformIconUrl = e.Platform?.IconUrl,
                PlatformUrl = e.PlatformUrl,
                LocationCity = e.LocationCity,
                LocationCountry = e.LocationCountry,
                LocationAddress = e.LocationAddress,
                LocationAddressDirections = e.LocationAddressDirections,
                Latitude = e.Latitude,
                Longitude = e.Longitude,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                StartTime = e.StartTime.ToString(@"hh\:mm"),
                EndTime = e.EndTime.ToString(@"hh\:mm"),
                HasLimit = e.HasLimit,
                ParticipantLimit = e.ParticipantLimit,
                RequiresApproval = e.RequiresApproval,
                ExpenseType = e.ExpenseType,
                EventType = e.EventType,
                TicketPrice = e.TicketPrice,
                AverageCost = e.AverageCost,
                CancellationType = e.CancellationType,
                Rules = e.Rules.Select(r => r.RuleText).ToList(),
                Photos = e.Photos.Select(p => p.Url).ToList(),
                Participants = e.Participants.Select(p => new ParticipantDto
                {
                    UserId = p.UserId,
                    FullName = p.User.FullName ?? p.User.CommunityName,
                    IsApproved = p.IsApproved,
                    ProfileImageUrl = p.User.ProfileImageUrl,
                    FollowersCount = p.User.Followers?.Count ?? 0
                }).ToList(),
                Reviews = e.EventReviews
                    .OrderByDescending(r => r.Created_at)
                    .Take(5)
                    .Select(r => new ReviewDto
                    {
                        Id = r.Id,
                        UserId = r.UserId,
                        UserName = r.User.FullName ?? r.User.CommunityName,
                        Rating = r.Rating,
                        Comment = r.Comment,
                        CreatedAt = r.Created_at
                    }).ToList(),
                AverageRating = avgRating,
                ParticipantsCount = e.Participants.Count(p => p.IsApproved),
                Created_at = DateTime.Now,
                Created_user = JwtHelper.GetUserId(),
                CreatedUser = owner == null
                    ? null
                    : new CreatorDto
                    {
                        UserId = owner.Id,
                        FullName = owner.FullName,
                        PhotoUrl = owner.ProfileImageUrl
                    },
                IsChatActive = isChatActive
            };
        }
    }
}