using StudentManagementv1.Application.DTOs.Registration;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagementv1.Application.Interfaces.Registration
{
    public interface IStudentRegistrationService
    {
        Task<RegisterStudentResponseDto> RegisterStudentAsync(RegisterStudentRequestDto request);

        Task<List<StudentRegistrationResponseDto>> GetAllAsync();

        Task<StudentRegistrationResponseDto> GetByIdAsync(int studentId);

        Task<CourseFeesResponseDto> GetCourseFeesAsync(int courseId,decimal discount = 0);
        Task<RegisterExistingStudentCourseResponseDto> RegisterExistingStudentCourseAsync(
            RegisterExistingStudentCourseRequestDto request);

    }
}
