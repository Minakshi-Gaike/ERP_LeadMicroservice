
using System.ComponentModel.DataAnnotations;

namespace PlacementManagement.Application.DTOs;

public class UpdateJobApplicationStatusDto
{
    [Required]
    [RegularExpression(
        "^(Applied|Shortlisted|Rejected|Selected)$",
        ErrorMessage = "Status must be Applied, Shortlisted, Rejected, or Selected.")]
    public string ApplicationStatus { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Remarks { get; set; }
}
