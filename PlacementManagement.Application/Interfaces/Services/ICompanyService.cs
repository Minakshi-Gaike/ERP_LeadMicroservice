using PlacementManagement.Application.DTOs;

namespace PlacementManagement.Application.Interfaces;

public interface ICompanyService
{
    Task<CompanyResponseDto> CreateCompanyAsync(
        CreateCompanyRequestDto dto);
}