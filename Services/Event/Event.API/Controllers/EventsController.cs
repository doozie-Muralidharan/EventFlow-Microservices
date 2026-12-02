using System.Security.Claims;
using Event.API.Contracts;
using Event.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Event.API.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventsController(IEventService eventService)
    {
        _eventService = eventService;
    }

    [HttpPost]
    [Authorize(Roles = "ORGANIZER")]
    public async Task<IActionResult> CreateEvent(CreateEventRequest request)
    {
        var organizerIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(organizerIdValue, out var organizerId))
        {
            return Unauthorized(new
            {
                Message = "Invalid user identity."
            });
        }

        var eventId = await _eventService.CreateEventAsync(
            request,
            organizerId);

        return Created(
            $"/api/events/{eventId}",
            new
            {
                EventId = eventId,
                Message = "Event created successfully."
            });
    }

    [HttpGet]
    public async Task<IActionResult> GetAllEvents()
    {
        var events = await _eventService.GetAllEventsAsync();

        return Ok(events);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "ORGANIZER")]
    public async Task<IActionResult> UpdateEvent(
    Guid id,
    UpdateEventRequest request)
    {
        var organizerIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(organizerIdValue, out var organizerId))
        {
            return Unauthorized(new
            {
                Message = "Invalid user identity."
            });
        }

        var updated = await _eventService.UpdateEventAsync(
            id,
            request,
            organizerId);

        if (!updated)
        {
            return NotFound();
        }

        return Ok(new
        {
            Message = "Event updated successfully."
        });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetEvent(Guid id)
    {
        var eventDetails = await _eventService.GetEventByIdAsync(id);

        if (eventDetails is null)
        {
            return NotFound(new
            {
                Message = "Event not found."
            });
        }

        return Ok(eventDetails);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "ORGANIZER")]
    public async Task<IActionResult> DeleteEvent(Guid id)
    {
        var organizerIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(organizerIdValue, out var organizerId))
        {
            return Unauthorized(new
            {
                Message = "Invalid user identity."
            });
        }

        var deleted = await _eventService.DeleteEventAsync(
            id,
            organizerId);

        if (!deleted)
        {
            return NotFound();
        }

        return Ok(new
        {
            Message = "Event deleted successfully."
        });
    }

    [HttpPatch("{id:guid}/publish")]
    [Authorize(Roles = "ORGANIZER")]
    public async Task<IActionResult> PublishEvent(Guid id)
    {
        var organizerIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(organizerIdValue, out var organizerId))
        {
            return Unauthorized(new
            {
                Message = "Invalid user identity."
            });
        }

        var published = await _eventService.PublishEventAsync(
            id,
            organizerId);

        if (!published)
        {
            return NotFound();
        }

        return Ok(new
        {
            Message = "Event published successfully."
        });
    }

    [HttpGet("my-events")]
    [Authorize(Roles = "ORGANIZER")]
    public async Task<IActionResult> GetMyEvents()
    {
        var organizerIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(organizerIdValue, out var organizerId))
        {
            return Unauthorized(new
            {
                Message = "Invalid user identity."
            });
        }

        var events = await _eventService.GetOrganizerEventsAsync(
            organizerId);

        return Ok(events);
    }
}