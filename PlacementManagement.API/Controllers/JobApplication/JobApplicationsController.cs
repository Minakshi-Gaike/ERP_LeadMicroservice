
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PlacementManagement.Application.DTOs;
using PlacementManagement.Application.Interfaces.Services;
using System.Security.Claims;

namespace PlacementManagement.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class JobApplicationsController : ControllerBase
{
    private readonly IJobApplicationService _service;

    public JobApplicationsController(IJobApplicationService service)
    {
        _service = service;
    }

    // STUDENT: Apply for a job
    [Authorize(Roles = "Student")]
    [HttpPost("apply")]
    public async Task<IActionResult> ApplyForJob(
        [FromBody] ApplyJobRequestDto dto)
    {
        var aspNetUserId =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(aspNetUserId))
        {
            return Unauthorized(new
            {
                message = "Student login token does not contain a valid user ID."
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
            return StatusCode(
                StatusCodes.Status502BadGateway,
                new
                {
                    message = "Unable to retrieve student details from Student Management API."
                });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (SqlException ex) when (
            ex.Number == 50001 ||
            ex.Number == 50002 ||
            ex.Number == 50003)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // HR: View all job applications
    [Authorize(Roles = "HR")]
    [HttpGet("Getall")]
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

    // HR: Update application status and remarks
    [Authorize(Roles = "HR")]
    [HttpPut("{applicationId:int}/status")]
    public async Task<IActionResult> UpdateJobApplicationStatus(
        int applicationId,
        [FromBody] UpdateJobApplicationStatusDto dto)
    {
        try
        {
            var result =
                await _service.UpdateJobApplicationStatusAsync(
                    applicationId,
                    dto.ApplicationStatus,
                    dto.Remarks);

            if (result == null)
            {
                return NotFound(new
                {
                    message = "Job application not found."
                });
            }

            return Ok(new
            {
                message = "Job application status updated successfully.",
                application = result
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (SqlException ex) when (
            ex.Number == 50003 ||
            ex.Number == 50004)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // STUDENT: View only their own applications
    [Authorize(Roles = "Student")]
    [HttpGet("my-applications")]
    public async Task<IActionResult> GetMyApplications()
    {
        var aspNetUserId =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(aspNetUserId))
        {
            return Unauthorized(new
            {
                message = "Student login token does not contain a valid user ID."
            });
        }

        var applications =
            await _service.GetStudentJobApplicationsAsync(
                aspNetUserId);

        return Ok(applications);
    }
}
