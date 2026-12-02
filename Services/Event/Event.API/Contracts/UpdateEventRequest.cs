using System.ComponentModel.DataAnnotations;

namespace Event.API.Contracts;

public class UpdateEventRequest : IValidatableObject
{
    [Required]
    [StringLength(150, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [Required]
    public string Venue { get; set; } = string.Empty;

    [Range(1, 100000)]
    public int Capacity { get; set; }

    [Range(typeof(decimal), "0", "10000000")]
    public decimal TicketPrice { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate >= EndDate)
        {
            yield return new ValidationResult(
                "Start date must be earlier than end date.",
                new[] { nameof(StartDate), nameof(EndDate) });
        }
    }
}