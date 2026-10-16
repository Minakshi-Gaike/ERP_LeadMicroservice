
namespace StudentManagementv1.Application.DTOs.Registration
{
    public class RegisterExistingStudentCourseResponseDto
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public int? RegistrationId { get; set; }
        public decimal? ActualFees { get; set; }
        public decimal? Discount { get; set; }
        public decimal? FinalFees { get; set; }
        public decimal? PaidAmount { get; set; }
        public decimal? RemainingBalance { get; set; }
    }
}
