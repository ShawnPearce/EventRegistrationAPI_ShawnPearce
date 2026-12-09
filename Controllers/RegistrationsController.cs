using Microsoft.AspNetCore.Mvc;
using EventRegistrationAPI_ShawnPearce.DTOs;
using EventRegistrationAPI_ShawnPearce.Services;

namespace EventRegistrationAPI_ShawnPearce.Controllers;

// Handles HTTP requests for event registrations.
[ApiController]
[Route("api")]
public class RegistrationsController : ControllerBase
{
    private readonly IRegistrationService _registrationService;

    public RegistrationsController(
        IRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    // Returns all registrations for an existing event.
    [HttpGet("events/{id}/registrations")]
    [ProducesResponseType(typeof(IEnumerable<RegistrationDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<IEnumerable<RegistrationDto>>> GetByEventId(
        int id)
    {
        var registrations =
            await _registrationService.GetByEventIdAsync(id);

        if (registrations == null)
        {
            return NotFound();
        }

        return Ok(registrations);
    }

    // Creates a registration and handles business rule violations.
    [HttpPost("events/{id}/registrations")]
    [ProducesResponseType(typeof(RegistrationDto), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(typeof(string), 409)]
    public async Task<ActionResult<RegistrationDto>> Create(
        int id, CreateRegistrationDto dto)
    {
        try
        {
            var registration =
                await _registrationService.CreateAsync(id, dto);

            return StatusCode(
                StatusCodes.Status201Created, registration);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    // Cancels a registration and frees an event spot.
    [HttpDelete("registrations/{id}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _registrationService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
