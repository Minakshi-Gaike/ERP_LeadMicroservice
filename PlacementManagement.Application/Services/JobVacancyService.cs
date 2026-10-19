using PlacementManagement.Application.DTOs;
using PlacementManagement.Application.Interfaces.Repositories;
using PlacementManagement.Application.Interfaces.Services;

namespace PlacementManagement.Application.Services;

public class JobVacancyService : IJobVacancyService
{
    private readonly IJobVacancyRepository _repository;

    public JobVacancyService(IJobVacancyRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<JobVacancyResponseDto>>
        GetOpenJobVacanciesAsync()
    {
        return await _repository.GetOpenJobVacanciesAsync();
    }

    public async Task<JobVacancyResponseDto> CreateJobVacancyAsync(
        CreateJobVacancyDto dto)
    {
        return await _repository.CreateJobVacancyAsync(dto);
    }
}