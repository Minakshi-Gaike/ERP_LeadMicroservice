
using LeadManagement.Application.DTOs.EnquiryFollowup;
using LeadManagement.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeadManagement.API.Controllers.EnquiryFollowup
{
    [Authorize(Roles = "Counsellor,Super User")]
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Roles = "Counsellor, Super User")]
    public class EnquiryFollowupController : ControllerBase
    {
        private readonly IEnquiryFollowupService _followupService;

        public EnquiryFollowupController(
            IEnquiryFollowupService followupService)
        {
            _followupService = followupService;
        }

        // GET: api/EnquiryFollowup/GetAll
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var followups = await _followupService.GetAllAsync();
            return Ok(followups);
        }

        // GET: api/EnquiryFollowup/GetById/1
        [HttpGet("GetById/{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Valid Followup ID is required."
                });
            }

            var followup = await _followupService.GetByIdAsync(id);

            if (followup == null)
            {
                return NotFound(new
                {
                    message = "Follow-up not found."
                });
            }

            return Ok(followup);
        }

        // POST: api/EnquiryFollowup/Create
        [HttpPost("Create")]
        public async Task<IActionResult> Create(
            [FromBody] CreateEnquiryFollowupDto followup)
        {
            var followupId =
                await _followupService.CreateAsync(followup);

            return CreatedAtAction(
                nameof(GetById),
                new { id = followupId },
                new
                {
                    message = "Follow Up Created Successfully",
                    followupId = followupId
                });
        }

        // PUT: api/EnquiryFollowup/Update/1
        [HttpPut("Update/{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateEnquiryFollowupDto followup)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Valid Followup ID is required."
                });
            }

            followup.FollowupId = id;

            await _followupService.UpdateAsync(followup);

            return Ok(new
            {
                message = "Follow Up Updated Successfully"
            });
        }

        // DELETE: api/EnquiryFollowup/Delete/1
        [HttpDelete("Delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Valid Followup ID is required."
                });
            }

            await _followupService.DeleteAsync(id);

            return Ok(new
            {
                message = "Follow Up Deleted Successfully"
            });
        }

        // PUT: api/EnquiryFollowup/restore/1
        [HttpPut("restore/{id:int}")]
        public async Task<IActionResult> Restore(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Valid Followup ID is required."
                });
            }

            await _followupService.RestoreAsync(id);

            return Ok(new
            {
                message = "Follow Up Restored Successfully"
            });
        }

        // GET: api/EnquiryFollowup/GetByEnquiryId/1
        [HttpGet("GetByEnquiryId/{enquiryId:int}")]
        public async Task<IActionResult> GetByEnquiryId(int enquiryId)
        {
            if (enquiryId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Valid Enquiry ID is required."
                });
            }

            var enquiryExists =
                await _followupService.EnquiryExistsAsync(enquiryId);

            if (!enquiryExists)
            {
                return NotFound(new
                {
                    success = false,
                    message = $"Enquiry ID {enquiryId} does not exist."
                });
            }

            var followups =
                await _followupService.GetByEnquiryIdAsync(enquiryId);

            return Ok(followups);
        }
    }
}
