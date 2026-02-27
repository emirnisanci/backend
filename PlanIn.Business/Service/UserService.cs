using Microsoft.EntityFrameworkCore;
using PlanIn.Business.Interface;
using PlanIn.Core.Helpers;
using PlanIn.DataAccess.EF.Contexts;
using PlanIn.Entities.DTOs;
using PlanIn.Entities.DTOs.Events;
using PlanIn.Entities.DTOs.Users;
using PlanIn.Entities.Entity;

namespace PlanIn.Business.Service
{
    public class UserService : IUserService
    {
        private readonly BaseContext _context;
        private readonly IS3Service _s3Service;
        private readonly IParticipantReviewService _participantReviewService;

        public UserService(BaseContext context, IS3Service s3Service, IParticipantReviewService participantReviewService)
        {
            _context = context;
            _s3Service = s3Service;
            _participantReviewService = participantReviewService;
        }

        public async Task<UserProfileDto?> GetProfileAsync(int id)
        {
            var user = await _context.Users
                .Include(u => u.Followers)
                .Include(u => u.Following)
                .Include(u => u.City)
                .ThenInclude(c => c.Country)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null) return null;

            int currentUserId = JwtHelper.GetUserId();
            // Profili görüntüleyen kişiyi bu kullanıcı engellediyse profil gösterme (engellenen kişi beni görmesin)
            if (currentUserId > 0 && id != currentUserId)
            {
                bool hasBlockedMe = await _context.UserBlocks
                    .AnyAsync(ub => ub.BlockerId == id && ub.BlockedId == currentUserId);
                if (hasBlockedMe)
                    return null;
            }

            var blockedIds = currentUserId > 0
                ? await _context.UserBlocks.Where(ub => ub.BlockerId == currentUserId).Select(ub => ub.BlockedId).ToListAsync()
                : new List<int>();

            int followerCount = user.Followers?.Count ?? 0;
            int followingCount = user.Following?.Count ?? 0;
            if (currentUserId == id && blockedIds.Count > 0)
            {
                if (user.Followers != null)
                    followerCount = user.Followers.Count(f => !blockedIds.Contains(f.FollowerId));
                if (user.Following != null)
                    followingCount = user.Following.Count(f => !blockedIds.Contains(f.FollowedId));
            }

            // Katıldığı etkinlikler (ortalama puan ayrı sorguda; EF subquery uyumluluğu için)
            var joinedEvents = await _context.Participants
                .Where(p => p.UserId == id && p.IsApproved && p.Event.Deleted_at == null)
                .Include(p => p.Event).ThenInclude(e => e.Category)
                .Include(p => p.Event).ThenInclude(e => e.Platform)
                .Include(p => p.Event).ThenInclude(e => e.Photos)
                .Select(p => new ProfileEventDto
                {
                    Id = p.Event.Id,
                    Title = p.Event.Title,
                    StartDate = p.Event.StartDate,
                    EndDate = p.Event.EndDate,
                    CategoryName = p.Event.Category.Name,
                    IsOnline = p.Event.IsOnline,
                    PlatformId = p.Event.PlatformId,
                    PlatformName = p.Event.Platform != null ? p.Event.Platform.Name : null,
                    PlatformIconUrl = p.Event.Platform != null ? p.Event.Platform.IconUrl : null,
                    EventImageUrl = p.Event.Photos != null ? p.Event.Photos.OrderBy(ph => ph.Id).Select(ph => ph.Url).FirstOrDefault() : null,
                    Description = p.Event.Description,
                    LocationCity = p.Event.LocationCity,
                    LocationCountry = p.Event.LocationCountry,
                    LocationAddress = p.Event.LocationAddress,
                    LocationAddressDirections = p.Event.LocationAddressDirections,
                    Latitude = p.Event.Latitude,
                    Longitude = p.Event.Longitude,
                    AverageRating = 0
                })
                .ToListAsync();

            var joinedEventIds = joinedEvents.Select(e => e.Id).Distinct().ToList();
            if (joinedEventIds.Count > 0)
            {
                var joinedRatings = await _context.EventReviews
                    .Where(r => joinedEventIds.Contains(r.EventId))
                    .GroupBy(r => r.EventId)
                    .Select(g => new { EventId = g.Key, Avg = g.Average(r => r.Rating) })
                    .ToListAsync();
                var joinedRatingDict = joinedRatings.ToDictionary(x => x.EventId, x => x.Avg);
                foreach (var ev in joinedEvents)
                    ev.AverageRating = joinedRatingDict.TryGetValue(ev.Id, out var avg) ? avg : 0;
            }

            // Oluşturduğu etkinlikler (ortalama puan ayrı sorguda)
            var createdEvents = await _context.Events
                .Where(e => e.Deleted_at == null && e.Created_user == id)
                .Select(e => new ProfileEventDto
                {
                    Id = e.Id,
                    Title = e.Title,
                    StartDate = e.StartDate,
                    EndDate = e.EndDate,
                    CategoryName = e.Category.Name,
                    IsOnline = e.IsOnline,
                    PlatformId = e.PlatformId,
                    PlatformName = e.Platform != null ? e.Platform.Name : null,
                    PlatformIconUrl = e.Platform != null ? e.Platform.IconUrl : null,
                    EventImageUrl = e.Photos.OrderBy(ph => ph.Id).Select(ph => ph.Url).FirstOrDefault(),
                    Description = e.Description,
                    LocationCity = e.LocationCity,
                    LocationCountry = e.LocationCountry,
                    LocationAddress = e.LocationAddress,
                    LocationAddressDirections = e.LocationAddressDirections,
                    Latitude = e.Latitude,
                    Longitude = e.Longitude,
                    AverageRating = 0
                })
                .ToListAsync();

            var createdEventIds = createdEvents.Select(e => e.Id).Distinct().ToList();
            if (createdEventIds.Count > 0)
            {
                var createdRatings = await _context.EventReviews
                    .Where(r => createdEventIds.Contains(r.EventId))
                    .GroupBy(r => r.EventId)
                    .Select(g => new { EventId = g.Key, Avg = g.Average(r => r.Rating) })
                    .ToListAsync();
                var createdRatingDict = createdRatings.ToDictionary(x => x.EventId, x => x.Avg);
                foreach (var ev in createdEvents)
                    ev.AverageRating = createdRatingDict.TryGetValue(ev.Id, out var avg) ? avg : 0;
            }

            return new UserProfileDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                Profession = user.Profession,
                CityName = user.City?.Name,
                CountryName = user.City?.Country?.Name,
                IsCommunity = user.IsCommunity,
                CommunityName = user.CommunityName,
                CommunityArea = user.CommunityArea,
                ProfileImageUrl = user.ProfileImageUrl,
                FollowerCount = followerCount,
                FollowingCount = followingCount,
                JoinedEvents = joinedEvents,
                CreatedEvents = createdEvents,
                AverageRating = await _context.Events
                    .Where(e => e.Deleted_at == null && e.Created_user == user.Id)
                    .SelectMany(e => e.EventReviews)
                    .Select(r => (double?)r.Rating)
                    .AverageAsync() ?? 0,
                ParticipantAverageRating = await _participantReviewService.GetAverageRatingForUserAsync(user.Id),
                ParticipantReviewCount = await _participantReviewService.GetReviewCountForUserAsync(user.Id)
            };
        }


        public async Task FollowAsync(int followerId, int followedId)
        {
            if (followerId == followedId)
                throw new InvalidOperationException("Kendini takip edemezsin.");

            var existing = await _context.Follows
                .FirstOrDefaultAsync(x => x.FollowerId == followerId && x.FollowedId == followedId);

            if (existing == null)
            {
                _context.Follows.Add(new UserFollower
                {
                    FollowerId = followerId,
                    FollowedId = followedId
                });
                await _context.SaveChangesAsync();
            }
        }

        public async Task UnfollowAsync(int followerId, int followedId)
        {
            var relation = await _context.Follows
                .FirstOrDefaultAsync(x => x.FollowerId == followerId && x.FollowedId == followedId);

            if (relation != null)
            {
                _context.Follows.Remove(relation);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<UserFollowerDto>> GetFollowersAsync()
        {
            int userId = JwtHelper.GetUserId();
            if (userId == 0)
                throw new UnauthorizedAccessException("Kullanıcı kimliği doğrulanamadı.");

            var blockedIds = await _context.UserBlocks
                .Where(ub => ub.BlockerId == userId)
                .Select(ub => ub.BlockedId)
                .ToListAsync();

            var query = _context.Follows
                .Where(f => f.FollowedId == userId);
            if (blockedIds.Count > 0)
                query = query.Where(f => !blockedIds.Contains(f.FollowerId));

            return await query
                .Select(f => new UserFollowerDto
                {
                    Id = f.Follower.Id,
                    FullName = f.Follower.FullName,
                    ProfileImageUrl = f.Follower.ProfileImageUrl,
                    FollowersCount = f.Follower.Followers.Count()
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<UserFollowerDto>> GetFollowingAsync()
        {
            int userId = JwtHelper.GetUserId();
            if (userId == 0)
                throw new UnauthorizedAccessException("Kullanıcı kimliği doğrulanamadı.");

            var blockedByMeIds = await _context.UserBlocks
                .Where(ub => ub.BlockerId == userId)
                .Select(ub => ub.BlockedId)
                .ToListAsync();
            var blockedMeIds = await _context.UserBlocks
                .Where(ub => ub.BlockedId == userId)
                .Select(ub => ub.BlockerId)
                .ToListAsync();

            var query = _context.Follows
                .Where(f => f.FollowerId == userId);
            if (blockedByMeIds.Count > 0)
                query = query.Where(f => !blockedByMeIds.Contains(f.FollowedId));
            if (blockedMeIds.Count > 0)
                query = query.Where(f => !blockedMeIds.Contains(f.FollowedId));

            return await query
                .Select(f => new UserFollowerDto
                {
                    Id = f.Followed.Id,
                    FullName = f.Followed.FullName,
                    ProfileImageUrl = f.Followed.ProfileImageUrl,
                    FollowersCount = f.Follower.Followers.Count()
                })
                .ToListAsync();
        }

        public async Task UpdateProfileAsync(UpdateUserProfileDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.Id);
            if (user == null)
                throw new InvalidOperationException("Kullanıcı bulunamadı.");

            // Profil resmi yüklendiyse
            if (dto.ProfileImage != null)
            {
                if (_s3Service != null)
                {
                    var imageUrl = await _s3Service.UploadFileAsync(dto.ProfileImage, "users");
                    user.ProfileImageUrl = imageUrl;
                }
                else
                {
                    user.ProfileImageUrl = $"uploads/{dto.ProfileImage.FileName}";
                }
            }

            user.FullName = dto.FullName ?? user.FullName;
            user.Phone = dto.Phone ?? user.Phone;
            user.CityId = dto.CityId ?? user.CityId;
            user.Profession = dto.Profession ?? user.Profession;
            user.IsCommunity = dto.IsCommunity ?? user.IsCommunity;
            user.CommunityName = dto.CommunityName ?? user.CommunityName;
            user.CommunityArea = dto.CommunityArea ?? user.CommunityArea;
            user.CommunityDescription = dto.CommunityDescription ?? user.CommunityDescription;
            user.InstagramUrl = dto.InstagramUrl ?? user.InstagramUrl;
            user.FacebookUrl = dto.FacebookUrl ?? user.FacebookUrl;
            user.LinkedinUrl = dto.LinkedinUrl ?? user.LinkedinUrl;
            user.WebsiteUrl = dto.WebsiteUrl ?? user.WebsiteUrl;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task<PagedResult<EventWithCountDto>> GetPastEventsAsync(int pageNumber = 1, int pageSize = 10)
        {
            int userId = JwtHelper.GetUserId();
            if (userId == 0)
                throw new UnauthorizedAccessException("Kullanıcı kimliği doğrulanamadı.");

            var now = DateTime.Now;
            pageNumber = pageNumber <= 0 ? 1 : pageNumber;
            pageSize = pageSize <= 0 ? 10 : pageSize;
            var skip = (pageNumber - 1) * pageSize;

            var query = _context.Participants
                .Where(p => p.UserId == userId && p.IsApproved && p.Event.Deleted_at == null && p.Event.EndDate < now)
                .Include(p => p.Event).ThenInclude(e => e.Category)
                .Include(p => p.Event).ThenInclude(e => e.Theme)
                .Include(p => p.Event).ThenInclude(e => e.Platform)
                .Include(p => p.Event).ThenInclude(e => e.EventReviews)
                .Include(p => p.Event).ThenInclude(e => e.Photos);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(p => p.Event.StartDate)
                .ThenBy(p => p.Event.StartTime)
                .Skip(skip)
                .Take(pageSize)
                .Select(p => new EventWithCountDto
                {
                    Id = p.Event.Id,
                    Title = p.Event.Title,
                    Description = p.Event.Description,
                    StartDate = p.Event.StartDate,
                    EndDate = p.Event.EndDate,
                    CategoryName = p.Event.Category.Name,
                    CategoryId = p.Event.CategoryId,
                    ThemeId = p.Event.ThemeId,
                    ThemeName = p.Event.Theme.Name,
                    IsOnline = p.Event.IsOnline,
                    PlatformId = p.Event.PlatformId,
                    PlatformName = p.Event.Platform != null ? p.Event.Platform.Name : null,
                    PlatformIconUrl = p.Event.Platform != null ? p.Event.Platform.IconUrl : null,
                    PlatformUrl = p.Event.PlatformUrl,
                    LocationCity = p.Event.LocationCity,
                    LocationCountry = p.Event.LocationCountry,
                    LocationAddress = p.Event.LocationAddress,
                    LocationAddressDirections = p.Event.LocationAddressDirections,
                    Latitude = p.Event.Latitude,
                    Longitude = p.Event.Longitude,
                    ParticipantLimit = p.Event.ParticipantLimit,
                    ParticipantsCount = p.Event.Participants.Count(x => x.IsApproved),
                    AverageRating = p.Event.EventReviews
                        .Select(r => (double?)r.Rating)
                        .Average() ?? 0,
                    TopParticipants = p.Event.Participants
                        .Where(pp => pp.IsApproved)
                        .OrderByDescending(pp => pp.Id)
                        .Take(3)
                        .Select(pp => new ParticipantDto
                        {
                            UserId = pp.UserId,
                            FullName = pp.User.FullName ?? pp.User.CommunityName,
                            ProfileImageUrl = pp.User.ProfileImageUrl
                        })
                        .ToList(),
                    EventPhotoUrl = p.Event.Photos.OrderBy(ph => ph.Id).Select(ph => ph.Url).FirstOrDefault() // 👈 Added EventPhotoUrl mapping
                })
                .ToListAsync();

            return new PagedResult<EventWithCountDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        // 🔹 Katılacağım gelecek etkinlikler
        public async Task<PagedResult<EventWithCountDto>> GetUpcomingEventsAsync(int pageNumber = 1, int pageSize = 10)
        {
            int userId = JwtHelper.GetUserId();
            if (userId == 0)
                throw new UnauthorizedAccessException("Kullanıcı kimliği doğrulanamadı.");

            var now = DateTime.Now;
            pageNumber = pageNumber <= 0 ? 1 : pageNumber;
            pageSize = pageSize <= 0 ? 10 : pageSize;
            var skip = (pageNumber - 1) * pageSize;

            var query = _context.Participants
                .Where(p => p.UserId == userId && p.IsApproved && p.Event.Deleted_at == null && p.Event.StartDate >= now)
                .Include(p => p.Event).ThenInclude(e => e.Category)
                .Include(p => p.Event).ThenInclude(e => e.Theme)
                .Include(p => p.Event).ThenInclude(e => e.Platform)
                .Include(p => p.Event).ThenInclude(e => e.EventReviews)
                .Include(p => p.Event).ThenInclude(e => e.Photos);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(p => p.Event.EndDate)
                .ThenByDescending(p => p.Event.StartDate)
                .Skip(skip)
                .Take(pageSize)
                .Select(p => new EventWithCountDto
                {
                    Id = p.Event.Id,
                    Title = p.Event.Title,
                    Description = p.Event.Description,
                    StartDate = p.Event.StartDate,
                    EndDate = p.Event.EndDate,
                    CategoryName = p.Event.Category.Name,
                    CategoryId = p.Event.CategoryId,
                    ThemeId = p.Event.ThemeId,
                    ThemeName = p.Event.Theme.Name,
                    IsOnline = p.Event.IsOnline,
                    PlatformId = p.Event.PlatformId,
                    PlatformName = p.Event.Platform != null ? p.Event.Platform.Name : null,
                    PlatformIconUrl = p.Event.Platform != null ? p.Event.Platform.IconUrl : null,
                    PlatformUrl = p.Event.PlatformUrl,
                    LocationCity = p.Event.LocationCity,
                    LocationCountry = p.Event.LocationCountry,
                    LocationAddress = p.Event.LocationAddress,
                    LocationAddressDirections = p.Event.LocationAddressDirections,
                    Latitude = p.Event.Latitude,
                    Longitude = p.Event.Longitude,
                    ParticipantsCount = p.Event.Participants.Count(x => x.IsApproved),
                    ParticipantLimit = p.Event.ParticipantLimit,
                    AverageRating = p.Event.EventReviews
                        .Select(r => (double?)r.Rating)
                        .Average() ?? 0,
                    TopParticipants = p.Event.Participants
                        .Where(pp => pp.IsApproved)
                        .OrderByDescending(pp => pp.Id)
                        .Take(3)
                        .Select(pp => new ParticipantDto
                        {
                            UserId = pp.UserId,
                            FullName = pp.User.FullName ?? pp.User.CommunityName,
                            ProfileImageUrl = pp.User.ProfileImageUrl
                        })
                        .ToList(),
                    EventPhotoUrl = p.Event.Photos.OrderBy(ph => ph.Id).Select(ph => ph.Url).FirstOrDefault()
                })
                .ToListAsync();

            return new PagedResult<EventWithCountDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<UserProfileDto?> GetUser()
        {
            int userId = JwtHelper.GetUserId();
            if (userId == 0)
                throw new UnauthorizedAccessException("Kullanıcı kimliği doğrulanamadı.");

            var user = await _context.Users
                .Include(u => u.Followers)
                .Include(u => u.Following)
                .Include(u => u.City)
                .ThenInclude(c => c.Country)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) return null;

            var blockedIds = await _context.UserBlocks
                .Where(ub => ub.BlockerId == userId)
                .Select(ub => ub.BlockedId)
                .ToListAsync();

            int followerCount = user.Followers?.Count ?? 0;
            int followingCount = user.Following?.Count ?? 0;
            if (blockedIds.Count > 0)
            {
                if (user.Followers != null)
                    followerCount = user.Followers.Count(f => !blockedIds.Contains(f.FollowerId));
                if (user.Following != null)
                    followingCount = user.Following.Count(f => !blockedIds.Contains(f.FollowedId));
            }

            // Kullanıcının katıldığı etkinlikler (silinen etkinlikler hariç)
            var joinedEvents = await _context.Participants
                .Where(p => p.UserId == userId && p.Event.Deleted_at == null)
                .Select(p => new ProfileEventDto
                {
                    Id = p.Event.Id,
                    Title = p.Event.Title,
                    StartDate = p.Event.StartDate,
                    EndDate = p.Event.EndDate,
                    CategoryName = p.Event.Category.Name,
                    IsOnline = p.Event.IsOnline,
                    PlatformId = p.Event.PlatformId,
                    PlatformName = p.Event.Platform != null ? p.Event.Platform.Name : null,
                    PlatformIconUrl = p.Event.Platform != null ? p.Event.Platform.IconUrl : null,
                    EventImageUrl = p.Event.Photos != null ? p.Event.Photos.OrderBy(ph => ph.Id).Select(ph => ph.Url).FirstOrDefault() : null,
                    Description = p.Event.Description,
                    LocationCity = p.Event.LocationCity,
                    LocationCountry = p.Event.LocationCountry,
                    LocationAddress = p.Event.LocationAddress,
                    LocationAddressDirections = p.Event.LocationAddressDirections,
                    Latitude = p.Event.Latitude,
                    Longitude = p.Event.Longitude
                })
                .ToListAsync();

            // Kullanıcının oluşturduğu etkinlikler; ortalama puan DB'de subquery ile hesaplanır (EventReviews tablosundan)
            var createdEvents = await _context.Events
                .Where(e => e.Deleted_at == null && e.Created_user == userId)
                .Select(e => new ProfileEventDto
                {
                    Id = e.Id,
                    Title = e.Title,
                    StartDate = e.StartDate,
                    EndDate = e.EndDate,
                    CategoryName = e.Category.Name,
                    IsOnline = e.IsOnline,
                    PlatformId = e.PlatformId,
                    PlatformName = e.Platform != null ? e.Platform.Name : null,
                    PlatformIconUrl = e.Platform != null ? e.Platform.IconUrl : null,
                    EventImageUrl = e.Photos.OrderBy(p => p.Id).Select(p => p.Url).FirstOrDefault(),
                    Description = e.Description,
                    LocationCity = e.LocationCity,
                    LocationCountry = e.LocationCountry,
                    LocationAddress = e.LocationAddress,
                    LocationAddressDirections = e.LocationAddressDirections,
                    Latitude = e.Latitude,
                    Longitude = e.Longitude,
                    AverageRating = _context.EventReviews
                        .Where(r => r.EventId == e.Id)
                        .Select(r => (double?)r.Rating)
                        .Average() ?? 0
                })
                .ToListAsync();

            return new UserProfileDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                Profession = user.Profession,
                CityName = user.City?.Name,
                CountryName = user.City?.Country?.Name,
                IsCommunity = user.IsCommunity,
                CommunityName = user.CommunityName,
                CommunityArea = user.CommunityArea,
                ProfileImageUrl = user.ProfileImageUrl,
                FollowerCount = followerCount,
                FollowingCount = followingCount,
                CityId = user.CityId,
                CountryId = user.CountryId,
                JoinedEvents = joinedEvents,
                CreatedEvents = createdEvents,
                AverageRating = await _context.Events
                    .Where(e => e.Deleted_at == null && e.Created_user == userId)
                    .SelectMany(e => e.EventReviews)
                    .Select(r => (double?)r.Rating)
                    .AverageAsync() ?? 0
            };
        }

        public async Task DeleteAccountAsync(int userId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null) throw new InvalidOperationException("Kullanıcı bulunamadı.");

                // 1. Katıldığı etkinliklerden çıkar (Participants)
                var occupingEvents = await _context.Participants.Where(p => p.UserId == userId).ToListAsync();
                _context.Participants.RemoveRange(occupingEvents);
                
                // 2. Bildirimleri sil (UserNotifications)
                var notifications = await _context.UserNotifications.Where(n => n.UserId == userId).ToListAsync();
                _context.UserNotifications.RemoveRange(notifications);
                
                // 3. Takipler (Follows)
                var followers = await _context.Follows.Where(f => f.FollowedId == userId || f.FollowerId == userId).ToListAsync();
                _context.Follows.RemoveRange(followers);

                // 4. Kullanıcının attığı mesajlar (ChatMessages)
                var messages = await _context.ChatMessages.Where(m => m.SenderId == userId).ToListAsync();
                _context.ChatMessages.RemoveRange(messages);
                
                // 5. Chat odası üyelikleri (ChatRoomMembers)
                var memberships = await _context.ChatRoomMembers.Where(m => m.UserId == userId).ToListAsync();
                _context.ChatRoomMembers.RemoveRange(memberships);

                // 6. Kullanıcının oluşturduğu etkinlikler ve ilişkili veriler
                var createdEvents = await _context.Events
                    .Include(e => e.Participants)
                    .Include(e => e.EventReviews)
                    .Include(e => e.Photos)
                    .Where(e => e.Created_user == userId)
                    .ToListAsync();

                foreach (var evt in createdEvents)
                {
                    // Etkinliğe bağlı chat odasını bul
                    var chatRoom = await _context.ChatRooms.FirstOrDefaultAsync(c => c.EventId == evt.Id);
                    if (chatRoom != null)
                    {
                        var roomMessages = await _context.ChatMessages.Where(m => m.ChatRoomId == chatRoom.Id).ToListAsync();
                        _context.ChatMessages.RemoveRange(roomMessages);

                        var roomMembers = await _context.ChatRoomMembers.Where(m => m.ChatRoomId == chatRoom.Id).ToListAsync();
                        _context.ChatRoomMembers.RemoveRange(roomMembers);
                        
                        _context.ChatRooms.Remove(chatRoom);
                    }

                    // Etkinlik detaylarını sil
                    if (evt.Participants != null) _context.Participants.RemoveRange(evt.Participants);
                    if (evt.EventReviews != null) _context.EventReviews.RemoveRange(evt.EventReviews);
                    if (evt.Photos != null) _context.EventPhotos.RemoveRange(evt.Photos);

                    _context.Events.Remove(evt);
                }

                // 7. Kullanıcının YAZDIĞI yorumları/değerlendirmeleri sil (EventReviews)
                var writtenReviews = await _context.EventReviews.Where(r => r.UserId == userId).ToListAsync();
                _context.EventReviews.RemoveRange(writtenReviews);

                // 7b. Katılımcı değerlendirmeleri (verdiği veya aldığı)
                var participantReviews = await _context.ParticipantReviews
                    .Where(r => r.ReviewerUserId == userId || r.ReviewedUserId == userId).ToListAsync();
                _context.ParticipantReviews.RemoveRange(participantReviews);

                // 8. Kullanıcıyı sil
                _context.Users.Remove(user);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // ==================== ADMIN METHODS ====================

        public async Task<PagedResult<AdminUserListDto>> GetAllUsersAsync(int pageNumber, int pageSize, string? searchKey)
        {
            pageNumber = pageNumber <= 0 ? 1 : pageNumber;
            pageSize = pageSize <= 0 ? 10 : pageSize;
            var skip = (pageNumber - 1) * pageSize;

            var query = _context.Users.AsQueryable();

            // Arama filtresi
            if (!string.IsNullOrWhiteSpace(searchKey))
            {
                searchKey = searchKey.ToLower();
                query = query.Where(u =>
                    (u.FullName != null && u.FullName.ToLower().Contains(searchKey)) ||
                    (u.Email != null && u.Email.ToLower().Contains(searchKey)) ||
                    (u.CommunityName != null && u.CommunityName.ToLower().Contains(searchKey)) ||
                    (u.Phone != null && u.Phone.Contains(searchKey))
                );
            }

            var totalCount = await query.CountAsync();

            var users = await query
                .OrderByDescending(u => u.Created_at)
                .Skip(skip)
                .Take(pageSize)
                .Select(u => new AdminUserListDto
                {
                    Id = u.Id,
                    Email = u.Email,
                    FullName = u.FullName,
                    Phone = u.Phone,
                    IsCommunity = u.IsCommunity,
                    CommunityName = u.CommunityName,
                    IsAdmin = u.IsAdmin,
                    IsBanned = u.IsBanned,
                    BanReason = u.BanReason,
                    BannedAt = u.BannedAt,
                    CreatedAt = u.Created_at,
                    UpdatedAt = u.Updated_at,
                    TotalEvents = u.CreatedEvents != null ? u.CreatedEvents.Count : 0,
                    TotalFollowers = u.Followers != null ? u.Followers.Count : 0,
                    TotalFollowing = u.Following != null ? u.Following.Count : 0
                })
                .ToListAsync();

            return new PagedResult<AdminUserListDto>
            {
                Items = users,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<AdminUserDetailDto> GetUserDetailsByIdAsync(int userId)
        {
            var user = await _context.Users
                .Include(u => u.City)
                .ThenInclude(c => c!.Country)
                .Include(u => u.Followers)
                .Include(u => u.Following)
                .Include(u => u.CreatedEvents)
                .Include(u => u.EventParticipants)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                throw new InvalidOperationException("Kullanıcı bulunamadı.");

            return new AdminUserDetailDto
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                Phone = user.Phone,
                ProfileImageUrl = user.ProfileImageUrl,
                IsCommunity = user.IsCommunity,
                CommunityName = user.CommunityName,
                CommunityArea = user.CommunityArea,
                CommunityDescription = user.CommunityDescription,
                Profession = user.Profession,
                InstagramUrl = user.InstagramUrl,
                FacebookUrl = user.FacebookUrl,
                LinkedinUrl = user.LinkedinUrl,
                WebsiteUrl = user.WebsiteUrl,
                IsAdmin = user.IsAdmin,
                IsBanned = user.IsBanned,
                BanReason = user.BanReason,
                BannedAt = user.BannedAt,
                CreatedAt = user.Created_at,
                UpdatedAt = user.Updated_at,
                TotalEventsCreated = user.CreatedEvents?.Count ?? 0,
                TotalEventsJoined = user.EventParticipants?.Count(p => p.IsApproved) ?? 0,
                TotalFollowers = user.Followers?.Count ?? 0,
                TotalFollowing = user.Following?.Count ?? 0,
                CityId = user.CityId,
                CityName = user.City?.Name,
                CountryId = user.CountryId,
                CountryName = user.City?.Country?.Name
            };
        }

        public async Task BanUserAsync(int userId, string reason)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new InvalidOperationException("Kullanıcı bulunamadı.");

            if (user.IsAdmin)
                throw new InvalidOperationException("Admin kullanıcılar banlanamaz.");

            user.IsBanned = true;
            user.BanReason = reason;
            user.BannedAt = DateTime.UtcNow;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task UnbanUserAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new InvalidOperationException("Kullanıcı bulunamadı.");

            user.IsBanned = false;
            user.BanReason = null;
            user.BannedAt = null;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task ChangeUserRoleAsync(int userId, bool isAdmin)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new InvalidOperationException("Kullanıcı bulunamadı.");

            user.IsAdmin = isAdmin;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
    }
}