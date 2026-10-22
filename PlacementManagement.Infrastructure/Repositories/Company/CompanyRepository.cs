
using Microsoft.EntityFrameworkCore;
using PlacementManagement.Application.DTOs;
using PlacementManagement.Application.Interfaces.Repositories.company;
using PlacementManagement.Domain.Entities;
using PlacementManagement.Infrastructure.Persistence;

namespace PlacementManagement.Infrastructure.Repositories;

public class CompanyRepository : ICompanyRepository
{
    private readonly ApplicationDbContext _context;

    public CompanyRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Company> CreateCompanyAsync(
        CreateCompanyRequestDto dto)
    {
        var companies = await _context.Companies
            .FromSqlInterpolated($@"
                EXEC erpsystem.sp_InsertCompany
                    @CompanyName = {dto.CompanyName},
                    @Description = {dto.Description},
                    @Website = {dto.Website},
                    @ContactPersonName = {dto.ContactPersonName},
                    @ContactPersonRole = {dto.ContactPersonRole},
                    @ContactEmail = {dto.ContactEmail},
                    @ContactNumber = {dto.ContactNumber}")
            .AsNoTracking()
            .ToListAsync();

        var company = companies.FirstOrDefault();

        if (company == null)
        {
            throw new InvalidOperationException(
                "Company was not returned after insertion.");
        }

        return company;
    }
}
