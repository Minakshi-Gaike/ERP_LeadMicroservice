
namespace PlacementManagement.Domain.Entities;

public class JobApplication
{
    public int ApplicationId { get; set; }

    public int StudentRegistrationId { get; set; }

    public int JobId { get; set; }

    public DateTime AppliedAt { get; set; }

    public string ApplicationStatus { get; set; } = "Applied";

    public string? Remarks { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public JobVacancy? JobVacancy { get; set; }
}
