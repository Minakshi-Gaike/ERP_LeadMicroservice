namespace StudentManagementv1.Application.DTOs.Registration
{
    public class StudentRegistrationDataDto
    {
        public int StudentId { get; set; }

        public DateTime RegistrationDate { get; set; }

        public double? Discount { get; set; }

        public string? CurrentStatus { get; set; }

        public int CourseId { get; set; }

        public int? LeadId { get; set; }

        public string RegistrationCode { get; set; } = string.Empty;
    }
}