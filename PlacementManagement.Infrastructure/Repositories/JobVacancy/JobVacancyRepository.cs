
using Microsoft.EntityFrameworkCore;
using PlacementManagement.Application.DTOs;
using PlacementManagement.Application.Interfaces.Repositories;
using PlacementManagement.Domain.Entities;
using PlacementManagement.Infrastructure.Persistence;

namespace PlacementManagement.Infrastructure.Repositories.JobVacancy;

public class JobVacancyRepository : IJobVacancyRepository
{
    private readonly ApplicationDbContext _context;

    public JobVacancyRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<JobVacancyResponseDto>> GetOpenJobVacanciesAsync()
    {
        var jobs = await _context.JobVacancies
            .FromSqlRaw("EXEC erpsystem.sp_GetOpenJobVacancies")
            .AsNoTracking()
            .ToListAsync();

        return jobs.Select(j => new JobVacancyResponseDto
        {
            JobId = j.JobId,
            CompanyId = j.CompanyId,
            CompanyName = j.CompanyName,
            Website = j.Website,
            JobTitle = j.JobTitle,
            JobDescription = j.JobDescription,
            EligibilityCriteria = j.EligibilityCriteria,
            MinimumQualification = j.MinimumQualification,
            ExperienceRequired = j.ExperienceRequired,
            Package = j.Package,
            Location = j.Location,
            ApplicationDeadline = j.ApplicationDeadline,
            IsHiring = j.IsHiring
        }).ToList();
    }

    public async Task<JobVacancyResponseDto> CreateJobVacancyAsync(
        CreateJobVacancyDto dto)
    {
        var jobs = await _context.JobVacancies
            .FromSqlInterpolated($@"
                EXEC erpsystem.sp_InsertJobVacancy
                    @CompanyId = {dto.CompanyId},
                    @JobTitle = {dto.JobTitle},
                    @JobDescription = {dto.JobDescription},
                    @EligibilityCriteria = {dto.EligibilityCriteria},
                    @MinimumQualification = {dto.MinimumQualification},
                    @ExperienceRequired = {dto.ExperienceRequired},
                    @Package = {dto.Package},
                    @Location = {dto.Location},
                    @ApplicationDeadline = {dto.ApplicationDeadline}")
            .AsNoTracking()
            .ToListAsync();

        var job = jobs.First();

        return new JobVacancyResponseDto
        {
            JobId = job.JobId,
            CompanyId = job.CompanyId,
            CompanyName = job.CompanyName,
            Website = job.Website,
            JobTitle = job.JobTitle,
            JobDescription = job.JobDescription,
            EligibilityCriteria = job.EligibilityCriteria,
            MinimumQualification = job.MinimumQualification,
            ExperienceRequired = job.ExperienceRequired,
            Package = job.Package,
            Location = job.Location,
            ApplicationDeadline = job.ApplicationDeadline,
            IsHiring = job.IsHiring
        };
    }
}
