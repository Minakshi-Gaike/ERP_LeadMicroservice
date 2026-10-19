using PlacementManagement.Application.DTOs;

namespace PlacementManagement.Application.Interfaces.Services;

public interface IJobVacancyService
{
    Task<List<JobVacancyResponseDto>> GetOpenJobVacanciesAsync();

    Task<JobVacancyResponseDto> CreateJobVacancyAsync(
        CreateJobVacancyDto dto);
}