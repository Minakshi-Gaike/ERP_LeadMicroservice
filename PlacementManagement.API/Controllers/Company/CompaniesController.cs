
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PlacementManagement.Application.DTOs;
using PlacementManagement.Application.Interfaces;

namespace PlacementManagement.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class CompaniesController : ControllerBase
{
    private readonly ICompanyRepository _repository;

    public CompaniesController(ICompanyRepository repository)
    {
        _repository = repository;
    }

    // Create a new company
    [HttpPost]
    public async Task<IActionResult> CreateCompany(
        [FromBody] CreateCompanyRequestDto dto)
    {
        try
        {
            var company = await _repository.CreateCompanyAsync(dto);

            var response = new CompanyResponseDto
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

            return StatusCode(201, new
            {
                message = "Company created successfully.",
                data = response
            });
        }
        catch (SqlException ex) when (
            ex.Number == 50001 || ex.Number == 50002)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
