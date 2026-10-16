using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagementv1.Application.DTOs.StudentRegistration;
using StudentManagementv1.Application.Interfaces.StudentRegistration;

namespace StudentManagementv1.API.Controllers.StudentRegistration
{
    //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,Roles = "Accountant")]
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        private readonly IRegistrationService _service;

        public RegistrationController(IRegistrationService service)
        {
            _service = service;
        }

        [HttpGet("get-all")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var registrations = await _service.GetAllAsync();
            return Ok(registrations);
        }

        [HttpGet("get-by-id/{registrationId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int registrationId)
        {
            var registration = await _service.GetByIdAsync(registrationId);
            return Ok(registration);
        }

        [HttpPut("update/{registrationId}")]
        public async Task<IActionResult> Update(int registrationId,UpdateRegistrationDto request)
        {
            var registration = await _service.UpdateAsync(registrationId, request);
            return Ok(registration);
        }

        [HttpDelete("delete/{registrationId}")]
        public async Task<IActionResult> Delete(int registrationId)
        {
            await _service.DeleteAsync(registrationId);
            return Ok(new
            {
                message = "Student registration deleted successfully."
            });
        }

        [HttpPut("restore/{registrationId}")]
        public async Task<IActionResult> Restore(int registrationId)
        {
            var registration = await _service.RestoreAsync(registrationId);
            return Ok(registration);
        }
    }
}
