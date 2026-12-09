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

    // GET: api/events
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EventDto>>> GetAll()
    {
        var events = await _eventService.GetAllAsync();

        return Ok(events);
    }

    // GET: api/events/1
    [HttpGet("{id}")]
    public async Task<ActionResult<EventDto>> GetById(int id)
    {
        var campusEvent = await _eventService.GetByIdAsync(id);

        if (campusEvent == null)
        {
            return NotFound();
        }

        return Ok(campusEvent);
    }

    // POST: api/events
    [HttpPost]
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
