using Microsoft.EntityFrameworkCore;
using EventRegistrationAPI_ShawnPearce.Data;
using EventRegistrationAPI_ShawnPearce.DTOs;

namespace EventRegistrationAPI_ShawnPearce.Services;

// Handles event database operations and DTO mapping.
public class EventService : IEventService
{
    private readonly AppDbContext _context;

    public EventService(AppDbContext context)
    {
        _context = context;
    }

    // Returns all events sorted by date.
    public async Task<IEnumerable<EventDto>> GetAllAsync()
    {
        return await _context.Events
            .AsNoTracking()
            .OrderBy(e => e.EventDate)
            .Select(e => new EventDto
            {
                EventId = e.EventId,
                Title = e.Title,
                Location = e.Location,
                EventDate = e.EventDate,
                Capacity = e.Capacity,
                RegisteredCount = e.Registrations.Count(),
                SpotsLeft = e.Capacity - e.Registrations.Count()
            })
            .ToListAsync();
    }

    // Returns a single event or null if it does not exist.
    public async Task<EventDto?> GetByIdAsync(int id)
    {
        return await _context.Events
            .AsNoTracking()
            .Where(e => e.EventId == id)
            .Select(e => new EventDto
            {
                EventId = e.EventId,
                Title = e.Title,
                Location = e.Location,
                EventDate = e.EventDate,
                Capacity = e.Capacity,
                RegisteredCount = e.Registrations.Count(),
                SpotsLeft = e.Capacity - e.Registrations.Count()
            })
            .FirstOrDefaultAsync();
    }
}
