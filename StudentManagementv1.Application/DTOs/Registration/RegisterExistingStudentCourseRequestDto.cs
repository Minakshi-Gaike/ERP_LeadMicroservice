
using System.ComponentModel.DataAnnotations;

namespace StudentManagementv1.Application.DTOs.Registration
{
    public class RegisterExistingStudentCourseRequestDto
    {
        [Required]
        [Range(1, int.MaxValue,
            ErrorMessage = "Please select a valid student.")]
        public int StudentId { get; set; }

        [Required]
        [Range(1, int.MaxValue,
            ErrorMessage = "Please select a valid course.")]
        public int CourseId { get; set; }

        [Range(0, double.MaxValue,
            ErrorMessage = "Discount cannot be negative.")]
        public double Discount { get; set; } = 0;

        [Range(0, double.MaxValue,
            ErrorMessage = "Payment amount cannot be negative.")]
        public double PaymentAmount { get; set; }

        public DateTime? PaymentDate { get; set; }

        public string? PaymentMode { get; set; }

        public string? PaymentDescription { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int LeadId { get; set; }

    }
}
