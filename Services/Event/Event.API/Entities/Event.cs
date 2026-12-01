
namespace Event.API.Entities;

public class Event
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public Guid OrganizerId { get; set; }

    public int Capacity { get; set; }

    public decimal TicketPrice { get; set; }

    public string Venue { get; set; } = string.Empty;

    public string Status { get; set; } = "DRAFT";
}
