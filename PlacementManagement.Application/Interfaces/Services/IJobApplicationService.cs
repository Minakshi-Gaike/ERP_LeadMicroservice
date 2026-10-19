using PlacementManagement.Application.DTOs;

namespace PlacementManagement.Application.Interfaces.Services;

public interface IJobApplicationService
{
    Task<int> ApplyForJobAsync(
        string aspNetUserId,
        ApplyJobRequestDto dto);

    Task<List<JobApplicationResponseDto>> GetAllApplicationsAsync();
}