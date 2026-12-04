using System.ComponentModel.DataAnnotations;

namespace Inventory.API.Contracts;

public class UpdateInventoryCapacityRequest
{
    [Range(1, 100000,
        ErrorMessage = "Capacity must be between 1 and 100000.")]
    public int TotalCapacity { get; set; }
}