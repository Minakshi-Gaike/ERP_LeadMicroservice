namespace PlacementManagement.Application.DTOs;

public class JobVacancyResponseDto
{
    public int JobId { get; set; }

    public int CompanyId { get; set; }

    public string? CompanyName { get; set; }
    public string? Website { get; set; }

    public string JobTitle { get; set; } = string.Empty;

    public string JobDescription { get; set; } = string.Empty;

    public string? EligibilityCriteria { get; set; }

    public string? MinimumQualification { get; set; }

    public string? ExperienceRequired { get; set; }

    public string? Package { get; set; }

    public string? Location { get; set; }

    public DateTime? ApplicationDeadline { get; set; }

    public bool IsHiring { get; set; }
}