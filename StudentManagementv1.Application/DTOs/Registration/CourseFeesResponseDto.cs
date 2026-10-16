
namespace StudentManagementv1.Application.DTOs.Registration
{
    public class CourseFeesResponseDto
    {
        public int CourseId { get; set; }

        public string? CourseName { get; set; }

        public decimal ActualFees { get; set; }

        public decimal Discount { get; set; }

        public decimal FinalFees { get; set; }
    }
}
