using EventRegistrationAPI_ShawnPearce.DTOs;

namespace EventRegistrationAPI_ShawnPearce.Services;

// Defines the operations supported by the event service.
public interface IEventService
{
    Task<IEnumerable<EventDto>> GetAllAsync();

    Task<EventDto?> GetByIdAsync(int id);

    Task<EventDto> CreateAsync(CreateEventDto dto);
}
