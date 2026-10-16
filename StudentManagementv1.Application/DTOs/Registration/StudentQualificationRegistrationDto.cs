namespace StudentManagementv1.Application.DTOs.Registration
{
    public class StudentQualificationRegistrationDto
    {
        public int StudentId { get; set; }

        public string Qualification { get; set; } = string.Empty;

        public string? University { get; set; }

        public int? PassingYear { get; set; }

        public string? Medium { get; set; }

        public double? Percentage { get; set; }
    }
}