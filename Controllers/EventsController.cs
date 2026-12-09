using Microsoft.AspNetCore.Mvc;
using EventRegistrationAPI_ShawnPearce.DTOs;
using EventRegistrationAPI_ShawnPearce.Services;

namespace EventRegistrationAPI_ShawnPearce.Controllers;

// Handles HTTP requests for campus events.
[ApiController]
[Route("api/events")]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventsController(IEventService eventService)
    {
        _eventService = eventService;
    }

    // Returns all events sorted by date.
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<EventDto>), 200)]
    public async Task<ActionResult<IEnumerable<EventDto>>> GetAll()
    {
        var events = await _eventService.GetAllAsync();

        return Ok(events);
    }

    // Returns an event or 404 if it does not exist.
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(EventDto), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<EventDto>> GetById(int id)
    {
        var campusEvent = await _eventService.GetByIdAsync(id);

        if (campusEvent == null)
        {
            return NotFound();
        }

        return Ok(campusEvent);
    }

    // Creates a validated event and returns its location.
    [HttpPost]
    [ProducesResponseType(typeof(EventDto), 201)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<EventDto>> Create(
        CreateEventDto dto)
    {
        var campusEvent = await _eventService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = campusEvent.EventId },
            campusEvent);
    }
}
