using Microsoft.EntityFrameworkCore;
using EventRegistrationAPI_ShawnPearce.Data;
using EventRegistrationAPI_ShawnPearce.DTOs;
using EventRegistrationAPI_ShawnPearce.Models;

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

    // Creates an event and returns its DTO.
    public async Task<EventDto> CreateAsync(CreateEventDto dto)
    {
        var campusEvent = new Event
        {
            Title = dto.Title,
            Location = dto.Location,
            EventDate = dto.EventDate,
            Capacity = dto.Capacity
        };

        _context.Events.Add(campusEvent);
        await _context.SaveChangesAsync();

        // A new event has no registrations.
        return new EventDto
        {
            EventId = campusEvent.EventId,
            Title = campusEvent.Title,
            Location = campusEvent.Location,
            EventDate = campusEvent.EventDate,
            Capacity = campusEvent.Capacity,
            RegisteredCount = 0,
            SpotsLeft = campusEvent.Capacity
        };
    }
}
