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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Event.API.Entities.Event>()
            .Property(e => e.StartDate)
            .HasColumnType("timestamp without time zone");

        modelBuilder.Entity<Event.API.Entities.Event>()
            .Property(e => e.EndDate)
            .HasColumnType("timestamp without time zone");
    }
}