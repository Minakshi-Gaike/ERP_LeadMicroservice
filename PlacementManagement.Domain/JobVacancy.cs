
namespace PlacementManagement.Domain.Entities;

public class JobVacancy
{
    public int JobId { get; set; }

    public int CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string? Website { get; set; }

    public string JobTitle { get; set; } = string.Empty;

    public string? JobDescription { get; set; }

    public string? EligibilityCriteria { get; set; }

    public string? MinimumQualification { get; set; }

    public string? ExperienceRequired { get; set; }

    public string? Package { get; set; }

    public string? Location { get; set; }

    public DateTime? ApplicationDeadline { get; set; }

    public bool IsHiring { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public Company? Company { get; set; }
}
