using StudentManagementv1.Application.DTOs.Authentication;

namespace StudentManagementv1.Application.Interfaces.Authentication
{
    public interface IStudentLoginService
    {
        Task<StudentLoginResponseDto> LoginAsync(StudentLoginRequestDto request);
    }
}