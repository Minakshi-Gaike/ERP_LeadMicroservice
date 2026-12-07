
using LeadManagement.Application.DTOs.LeadFollowup;
using LeadManagement.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeadManagement.API.Controllers
{
    [Authorize(Roles = "Counsellor,Super User")]
    [ApiController]
    [Route("api/[controller]")]
    public class LeadFollowupController : ControllerBase
    {
        private readonly ILeadFollowupService _service;

        public LeadFollowupController(
            ILeadFollowupService service)
        {
            _service = service;
        }

        // ==========================================
        // CREATE LEAD FOLLOW-UP
        // POST: api/LeadFollowup/Create
        // ==========================================

        [HttpPost("Create")]
        public async Task<IActionResult> Create(
            [FromBody] CreateLeadFollowupDto followup)
        {
            var followupId =
                await _service.CreateAsync(followup);

            return CreatedAtAction(
                nameof(GetById),
                new { followupId = followupId },
                new
                {
                    statusCode = 201,
                    message = "Lead follow-up created successfully.",
                    followupId = followupId
                });
        }

        // ==========================================
        // UPDATE LEAD FOLLOW-UP
        // PUT: api/LeadFollowup/Update/{followupId}
        // ==========================================

        [HttpPut("Update/{followupId:int}")]
        public async Task<IActionResult> Update(
            int followupId,
            [FromBody] UpdateLeadFollowupDto followup)
        {
            if (followupId <= 0)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = "Invalid follow-up ID."
                });
            }

            var result =
                await _service.UpdateAsync(followupId, followup);

            if (!result)
            {
                return NotFound(new
                {
                    statusCode = 404,
                    message = "Lead follow-up not found."
                });
            }

            return Ok(new
            {
                statusCode = 200,
                message = "Lead follow-up updated successfully."
            });
        }

        // ==========================================
        // DELETE LEAD FOLLOW-UP
        // DELETE: api/LeadFollowup/Delete/{followupId}
        // ==========================================

        [HttpDelete("Delete/{followupId:int}")]
        public async Task<IActionResult> Delete(int followupId)
        {
            if (followupId <= 0)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = "Invalid follow-up ID."
                });
            }

            var result =
                await _service.DeleteAsync(followupId);

            if (!result)
            {
                return NotFound(new
                {
                    statusCode = 404,
                    message = "Lead follow-up not found."
                });
            }

            return Ok(new
            {
                statusCode = 200,
                message = "Lead follow-up deleted successfully."
            });
        }

        // ==========================================
        // RESTORE LEAD FOLLOW-UP
        // PUT: api/LeadFollowup/Restore/{followupId}
        // ==========================================

        [HttpPut("Restore/{followupId:int}")]
        public async Task<IActionResult> Restore(int followupId)
        {
            if (followupId <= 0)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = "Invalid follow-up ID."
                });
            }

            var result =
                await _service.RestoreAsync(followupId);

            if (!result)
            {
                return NotFound(new
                {
                    statusCode = 404,
                    message = "Lead follow-up not found or already active."
                });
            }

            return Ok(new
            {
                statusCode = 200,
                message = "Lead follow-up restored successfully."
            });
        }

        // ==========================================
        // GET LEAD FOLLOW-UP BY ID
        // GET: api/LeadFollowup/GetById/{followupId}
        // ==========================================

        [HttpGet("GetById/{followupId:int}")]
        public async Task<IActionResult> GetById(int followupId)
        {
            if (followupId <= 0)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = "Invalid follow-up ID."
                });
            }

            var followup =
                await _service.GetByIdAsync(followupId);

            if (followup == null)
            {
                return NotFound(new
                {
                    statusCode = 404,
                    message = "Lead follow-up not found."
                });
            }

            return Ok(new
            {
                statusCode = 200,
                message = "Lead follow-up retrieved successfully.",
                data = followup
            });
        }

        // ==========================================
        // GET ALL LEAD FOLLOW-UPS
        // GET: api/LeadFollowup/GetAll
        // ==========================================

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var followups =
                await _service.GetAllAsync();

            return Ok(new
            {
                statusCode = 200,
                message = "Lead follow-ups retrieved successfully.",
                data = followups
            });
        }

        // ==========================================
        // GET FOLLOW-UPS BY LEAD ID
        // GET: api/LeadFollowup/GetByLeadId/{leadId}
        // ==========================================

        [HttpGet("GetByLeadId/{leadId:int}")]
        public async Task<IActionResult> GetByLeadId(int leadId)
        {
            if (leadId <= 0)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = "Invalid lead ID."
                });
            }

            var followups =
                await _service.GetByLeadIdAsync(leadId);

            if (followups == null || !followups.Any())
            {
                return NotFound(new
                {
                    statusCode = 404,
                    message = "No follow-ups found for this lead."
                });
            }

            return Ok(new
            {
                statusCode = 200,
                message = "Lead follow-ups retrieved successfully.",
                data = followups
            });
        }
    }
}
