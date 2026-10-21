
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PlacementManagement.Application.DTOs;
using PlacementManagement.Application.Interfaces.Services;
using System.Security.Claims;

namespace PlacementManagement.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class JobApplicationsController : ControllerBase
{
    private readonly IJobApplicationService _service;

    public JobApplicationsController(
        IJobApplicationService service)
    {
        _service = service;
    }

    [HttpPost("apply")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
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
            var applicationId = await _service.ApplyForJobAsync(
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
        catch (HttpRequestException)
        {
            return StatusCode(StatusCodes.Status502BadGateway, new
            {
                message = "Unable to retrieve student details from Student Management API."
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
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
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllApplications()
        {
        try
        {
            var applications =
                await _service.GetAllApplicationsAsync();

            return Ok(applications);
        }
        catch (Exception)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new
                {
                    message = "Unable to retrieve job applications."
                });
        }
    }
}
