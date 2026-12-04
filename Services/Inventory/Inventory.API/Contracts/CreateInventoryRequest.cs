using System.ComponentModel.DataAnnotations;

namespace Inventory.API.Contracts;

public class CreateInventoryRequest
{
    public Guid EventId { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (EventId == Guid.Empty)
        {
            yield return new ValidationResult(
                "EventId is required.",
                new[] { nameof(EventId) });
        }
    }
    [Range(1, 100000, ErrorMessage = "TotalCapacity must be between 1 and 100000.")]
    public int TotalCapacity { get; set; }
}