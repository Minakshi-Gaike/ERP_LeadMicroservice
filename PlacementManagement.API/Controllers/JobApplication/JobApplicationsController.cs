
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PlacementManagement.Application.DTOs;
using PlacementManagement.Application.Interfaces;
using System.Security.Claims;

namespace PlacementManagement.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class JobApplicationsController : ControllerBase
{
    private readonly IJobApplicationRepository _repository;

    public JobApplicationsController(
        IJobApplicationRepository repository)
    {
        _repository = repository;
    }

    [HttpPost("apply")]
    public async Task<IActionResult> ApplyForJob(
        [FromBody] ApplyJobRequestDto dto)
    {
        var aspNetUserId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(aspNetUserId))
        {
            return Unauthorized(new
            {
                message = "User ID was not found in the authentication token."
            });
        }

        try
        {
            var applicationId = await _repository.ApplyForJobAsync(
                aspNetUserId,
                dto);

            return StatusCode(StatusCodes.Status201Created, new
            {
                message = "Job application submitted successfully.",
                applicationId,
                jobId = dto.JobId,
                applicationStatus = "Applied"
            });
        }
        catch (SqlException ex) when (
            ex.Number == 50001 ||
            ex.Number == 50002 ||
            ex.Number == 50003)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }
}
