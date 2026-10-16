using StudentManagementv1.Application.DTOs.StudentQualification;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagementv1.Application.Interfaces.StudentQualification
{
    public interface IStudentQualificationService
    {
        Task<List<StudentQualificationResponseDto>> GetAllAsync();

        Task<StudentQualificationResponseDto> GetByIdAsync(int qualificationId);

        Task<StudentQualificationResponseDto> UpdateAsync(int qualificationId,
            UpdateStudentQualificationDto request);

        Task DeleteAsync(int qualificationId);

        Task<StudentQualificationResponseDto> RestoreAsync(int qualificationId);
    }
}
