namespace Inventory.API.Entities;

public class Reservation
{
    public Guid Id { get; set; }
    public Guid EventId { get; set; }
    public Guid BookingId { get; set; }
    public int Quantity { get; set; }
    public ReservationStatus Status { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; }
}