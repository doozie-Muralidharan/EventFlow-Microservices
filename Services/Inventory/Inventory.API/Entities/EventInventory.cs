namespace Inventory.API.Entities;

public class EventInventory
{
    public Guid Id { get; set; }
    public Guid EventId { get; set; }
    public int TotalCapacity { get; set; }
    public int AvailableSeats { get; set; }
    public int ReservedSeats { get; set; } = 0;
    public int ConfirmedSeats { get; set; } = 0;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}