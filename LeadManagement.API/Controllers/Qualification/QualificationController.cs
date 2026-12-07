
using LeadManagement.Application.DTOs.Qualification;
using LeadManagement.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeadManagement.API.Controllers
{
    [Authorize(Roles = "Counsellor,Super User")]
    [ApiController]
    [Route("api/[controller]")]
    public class QualificationController : ControllerBase
    {
        private readonly IQualificationService _service;

        public QualificationController(IQualificationService service)
        {
            _service = service;
        }

        // GET: api/Qualification/GetAll
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var qualifications = await _service.GetAllAsync();

            return Ok(new
            {
                statusCode = 200,
                message = "Qualifications retrieved successfully.",
                data = qualifications
            });
        }

        // GET: api/Qualification/GetById/1
        [HttpGet("GetById/{qualificationId:int}")]
        public async Task<IActionResult> GetById(int qualificationId)
        {
            if (qualificationId <= 0)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = "Invalid qualification ID."
                });
            }

            var qualification =
                await _service.GetByIdAsync(qualificationId);

            if (qualification == null)
            {
                return NotFound(new
                {
                    statusCode = 404,
                    message = "Qualification not found."
                });
            }

            return Ok(new
            {
                statusCode = 200,
                message = "Qualification retrieved successfully.",
                data = qualification
            });
        }

        // POST: api/Qualification/Create
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateQualificationDto qualification)
        {
            var qualificationId = await _service.CreateAsync(qualification);

            return CreatedAtAction(nameof(GetById),
                new { qualificationId },
                new
                {
                    statusCode = 201,
                    message = "Qualification created successfully.",
                    qualificationId
                });
        }

        // PUT: api/Qualification/Update/1
        [HttpPut("Update/{qualificationId:int}")]
        public async Task<IActionResult> Update(
     int qualificationId,
     [FromBody] UpdateQualificationDto qualification)
        {
            if (qualificationId <= 0)
                return BadRequest(new
                {
                    statusCode = 400,
                    message = "Invalid qualification ID."
                });

            var result = await _service.UpdateAsync(qualificationId, qualification);

            if (!result)
                return NotFound(new
                {
                    statusCode = 404,
                    message = "Qualification not found."
                });

            return Ok(new
            {
                statusCode = 200,
                message = "Qualification updated successfully."
            });
        }

        // DELETE: api/Qualification/Delete/1
        [HttpDelete("Delete/{qualificationId:int}")]
        public async Task<IActionResult> Delete(int qualificationId)
        {
            if (qualificationId <= 0)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = "Invalid qualification ID."
                });
            }

            var result = await _service.DeleteAsync(qualificationId);

            if (!result)
            {
                return NotFound(new
                {
                    statusCode = 404,
                    message = "Qualification not found."
                });
            }

            return Ok(new
            {
                statusCode = 200,
                message = "Qualification deleted successfully."
            });
        }

        // PUT: api/Qualification/Restore/1
        [HttpPut("Restore/{qualificationId:int}")]
        public async Task<IActionResult> Restore(int qualificationId)
        {
            if (qualificationId <= 0)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = "Invalid qualification ID."
                });
            }

            var result = await _service.RestoreAsync(qualificationId);

            if (!result)
            {
                return NotFound(new
                {
                    statusCode = 404,
                    message = "Qualification not found or already active."
                });
            }

            return Ok(new
            {
                statusCode = 200,
                message = "Qualification restored successfully."
            });
        }
    }
}
