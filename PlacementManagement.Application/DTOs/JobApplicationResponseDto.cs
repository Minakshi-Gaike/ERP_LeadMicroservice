
namespace PlacementManagement.Application.DTOs;

public class JobApplicationResponseDto
{
    public int ApplicationId { get; set; }

    public int StudentRegistrationId { get; set; }

    public int StudentId { get; set; }

    public string? StudentName { get; set; }

    public string? StudentEmail { get; set; }

    public string? StudentMobile { get; set; }

    public int JobId { get; set; }

    public string? JobTitle { get; set; }

    public string? CompanyName { get; set; }

    public string? CourseName { get; set; }

    public DateTime AppliedAt { get; set; }

    public string? ApplicationStatus { get; set; }

    public string? Remarks { get; set; }
}
