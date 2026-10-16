
using Microsoft.EntityFrameworkCore;
using PlacementManagement.Application.Interfaces;
using PlacementManagement.Domain.Entities;
using PlacementManagement.Infrastructure.Persistence;

namespace PlacementManagement.Infrastructure.Repositories;

public class JobVacancyRepository : IJobVacancyRepository
{
    private readonly ApplicationDbContext _context;

    public JobVacancyRepository(ApplicationDbContext context)
    {
        _context = context;
    }


    public async Task<List<JobVacancy>> GetOpenJobVacanciesAsync()
    {
        return await _context.JobVacancies
            .FromSqlRaw("EXEC erpsystem.sp_GetOpenJobVacancies")
            .AsNoTracking()
            .ToListAsync();
    }

}
