using System.ComponentModel.DataAnnotations;

namespace Identity.API.Contracts;

public class RejectOrganizerRequest
{
    [Required]
    [StringLength(500, MinimumLength = 5)]
    public string ReviewNotes { get; set; } = string.Empty;
}