
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

    [HttpGet("open")]
    public async Task<IActionResult> GetOpenJobVacancies()
    {
        var jobs = await _repository.GetOpenJobVacanciesAsync();

        return Ok(jobs);
    }
}
