using Microsoft.EntityFrameworkCore;
using EventRegistrationAPI_ShawnPearce.Models;

namespace EventRegistrationAPI_ShawnPearce.Data;

// Manages database access and initial seed data.
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Event> Events { get; set; }
    public DbSet<Registration> Registrations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // One event can have many registrations.
        modelBuilder.Entity<Event>()
            .HasMany(e => e.Registrations)
            .WithOne(r => r.Event)
            .HasForeignKey(r => r.EventId);

        // Seed four campus events.
        modelBuilder.Entity<Event>().HasData(
            new Event
            {
                EventId = 1,
                Title = "Software Engineering Workshop",
                Location = "Trafalgar Campus",
                EventDate = new DateTime(2027, 6, 15, 10, 0, 0),
                Capacity = 50
            },
            new Event
            {
                EventId = 2,
                Title = "Cloud Computing Seminar",
                Location = "Trafalgar Campus",
                EventDate = new DateTime(2027, 7, 20, 13, 0, 0),
                Capacity = 30
            },
            new Event
            {
                EventId = 3,
                Title = "AI Research Workshop",
                Location = "Davis Campus",
                EventDate = new DateTime(2027, 8, 10, 11, 0, 0),
                Capacity = 2
            },
            new Event
            {
                EventId = 4,
                Title = "Past Networking Event",
                Location = "Trafalgar Campus",
                EventDate = new DateTime(2025, 10, 15, 9, 0, 0),
                Capacity = 25
            }
        );

        // Fill event 3 to capacity for business rule testing.
        modelBuilder.Entity<Registration>().HasData(
            new Registration
            {
                RegistrationId = 1,
                EventId = 3,
                StudentName = "John Smith",
                Email = "john@example.com",
                RegisteredOn = new DateTime(2026, 12, 1)
            },
            new Registration
            {
                RegistrationId = 2,
                EventId = 3,
                StudentName = "Jane Doe",
                Email = "jane@example.com",
                RegisteredOn = new DateTime(2026, 12, 1)
            }
        );
    }
}
