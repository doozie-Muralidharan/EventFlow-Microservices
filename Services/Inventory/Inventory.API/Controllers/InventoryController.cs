
using Inventory.API.Contracts;
using Inventory.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers;

[ApiController]
[Route("api/inventory")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    // CREATE
    [HttpPost]
    public async Task<IActionResult> CreateInventory(
        [FromBody] CreateInventoryRequest request)
    {
        var result = await _inventoryService.CreateInventoryAsync(request);

        if (!result)
        {
            return Conflict(new
            {
                message = $"Inventory for event {request.EventId} already exists."
            });
        }

        return StatusCode(StatusCodes.Status201Created, new
        {
            message = "Inventory created successfully.",
            eventId = request.EventId
        });
    }

    // READ ALL
    [HttpGet]
    public async Task<IActionResult> GetAllInventories()
    {
        var inventories = await _inventoryService.GetAllInventoriesAsync();

        return Ok(inventories);
    }

    // READ BY EVENT ID
    [HttpGet("events/{eventId:guid}")]
    public async Task<IActionResult> GetInventoryByEventId(Guid eventId)
    {
        var inventory =
            await _inventoryService.GetInventoryByEventIdAsync(eventId);

        if (inventory == null)
        {
            return NotFound(new
            {
                message = "Inventory not found."
            });
        }

        return Ok(inventory);
    }

    // UPDATE CAPACITY
    [HttpPut("events/{eventId:guid}")]
    public async Task<IActionResult> UpdateInventoryCapacity(
        Guid eventId,
        [FromBody] UpdateInventoryCapacityRequest request)
    {
        var existingInventory =
            await _inventoryService.GetInventoryByEventIdAsync(eventId);

        if (existingInventory == null)
        {
            return NotFound(new
            {
                message = "Inventory not found."
            });
        }

        var result = await _inventoryService.UpdateInventoryCapacityAsync(
            eventId,
            request.TotalCapacity);

        if (!result)
        {
            return Conflict(new
            {
                message = "Capacity cannot be lower than the number of reserved and confirmed seats."
            });
        }

        return Ok(new
        {
            message = "Inventory capacity updated successfully.",
            eventId,
            totalCapacity = request.TotalCapacity
        });
    }

    // DELETE
    [HttpDelete("events/{eventId:guid}")]
    public async Task<IActionResult> DeleteInventory(Guid eventId)
    {
        var existingInventory =
            await _inventoryService.GetInventoryByEventIdAsync(eventId);

        if (existingInventory == null)
        {
            return NotFound(new
            {
                message = "Inventory not found."
            });
        }

        var result = await _inventoryService.DeleteInventoryAsync(eventId);

        if (!result)
        {
            return Conflict(new
            {
                message = "Cannot delete inventory while seats are reserved or confirmed."
            });
        }

        return Ok(new
        {
            message = "Inventory deleted successfully.",
            eventId
        });
    }
}
