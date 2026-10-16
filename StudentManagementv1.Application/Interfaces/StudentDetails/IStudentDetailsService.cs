using StudentManagementv1.Application.DTOs.StudentDetails;

namespace StudentManagementv1.Application.Interfaces.StudentDetails
{
    public interface IStudentDetailsService
    {
        Task<List<StudentDetailsResponseDto>> GetAllAsync();
        Task<StudentDetailsResponseDto> GetByIdAsync(int studentId);
        Task<StudentDetailsResponseDto> UpdateAsync(int studentId,
            UpdateStudentDetailsDto request);
        Task DeleteAsync(int studentId);
        Task<StudentDetailsResponseDto> RestoreAsync(int studentId);
    }

}
