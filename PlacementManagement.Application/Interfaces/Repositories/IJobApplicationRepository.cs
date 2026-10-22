
using PlacementManagement.Application.DTOs;

namespace PlacementManagement.Application.Interfaces.Repositories;

public interface IJobApplicationRepository
{
    Task<int> ApplyForJobAsync(string aspNetUserId, ApplyJobRequestDto dto);

    Task<List<JobApplicationResponseDto>> GetAllApplicationsAsync();

    Task<int> GetRegistrationIdByUserIdAsync(string aspNetUserId);

    Task<JobApplicationResponseDto?> UpdateJobApplicationStatusAsync(
       int applicationId,
       string applicationStatus,
       string? remarks);

    Task<List<JobApplicationResponseDto>> GetStudentJobApplicationsAsync(
    string aspNetUserId);
}
