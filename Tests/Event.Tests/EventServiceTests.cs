using Event.API.Contracts;
using Event.API.Data;
using Event.API.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Event.Tests;

public class EventServiceTests
{
    [Fact]
    public async Task CreateEventAsync_WhenEndDateIsBeforeStartDate_ThrowsArgumentException()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<EventDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        using var dbContext = new EventDbContext(options);

        var eventService = new EventService(dbContext);

        var request = new CreateEventRequest
        {
            Title = "Invalid Event",
            Description = "Testing service validation",
            StartDate = new DateTime(2027, 4, 15, 18, 0, 0),
            EndDate = new DateTime(2027, 4, 15, 9, 0, 0),
            Venue = "Bangalore",
            Capacity = 100,
            TicketPrice = 999
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => eventService.CreateEventAsync(
                request,
                Guid.NewGuid()));
    }
    [Fact]
    public async Task CreateEventAsync_WhenCapacityIsZero_ThrowsArgumentException()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<EventDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var dbContext = new EventDbContext(options);
        var eventService = new EventService(dbContext);

        var request = new CreateEventRequest
        {
            Title = "Capacity Test",
            StartDate = new DateTime(2027, 4, 15, 9, 0, 0),
            EndDate = new DateTime(2027, 4, 15, 18, 0, 0),
            Venue = "Bangalore",
            Capacity = 0,
            TicketPrice = 999
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => eventService.CreateEventAsync(request, Guid.NewGuid()));
    }
    [Fact]
    public async Task CreateEventAsync_WhenTicketPriceIsNegative_ThrowsArgumentException()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<EventDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var dbContext = new EventDbContext(options);
        var eventService = new EventService(dbContext);

        var request = new CreateEventRequest
        {
            Title = "Price Test",
            StartDate = new DateTime(2027, 4, 15, 9, 0, 0),
            EndDate = new DateTime(2027, 4, 15, 18, 0, 0),
            Venue = "Bangalore",
            Capacity = 100,
            TicketPrice = -500
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => eventService.CreateEventAsync(request, Guid.NewGuid()));
    }
}