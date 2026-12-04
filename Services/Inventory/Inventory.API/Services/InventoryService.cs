
using Inventory.API.Contracts;
using Inventory.API.Data;
using Inventory.API.Entities;
using Inventory.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Inventory.API.Services;

public class InventoryService : IInventoryService
{
    private readonly InventoryDbContext _dbContext;

    public InventoryService(InventoryDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // CREATE
    public async Task<bool> CreateInventoryAsync(
        CreateInventoryRequest request)
    {
        var existingInventory = await _dbContext.EventInventories
            .AnyAsync(i => i.EventId == request.EventId);

        if (existingInventory)
            return false;

        var now = DateTime.UtcNow;

        var inventory = new EventInventory
        {
            Id = Guid.NewGuid(),
            EventId = request.EventId,
            TotalCapacity = request.TotalCapacity,
            AvailableSeats = request.TotalCapacity,
            ReservedSeats = 0,
            ConfirmedSeats = 0,
            CreatedAt = now,
            UpdatedAt = now
        };

        _dbContext.EventInventories.Add(inventory);

        await _dbContext.SaveChangesAsync();

        return true;
    }

    // READ ALL
    public async Task<List<EventInventory>> GetAllInventoriesAsync()
    {
        return await _dbContext.EventInventories
            .AsNoTracking()
            .ToListAsync();
    }

    // READ BY EVENT ID
    public async Task<EventInventory?> GetInventoryByEventIdAsync(
        Guid eventId)
    {
        return await _dbContext.EventInventories
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.EventId == eventId);
    }

    // UPDATE CAPACITY
    public async Task<bool> UpdateInventoryCapacityAsync(
        Guid eventId,
        int newCapacity)
    {
        var inventory = await _dbContext.EventInventories
            .FirstOrDefaultAsync(i => i.EventId == eventId);

        if (inventory == null)
            return false;

        // Already allocated seats cannot be removed.
        var allocatedSeats =
            inventory.ReservedSeats + inventory.ConfirmedSeats;

        if (newCapacity < allocatedSeats)
            return false;

        inventory.TotalCapacity = newCapacity;

        // Recalculate available seats.
        inventory.AvailableSeats = newCapacity - allocatedSeats;

        inventory.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();

        return true;
    }

    // DELETE
    public async Task<bool> DeleteInventoryAsync(Guid eventId)
    {
        var inventory = await _dbContext.EventInventories
            .FirstOrDefaultAsync(i => i.EventId == eventId);

        if (inventory == null)
            return false;

        // Don't delete inventory containing allocated seats.
        if (inventory.ReservedSeats > 0 ||
            inventory.ConfirmedSeats > 0)
            return false;

        _dbContext.EventInventories.Remove(inventory);

        await _dbContext.SaveChangesAsync();

        return true;
    }
}
