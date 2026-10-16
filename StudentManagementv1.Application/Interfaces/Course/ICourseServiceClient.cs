using StudentManagementv1.Application.DTOs.Course;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagementv1.Application.Interfaces.Course
{
    public interface ICourseServiceClient
    {
        Task<List<CourseDto>> GetAllCoursesAsync();
        Task<CourseDto?> GetCourseByIdAsync(int courseId);
    }
}
