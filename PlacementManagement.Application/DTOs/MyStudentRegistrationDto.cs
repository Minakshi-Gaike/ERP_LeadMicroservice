namespace PlacementManagement.Application.DTOs;

public class MyStudentRegistrationDto
{
    public int StudentRegistrationId { get; set; }

    public int StudentId { get; set; }

    public string? StudentName { get; set; }

    public int CourseId { get; set; }

    public string? CourseName { get; set; }

    public string? RegistrationStatus { get; set; }
}