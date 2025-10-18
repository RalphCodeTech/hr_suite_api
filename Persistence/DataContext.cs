using Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Persistence
{
    public class DataContext : IdentityDbContext<AppUser>
    {
        public DataContext(DbContextOptions options) : base(options)
        {

        }
        public DbSet<APILog> APILogs { get; set; }
        public DbSet<AppUser> AppUsers { get; set; }
        public DbSet<Profile> Profiles { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<CorporateEntity> CorporateEntities { get; set; }
        public DbSet<Request> Requests { get; set; }
        public DbSet<PublicHoliday> PublicHolidays { get; set; }
        public DbSet<Sys_RequestType> Sys_RequestType { get; set; }
        public DbSet<Sys_Status> Sys_Statuses { get; set; }
        public DbSet<RecordsAttachment> RecordsAttachments { get; set; }
        public DbSet<SalaryStatement> SalaryStatements { get; set; }
        public DbSet<Sys_AttachmentType> Sys_AttachmentTypes { get; set; }
        public DbSet<Sys_MediaType> Sys_MediaTypes { get; set; }
        public DbSet<RequestRecurrenceDay> RequestRecurrenceDays { get; set; }
        public DbSet<Feed> Feeds { get; set; }
        public DbSet<NotificationToken> NotificationTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Profile>()
                .HasOne(p => p.Manager)
                .WithMany()
                .HasForeignKey(p => p.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Request>()
                .HasOne(r => r.ManagerStatus)
                .WithMany() // no longer .WithMany(s => s.ManagerRequests)
                .HasForeignKey(r => r.ManagerStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Request>()
                .HasOne(r => r.HrStatus)
                .WithMany() // no longer .WithMany(s => s.HrRequests)
                .HasForeignKey(r => r.HrStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<NotificationToken>()
                .HasOne(nt => nt.AppUser)
                .WithMany()
                .HasForeignKey(nt => nt.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<NotificationToken>()
                .HasIndex(nt => new { nt.AppUserId, nt.FcmToken })
                .IsUnique();

            builder.Entity<NotificationToken>()
                .HasOne(nt => nt.Profile)
                .WithMany()
                .HasForeignKey(nt => nt.ProfileId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<NotificationToken>()
                .HasIndex(nt => new { nt.ProfileId, nt.FcmToken })
                .IsUnique();
        }

    }
}
