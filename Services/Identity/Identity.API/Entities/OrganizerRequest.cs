namespace Identity.API.Entities;
public class OrganizerRequest
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string Status { get; set; } = "PENDING";

    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ReviewedAt { get; set; }

    public Guid? ReviewedByUserId { get; set; }

    public string? ReviewNotes { get; set; }
    public User User { get; set; } = null!;
}