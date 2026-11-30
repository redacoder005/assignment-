using EventHub.Models;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Data
{
    public class EventHubContext : DbContext
    {
        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Badge> Badges { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=EventHubDb;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Way 1: separate configuration classes
            // (finds OrganizerProfileConfiguration and BadgeConfiguration automatically)
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(EventHubContext).Assembly);

            // Way 2: Fluent API directly inside OnModelCreating
            modelBuilder.Entity<Event>(builder =>
            {
                builder.HasKey(e => e.Id);

                builder.Property(e => e.Title)
                       .IsRequired()
                       .HasMaxLength(200);

                builder.Property(e => e.Description)
                       .IsRequired();

                builder.Property(e => e.StartDate).IsRequired();
                builder.Property(e => e.MaxAttendees).IsRequired();

                // One-to-Many: Organizer 1 ---- M Event
                builder.HasOne(e => e.Organizer)
                       .WithMany(o => o.Events)
                       .HasForeignKey(e => e.OrganizerId)
                       .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}