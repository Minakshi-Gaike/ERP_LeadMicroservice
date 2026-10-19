
namespace PlacementManagement.Application.DTOs;

public class StudentRegistrationApiResponseDto
{
    public int RegistrationId { get; set; }

    public int StudentId { get; set; }

    public string? StudentName { get; set; }

    public string? LastName { get; set; }

    public DateTime RegistrationDate { get; set; }

    public decimal Discount { get; set; }

    public string? CurrentStatus { get; set; }

    public int CourseId { get; set; }

    public string? CourseName { get; set; }

    public int LeadId { get; set; }

    public string? RegistrationCode { get; set; }
}
