
using LeadManagement.Application.DTOs.Lead;
using LeadManagement.Application.Interfaces.Services.Lead;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeadManagement.API.Controllers.Lead
{
    [Authorize(Roles = "Counsellor,Super User")]
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Roles = "Counsellor, Super User")]
    public class LeadController : ControllerBase
    {
        private readonly ILeadService _leadService;

        public LeadController(ILeadService leadService)
        {
            _leadService = leadService;
        }

        // GET: api/Lead/GetAll
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var leads = await _leadService.GetAllAsync();
            return Ok(leads);
        }

        // GET: api/Lead/GetById/5
        [HttpGet("GetById/{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = "Invalid Lead ID."
                });
            }

            var lead = await _leadService.GetByIdAsync(id);

            if (lead == null)
            {
                return NotFound(new
                {
                    statusCode = 404,
                    message = "Lead not found."
                });
            }

            return Ok(lead);
        }

        // GET: api/Lead/GetBySourceId/16
        [HttpGet("GetBySourceId/{sourceId:int}")]
        public async Task<IActionResult> GetBySourceId(int sourceId)
        {
            if (sourceId <= 0)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = "Invalid Source ID."
                });
            }

            var leads = await _leadService.GetBySourceIdAsync(sourceId);
            return Ok(leads);
        }

        // POST: api/Lead/Create
        [HttpPost("Create")]
        public async Task<IActionResult> Create(
            [FromBody] CreateLeadDto lead)
        {
            var leadId = await _leadService.CreateAsync(lead);

            return CreatedAtAction(
                nameof(GetById),
                new { id = leadId },
                new
                {
                    statusCode = 201,
                    message = "Lead created successfully.",
                    leadId = leadId
                });
        }

     
        // PUT: api/Lead/Update/5
        [HttpPut("Update/{id:int}")]
        public async Task<IActionResult> Update(
            [FromRoute] int id,
            [FromBody] UpdateLeadDto lead)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = "Invalid Lead ID."
                });
            }

            lead.LeadId = id;

            var result = await _leadService.UpdateAsync(lead);

            if (!result)
            {
                return NotFound(new
                {
                    statusCode = 404,
                    message = "Lead not found."
                });
            }

            return Ok(new
            {
                statusCode = 200,
                message = "Lead updated successfully."
            });
        }

        // DELETE: api/Lead/Delete/5
        [HttpDelete("Delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = "Invalid Lead ID."
                });
            }

            var result = await _leadService.DeleteAsync(id);

            if (!result)
            {
                return NotFound(new
                {
                    statusCode = 404,
                    message = "Lead not found."
                });
            }

            return Ok(new
            {
                statusCode = 200,
                message = "Lead deleted successfully."
            });
        }

        // GET: api/Lead/GetDeletedLeads
        [HttpGet("GetDeletedLeads")]
        public async Task<IActionResult> GetDeletedLeads()
        {
            var leads = await _leadService.GetDeletedLeadsAsync();
            return Ok(leads);
        }


        // PUT: api/Lead/Restore/5
        [HttpPut("Restore/{id:int}")]
        public async Task<IActionResult> Restore(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = "Invalid Lead ID."
                });
            }

            var result = await _leadService.RestoreAsync(id);

            if (!result)
            {
                return NotFound(new
                {
                    statusCode = 404,
                    message = "Lead not found or lead is already active."
                });
            }

            return Ok(new
            {
                statusCode = 200,
                message = "Lead restored successfully."
            });
        }
    }
}
