using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagementv1.Application.DTOs.StudentQualification
{
    public class UpdateStudentQualificationDto
    {
        public int? StudentId { get; set; }
        public string? Qualification { get; set; }
        public int? PassingYear { get; set; }
        public string? University { get; set; }
        public string? Medium { get; set; }
        public double? Percentage { get; set; }
    }
}
