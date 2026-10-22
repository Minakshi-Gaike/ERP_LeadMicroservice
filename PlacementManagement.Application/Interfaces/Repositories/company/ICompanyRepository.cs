using PlacementManagement.Application.DTOs;
using PlacementManagement.Domain.Entities;

namespace PlacementManagement.Application.Interfaces.Repositories.company;

public interface ICompanyRepository
{
    Task<Company> CreateCompanyAsync(CreateCompanyRequestDto dto);
}
