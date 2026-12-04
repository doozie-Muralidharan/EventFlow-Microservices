using Inventory.API.Contracts;
using Inventory.API.Entities;

namespace Inventory.API.Services.Interfaces;

public interface IInventoryService
{
    Task<bool> CreateInventoryAsync(CreateInventoryRequest request);
    Task<List<EventInventory>> GetAllInventoriesAsync();

    Task<EventInventory?> GetInventoryByEventIdAsync(Guid eventId);

    Task<bool> UpdateInventoryCapacityAsync(Guid eventId, int newCapacity);

    Task<bool> DeleteInventoryAsync(Guid eventId);
}