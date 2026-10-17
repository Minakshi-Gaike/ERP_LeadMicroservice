
using PlacementManagement.Application.DTOs;

namespace PlacementManagement.Application.Interfaces;

public interface IJobVacancyRepository
{
    Task<List<JobVacancyResponseDto>> GetOpenJobVacanciesAsync();

    Task<JobVacancyResponseDto> CreateJobVacancyAsync(
        CreateJobVacancyDto dto);
}
