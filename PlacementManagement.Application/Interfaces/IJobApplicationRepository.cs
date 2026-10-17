
using PlacementManagement.Application.DTOs;

namespace PlacementManagement.Application.Interfaces;

public interface IJobApplicationRepository
{
    Task<int> ApplyForJobAsync(
        string aspNetUserId,
        ApplyJobRequestDto dto);

    Task<List<JobApplicationResponseDto>> GetAllApplicationsAsync();
}
