using Microsoft.EntityFrameworkCore;
using EventRegistrationAPI_ShawnPearce.Data;
using EventRegistrationAPI_ShawnPearce.DTOs;
using EventRegistrationAPI_ShawnPearce.Models;

namespace EventRegistrationAPI_ShawnPearce.Services;

// Handles registration operations and business rules.
public class RegistrationService : IRegistrationService
{
    private readonly AppDbContext _context;

    public RegistrationService(AppDbContext context)
    {
        _context = context;
    }

    // Returns registrations for an existing event.
    public async Task<IEnumerable<RegistrationDto>?> GetByEventIdAsync(
        int eventId)
    {
        var exists = await _context.Events
            .AnyAsync(e => e.EventId == eventId);

        if (!exists)
        {
            return null;
        }

        return await _context.Registrations
            .AsNoTracking()
            .Where(r => r.EventId == eventId)
            .Select(r => new RegistrationDto
            {
                RegistrationId = r.RegistrationId,
                EventTitle = r.Event.Title,
                StudentName = r.StudentName,
                Email = r.Email,
                RegisteredOn = r.RegisteredOn
            })
            .ToListAsync();
    }

    // Creates a registration after checking all business rules.
    public async Task<RegistrationDto> CreateAsync(
        int eventId, CreateRegistrationDto dto)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var campusEvent = await _context.Events
            .Include(e => e.Registrations)
            .FirstOrDefaultAsync(e => e.EventId == eventId);

        // Rule 1: The event must exist.
        if (campusEvent == null)
        {
            throw new KeyNotFoundException("Event not found.");
        }

        // Rule 2: Registration is closed for past events.
        if (campusEvent.EventDate <= DateTime.Now)
        {
            throw new ArgumentException(
                "Registration is closed for past events.");
        }

        // Rule 3: Prevent duplicate emails, ignoring case.
        var email = dto.Email.Trim();

        if (campusEvent.Registrations.Any(r =>
            string.Equals(r.Email, email,
                StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException(
                "This email is already registered for this event.");
        }

        // Rule 4: The event must have available capacity.
        if (campusEvent.Registrations.Count >= campusEvent.Capacity)
        {
            throw new InvalidOperationException(
                "This event is full.");
        }

        var registration = new Registration
        {
            EventId = eventId,
            StudentName = dto.StudentName.Trim(),
            Email = email,
            RegisteredOn = DateTime.Now
        };

        _context.Registrations.Add(registration);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return new RegistrationDto
        {
            RegistrationId = registration.RegistrationId,
            EventTitle = campusEvent.Title,
            StudentName = registration.StudentName,
            Email = registration.Email,
            RegisteredOn = registration.RegisteredOn
        };
    }

    // Cancels a registration and frees an event spot.
    public async Task<bool> DeleteAsync(int id)
    {
        var registration = await _context.Registrations
            .FindAsync(id);

        if (registration == null)
        {
            return false;
        }

        _context.Registrations.Remove(registration);
        await _context.SaveChangesAsync();

        return true;
    }
}
