
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PlacementManagement.Application.DTOs;
using PlacementManagement.Application.Interfaces;

namespace PlacementManagement.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class JobVacanciesController : ControllerBase
{
    private readonly IJobVacancyRepository _repository;

    public JobVacanciesController(IJobVacancyRepository repository)
    {
        _repository = repository;
    }

    // Get all open job vacancies
    [HttpGet("open")]
    public async Task<IActionResult> GetOpenJobVacancies()
    {
        var jobs = await _repository.GetOpenJobVacanciesAsync();

        return Ok(jobs);
    }

    // Create a new job vacancy
    [HttpPost]
    public async Task<IActionResult> CreateJobVacancy(
        [FromBody] CreateJobVacancyDto dto)
    {
        try
        {
            var job = await _repository.CreateJobVacancyAsync(dto);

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
