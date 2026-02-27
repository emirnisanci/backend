using Microsoft.EntityFrameworkCore;
using PlanIn.DataAccess.Seeder;
using PlanIn.Entities.Entity;


namespace PlanIn.DataAccess.EF.Contexts
{
    public class BaseContext : DbContext
    {
        public BaseContext(DbContextOptions<BaseContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<EventCategory> Categories { get; set; }
        public DbSet<EventTheme> Themes { get; set; }
        public DbSet<EventRule> EventRules { get; set; }
        public DbSet<EventPhoto> EventPhotos { get; set; }
        public DbSet<EventParticipant> Participants { get; set; }
        public DbSet<UserFollower> Follows { get; set; }
        public DbSet<ChatRoom> ChatRooms { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<OTPRecord> OTPRecords { get; set; }
        public DbSet<UserNotification> UserNotifications { get; set; }
        
        public DbSet<Country> Countries { get; set; }
        public DbSet<City> Cities { get; set; }
        
        public DbSet<Suggestion> Suggestions { get; set; }
        
        public DbSet<EventReview> EventReviews { get; set; }
        public DbSet<ChatRoomMember> ChatRoomMembers { get; set; }
        public DbSet<BannedWord> BannedWords { get; set; }
        public DbSet<EventPlatform> EventPlatforms { get; set; }
        public DbSet<UserBlock> UserBlocks { get; set; }
        public DbSet<ContentReport> ContentReports { get; set; }
        public DbSet<ParticipantReview> ParticipantReviews { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Event>()
                .HasOne(e => e.Category)
                .WithMany()
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Event>()
                .HasOne(e => e.Theme)
                .WithMany()
                .HasForeignKey(e => e.ThemeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Event>()
                .HasOne(e => e.Platform)
                .WithMany(p => p.Events)
                .HasForeignKey(e => e.PlatformId)
                .OnDelete(DeleteBehavior.SetNull); // 👈 Platform silinirse event'teki referans null olsun

            // 🔧 BURASI: UserFollower ilişkilerini manuel tanımla
            modelBuilder.Entity<UserFollower>()
                .HasOne(uf => uf.Follower)
                .WithMany(u => u.Following)
                .HasForeignKey(uf => uf.FollowerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserFollower>()
                .HasOne(uf => uf.Followed)
                .WithMany(u => u.Followers)
                .HasForeignKey(uf => uf.FollowedId)
                .OnDelete(DeleteBehavior.Restrict);
            
            modelBuilder.Entity<Country>()
                .HasMany(c => c.Cities)
                .WithOne(c => c.Country)
                .HasForeignKey(c => c.CountryId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Country>()
                .HasIndex(c => c.Name)
                .IsUnique();

            modelBuilder.Entity<City>()
                .HasIndex(c => new { c.CountryId, c.Name })
                .IsUnique();
            
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
            
            TurkeyCitiesSeeder.SeedTurkeyCities(modelBuilder);
            
            modelBuilder.Entity<Event>()
                .HasOne(e => e.CreatedUser)
                .WithMany(u => u.CreatedEvents)
                .HasForeignKey(e => e.Created_user);

            modelBuilder.Entity<Event>()
                .Property(e => e.TicketPrice)
                .HasPrecision(18, 2);
            modelBuilder.Entity<Event>()
                .Property(e => e.AverageCost)
                .HasPrecision(18, 2);

            modelBuilder.Entity<UserBlock>()
                .HasOne(ub => ub.Blocker)
                .WithMany(u => u.BlockedUsers)
                .HasForeignKey(ub => ub.BlockerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserBlock>()
                .HasOne(ub => ub.Blocked)
                .WithMany(u => u.BlockedByUsers)
                .HasForeignKey(ub => ub.BlockedId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserBlock>()
                .HasIndex(ub => new { ub.BlockerId, ub.BlockedId })
                .IsUnique();

            modelBuilder.Entity<ParticipantReview>()
                .HasOne(pr => pr.Event)
                .WithMany()
                .HasForeignKey(pr => pr.EventId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ParticipantReview>()
                .HasOne(pr => pr.Reviewer)
                .WithMany()
                .HasForeignKey(pr => pr.ReviewerUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ParticipantReview>()
                .HasOne(pr => pr.Reviewed)
                .WithMany()
                .HasForeignKey(pr => pr.ReviewedUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ParticipantReview>()
                .HasIndex(pr => new { pr.EventId, pr.ReviewerUserId, pr.ReviewedUserId })
                .IsUnique();
            
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Connection string is configured via Dependency Injection in Program.cs
            // Do not add hardcoded connection strings here for security reasons
        }
    }
}
