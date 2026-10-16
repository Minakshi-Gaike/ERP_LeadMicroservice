using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagementv1.Application.DTOs.Course
{
    public class CourseDto
    {
        public int CourseId { get; set; }

        public string? CourseName { get; set; }

        public decimal? FeesAmount { get; set; }

        public DateTime? FeesChangeDate { get; set; }

        public int? InstallmentPercentage { get; set; }
    }
}
