using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PlacementManagement.Application.DTOs;
using PlacementManagement.Application.Interfaces;

namespace PlacementManagement.API.Controllers;

[Authorize(Roles = "HR")]
[ApiController]
[Route("api/[controller]")]
public class CompaniesController : ControllerBase
{
    private readonly ICompanyService _service;

    public CompaniesController(ICompanyService service)
    {
        _service = service;
    }

    // Create a new company
    [HttpPost("AddCompany")]
    public async Task<IActionResult> CreateCompany(
        [FromBody] CreateCompanyRequestDto dto)
    {
        try
        {
            var response = await _service.CreateCompanyAsync(dto);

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