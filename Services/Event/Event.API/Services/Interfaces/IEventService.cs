

using Event.API.Contracts;

namespace Event.API.Services.Interfaces;

public interface IEventService
{
    Task<Guid> CreateEventAsync(
        CreateEventRequest request,
        Guid organizerId);

    Task<List<Event.API.Entities.Event>> GetAllEventsAsync();

    Task<Event.API.Entities.Event?> GetEventByIdAsync(Guid id);

    Task<bool> UpdateEventAsync(
    Guid id,
    UpdateEventRequest request,
    Guid organizerId);

    Task<bool> DeleteEventAsync(Guid id, Guid organizerId);
    Task<bool> PublishEventAsync(Guid id, Guid organizerId);
    Task<List<Event.API.Entities.Event>> GetOrganizerEventsAsync(
    Guid organizerId);
}