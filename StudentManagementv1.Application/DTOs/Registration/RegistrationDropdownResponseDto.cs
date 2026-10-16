using StudentManagementv1.Application.DTOs.Branch;
using StudentManagementv1.Application.DTOs.Course;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagementv1.Application.DTOs.Registration
{
    public class RegistrationDropdownResponseDto
    {
        public List<BranchDto> Branches { get; set; } = new();
        public List<CourseDto> Courses { get; set; } = new();
    }
}
