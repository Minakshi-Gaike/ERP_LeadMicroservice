
using LeadManagement.Application.DTOs.LeadSource;
using LeadManagement.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeadManagement.API.Controllers
{
    [Authorize(Roles = "Counsellor,Super User")]
    [Route("api/[controller]")]
    [ApiController]
    public class LeadSourceController : ControllerBase
    {
        private readonly ILeadSourceService _leadSourceService;

        public LeadSourceController(
            ILeadSourceService leadSourceService)
        {
            _leadSourceService = leadSourceService;
        }

        // GET ALL
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var sources = await _leadSourceService.GetAllAsync();

            return Ok(new
            {
                statusCode = 200,
                message = "Lead sources retrieved successfully.",
                data = sources
            });
        }

        // GET BY ID
        [HttpGet("GetById/{sourceId:int}")]
        public async Task<IActionResult> GetById(int sourceId)
        {
            if (sourceId <= 0)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = "Invalid source ID."
                });
            }

            var source = await _leadSourceService.GetByIdAsync(sourceId);

            if (source == null)
            {
                return NotFound(new
                {
                    statusCode = 404,
                    message = "Lead source not found."
                });
            }

            return Ok(new
            {
                statusCode = 200,
                message = "Lead source retrieved successfully.",
                data = source
            });
        }

        // CREATE
        [HttpPost("Create")]
        public async Task<IActionResult> Create(
            [FromBody] CreateLeadSourceDto source)
        {
            var sourceId = await _leadSourceService.CreateAsync(source);

            return StatusCode(201, new
            {
                statusCode = 201,
                message = "Lead source created successfully.",
                sourceId = sourceId
            });
        }

        // UPDATE
        [HttpPut("Update/{sourceId:int}")]
        public async Task<IActionResult> Update(
            int sourceId,
            [FromBody] UpdateLeadSourceDto source)
        {
            if (sourceId <= 0)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = "Invalid source ID."
                });
            }

            var result = await _leadSourceService.UpdateAsync(
                sourceId, source);

            if (!result)
            {
                return NotFound(new
                {
                    statusCode = 404,
                    message = "Lead source not found."
                });
            }

            return Ok(new
            {
                statusCode = 200,
                message = "Lead source updated successfully."
            });
        }

        // DELETE
        [HttpDelete("Delete/{sourceId:int}")]
        public async Task<IActionResult> Delete(int sourceId)
        {
            if (sourceId <= 0)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = "Invalid source ID."
                });
            }

            var result = await _leadSourceService.DeleteAsync(sourceId);

            if (!result)
            {
                return NotFound(new
                {
                    statusCode = 404,
                    message = "Lead source not found."
                });
            }

            return Ok(new
            {
                statusCode = 200,
                message = "Lead source deleted successfully."
            });
        }

        // RESTORE
        [HttpPut("Restore/{sourceId:int}")]
        public async Task<IActionResult> Restore(int sourceId)
        {
            if (sourceId <= 0)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = "Invalid source ID."
                });
            }

            var result = await _leadSourceService.RestoreAsync(sourceId);

            if (!result)
            {
                return NotFound(new
                {
                    statusCode = 404,
                    message = "Lead source not found."
                });
            }

            return Ok(new
            {
                statusCode = 200,
                message = "Lead source restored successfully."
            });
        }
    }
}
