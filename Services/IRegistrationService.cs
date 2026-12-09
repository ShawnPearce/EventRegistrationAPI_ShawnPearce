using EventRegistrationAPI_ShawnPearce.DTOs;

namespace EventRegistrationAPI_ShawnPearce.Services;

// Defines the operations supported by the registration service.
public interface IRegistrationService
{
    Task<IEnumerable<RegistrationDto>?> GetByEventIdAsync(int eventId);

    Task<RegistrationDto> CreateAsync(
        int eventId, CreateRegistrationDto dto);

    Task<bool> DeleteAsync(int id);
}
