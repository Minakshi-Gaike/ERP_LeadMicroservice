using PlacementManagement.Application.DTOs;

namespace PlacementManagement.Application.Interfaces.Services;

public interface IJobApplicationService
{
    Task<int> ApplyForJobAsync(
        string aspNetUserId,
        ApplyJobRequestDto dto);

    Task<List<JobApplicationResponseDto>> GetAllApplicationsAsync();

    Task<JobApplicationResponseDto?> UpdateJobApplicationStatusAsync(
       int applicationId,
       string applicationStatus,
 
       string? remarks);



    Task<List<JobApplicationResponseDto>> GetStudentJobApplicationsAsync(
        string aspNetUserId);

}