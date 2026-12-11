
using Microsoft.AspNetCore.Authorization;
using LeadManagement.Application.DTOs.Enquiry;
using LeadManagement.Application.Interfaces.Services.Enquiry;
using Microsoft.AspNetCore.Mvc;

namespace LeadManagement.API.Controllers
{
    [Authorize(Roles = "Counsellor,Super User")]
    [Route("api/[controller]")]
    [ApiController]
    public class EnquiryController : ControllerBase
    {
        private readonly IEnquiryService _enquiryService;

        public EnquiryController(IEnquiryService enquiryService)
        {
            _enquiryService = enquiryService;
        }

        // CREATE ENQUIRY
        [HttpPost("Create")]
        public async Task<IActionResult> Create(
            [FromBody] CreateEnquiryDto enquiry)
        {
            var result = await _enquiryService.CreateAsync(enquiry);

            return CreatedAtAction(
                nameof(GetById),
                new { enquiryId = result },
                new
                {
                    statusCode = 201,
                    message = "Enquiry Created Successfully",
                    enquiryId = result
                });
        }

        // UPDATE ENQUIRY
        [HttpPut("Update/{enquiryId}")]
        public async Task<IActionResult> Update(
            [FromRoute] int enquiryId,
            [FromBody] UpdateEnquiryDto enquiry)
        {
            if (enquiryId <= 0)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = "Invalid Enquiry ID."
                });
            }

            var result = await _enquiryService.UpdateAsync(enquiryId, enquiry);

            if (!result)
            {
                return NotFound(new
                {
                    statusCode = 404,
                    message = "Enquiry not found."
                });
            }

            return Ok(new
            {
                statusCode = 200,
                message = "Enquiry Updated Successfully"
            });
        }

        // GET ENQUIRY BY ID
        [HttpGet("GetById/{enquiryId}")]
        public async Task<IActionResult> GetById(int enquiryId)
        {
            if (enquiryId <= 0)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = "Invalid enquiry ID."
                });
            }

            var enquiry = await _enquiryService.GetByIdAsync(enquiryId);

            if (enquiry == null)
            {
                return NotFound(new
                {
                    statusCode = 404,
                    message = "Enquiry not found."
                });
            }

            return Ok(enquiry);
        }

        // GET ALL ENQUIRIES
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var enquiries = await _enquiryService.GetAllAsync();

            return Ok(enquiries);
        }

        // GET DELETED ENQUIRIES
        [HttpGet("GetDeletedEnquiries")]
        public async Task<IActionResult> GetDeletedEnquiries()
        {
            var enquiries =
                await _enquiryService.GetDeletedEnquiriesAsync();

            return Ok(enquiries);
        }

        // DELETE ENQUIRY
        [HttpDelete("Delete/{enquiryId}")]
        public async Task<IActionResult> Delete(int enquiryId)
        {
            if (enquiryId <= 0)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = "Invalid enquiry ID."
                });
            }

            var result = await _enquiryService.DeleteAsync(enquiryId);

            if (!result)
            {
                return NotFound(new
                {
                    statusCode = 404,
                    message = "Enquiry not found."
                });
            }

            return Ok(new
            {
                statusCode = 200,
                message = "Enquiry Deleted Successfully"
            });
        }

        // RESTORE ENQUIRY
        [HttpPut("Restore/{enquiryId}")]
        public async Task<IActionResult> Restore(int enquiryId)
        {
            if (enquiryId <= 0)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = "Invalid enquiry ID."
                });
            }

            var result = await _enquiryService.RestoreAsync(enquiryId);

            if (!result)
            {
                return NotFound(new
                {
                    statusCode = 404,
                    message = "Enquiry not found."
                });
            }

            return Ok(new
            {
                statusCode = 200,
                message = "Enquiry Restored Successfully"
            });
        }

        // GET CANDIDATES
        [HttpGet("GetAllCandidates")]
        public async Task<IActionResult> GetCandidates()
        {
            var candidates = await _enquiryService.GetCandidatesAsync();

            return Ok(candidates);
        }
    }
}
