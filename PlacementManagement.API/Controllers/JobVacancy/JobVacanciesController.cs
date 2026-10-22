
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PlacementManagement.Application.DTOs;
using PlacementManagement.Application.Interfaces.Services;

namespace PlacementManagement.API.Controllers;

[ApiController]
//[Authorize]
[Route("api/[controller]")]
public class JobVacanciesController : ControllerBase
{
    private readonly IJobVacancyService _service;

    public JobVacanciesController(IJobVacancyService service)
    {
        _service = service;
    }

    // Get all open job vacancies
    [Authorize(Roles = "Student,HR")]
    [HttpGet("GetOpenVacancies")]
    public async Task<IActionResult> GetOpenJobVacancies()
    {
        var jobs = await _service.GetOpenJobVacanciesAsync();

        return Ok(jobs);
    }

    // Create a new job vacancy
    [Authorize(Roles = "HR")]
    [HttpPost("AddJobVacancies")]
    public async Task<IActionResult> CreateJobVacancy(
        [FromBody] CreateJobVacancyDto dto)
    {
        try
        {
            var job = await _service.CreateJobVacancyAsync(dto);

            return CreatedAtAction(
                nameof(GetOpenJobVacancies),
                new { },
                new
                {
                    message = "Job vacancy created successfully.",
                    data = job
                });
        }
        catch (SqlException ex) when (
            ex.Number == 50001 || ex.Number == 50002)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
