
using System.ComponentModel.DataAnnotations;

namespace PlacementManagement.Application.DTOs;

public class CreateJobVacancyDto
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid company.")]
    public int CompanyId { get; set; }

    [Required]
    [StringLength(200)]
    public string JobTitle { get; set; } = string.Empty;

    [Required]
    public string JobDescription { get; set; } = string.Empty;

    public string? EligibilityCriteria { get; set; }

    [StringLength(200)]
    public string? MinimumQualification { get; set; }

    [StringLength(100)]
    public string? ExperienceRequired { get; set; }

    [StringLength(100)]
    public string? Package { get; set; }

    [StringLength(200)]
    public string? Location { get; set; }

    public DateTime? ApplicationDeadline { get; set; }
}
