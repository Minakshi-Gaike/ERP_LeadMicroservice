using PlacementManagement.Application.DTOs;

namespace PlacementManagement.Application.Interfaces.Services;

public interface IStudentManagementClient
{
    Task<StudentRegistrationApiResponseDto?> GetRegistrationByIdAsync(
        int registrationId);
}