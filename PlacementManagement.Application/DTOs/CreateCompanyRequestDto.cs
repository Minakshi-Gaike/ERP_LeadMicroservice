
using System.ComponentModel.DataAnnotations;

namespace PlacementManagement.Application.DTOs;

public class CreateCompanyRequestDto
{
    [Required(ErrorMessage = "Company name is required.")]
    [StringLength(200)]
    public string CompanyName { get; set; } = string.Empty;

    public string? Description { get; set; }

    [StringLength(500)]
    public string? Website { get; set; }

    [StringLength(150)]
    public string? ContactPersonName { get; set; }

    [StringLength(100)]
    public string? ContactPersonRole { get; set; }

    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(200)]
    public string? ContactEmail { get; set; }

    [Phone(ErrorMessage = "Please enter a valid contact number.")]
    [StringLength(20)]
    public string? ContactNumber { get; set; }
}
