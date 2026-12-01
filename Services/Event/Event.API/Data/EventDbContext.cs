using Microsoft.EntityFrameworkCore;
using Event.API.Entities;

namespace Event.API.Data;

public class EventDbContext : DbContext
{
    public EventDbContext(
        DbContextOptions<EventDbContext> options)
        : base(options)
    {
    }

    public DbSet<Event.API.Entities.Event> Events =>
    Set<Event.API.Entities.Event>();
}