using Event.API.Contracts;
using Event.API.Data;
using Event.API.Entities;
using Event.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Event.API.Services;

public class EventService : IEventService
{
    private readonly EventDbContext _dbContext;

    public EventService(EventDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Guid> CreateEventAsync(
        CreateEventRequest request,
        Guid organizerId)
    {
        if (request.EndDate <= request.StartDate)
        {
            throw new ArgumentException(
                "End date must be later than start date.");
        }

        if (request.Capacity <= 0)
        {
            throw new ArgumentException(
                "Event capacity must be greater than zero.");
        }

        if (request.TicketPrice < 0)
        {
            throw new ArgumentException(
                "Ticket price cannot be negative.");
        }
        var newEvent = new Event.API.Entities.Event
        {
            Title = request.Title,
            Description = request.Description,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Venue = request.Venue,
            Capacity = request.Capacity,
            TicketPrice = request.TicketPrice,
            OrganizerId = organizerId,
            Status = "DRAFT"
        };

        _dbContext.Events.Add(newEvent);

        await _dbContext.SaveChangesAsync();

        return newEvent.Id;
    }
    public async Task<List<Event.API.Entities.Event>> GetOrganizerEventsAsync(
    Guid organizerId)
    {
        return await _dbContext.Events
            .Where(e => e.OrganizerId == organizerId)
            .ToListAsync();
    }
    public async Task<Event.API.Entities.Event?> GetEventByIdAsync(Guid id)
    {
        return await _dbContext.Events
            .FirstOrDefaultAsync(e =>
                e.Id == id &&
                e.Status == "PUBLISHED");
    }

    public async Task<List<Event.API.Entities.Event>> GetAllEventsAsync()
    {
        return await _dbContext.Events
            .Where(e => e.Status == "PUBLISHED")
            .ToListAsync();
    }

    public async Task<bool> UpdateEventAsync(
    Guid id,
    UpdateEventRequest request,
    Guid organizerId)
    {
        if (request.EndDate <= request.StartDate)
        {
            throw new ArgumentException(
                "End date must be later than start date.");
        }

        if (request.Capacity <= 0)
        {
            throw new ArgumentException(
                "Event capacity must be greater than zero.");
        }

        if (request.TicketPrice < 0)
        {
            throw new ArgumentException(
                "Ticket price cannot be negative.");
        }

        var existingEvent = await _dbContext.Events
            .FirstOrDefaultAsync(e => e.Id == id);

        if (existingEvent is null ||
            existingEvent.OrganizerId != organizerId)
        {
            return false;
        }


        existingEvent.Title = request.Title;
        existingEvent.Description = request.Description;
        existingEvent.StartDate = request.StartDate;
        existingEvent.EndDate = request.EndDate;
        existingEvent.Venue = request.Venue;
        existingEvent.Capacity = request.Capacity;
        existingEvent.TicketPrice = request.TicketPrice;

        await _dbContext.SaveChangesAsync();

        return true;
    }
    public async Task<bool> DeleteEventAsync(
        Guid id,
        Guid organizerId)
    {
        var existingEvent = await _dbContext.Events
            .FirstOrDefaultAsync(e => e.Id == id);

        if (existingEvent is null ||
            existingEvent.OrganizerId != organizerId)
        {
            return false;
        }

        _dbContext.Events.Remove(existingEvent);

        await _dbContext.SaveChangesAsync();

        return true;
    }

    public async Task<bool> PublishEventAsync(
    Guid id,
    Guid organizerId)
    {
        var existingEvent = await _dbContext.Events
            .FirstOrDefaultAsync(e => e.Id == id);

        if (existingEvent is null ||
            existingEvent.OrganizerId != organizerId)
        {
            return false;
        }

        if (existingEvent.Status != "DRAFT")
        {
            return false;
        }

        existingEvent.Status = "PUBLISHED";

        await _dbContext.SaveChangesAsync();

        return true;
    }
}