
using PlacementManagement.Domain.Entities;

namespace PlacementManagement.Application.Interfaces;

public interface IJobVacancyRepository
{
    Task<List<JobVacancy>> GetOpenJobVacanciesAsync();
}
