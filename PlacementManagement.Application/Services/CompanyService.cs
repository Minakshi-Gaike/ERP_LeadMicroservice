using PlacementManagement.Application.DTOs;
using PlacementManagement.Application.Interfaces;
using PlacementManagement.Application.Interfaces.Repositories.company;

namespace PlacementManagement.Application.Services;

public class CompanyService : ICompanyService
{
    private readonly ICompanyRepository _repository;

    public CompanyService(ICompanyRepository repository)
    {
        _repository = repository;
    }

    public async Task<CompanyResponseDto> CreateCompanyAsync(
        CreateCompanyRequestDto dto)
    {
        var company = await _repository.CreateCompanyAsync(dto);

        return new CompanyResponseDto
        {
            CompanyId = company.CompanyId,
            CompanyName = company.CompanyName,
            Description = company.Description,
            Website = company.Website,
            ContactPersonName = company.ContactPersonName,
            ContactPersonRole = company.ContactPersonRole,
            ContactEmail = company.ContactEmail,
            ContactNumber = company.ContactNumber,
            IsActive = company.IsActive,
            IsHiring = company.IsHiring,
            CreatedAt = company.CreatedAt
        };
    }
}