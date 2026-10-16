using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagementv1.Application.Interfaces.CodeGeneration;
using StudentManagementv1.Application.DTOs.CodeGeneration;

namespace StudentManagementv1.API.Controllers.CodeGeneration
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationCodeController : ControllerBase
    {
        private readonly IRegistrationCodeService _registrationCodeService;

        public RegistrationCodeController(
            IRegistrationCodeService registrationCodeService)
        {
            _registrationCodeService = registrationCodeService;
        }

        [HttpPost("generate")]
        public async Task<IActionResult> Generate(GenerateRegistrationCodeRequestDto dto)
        {
            var registrationCode =
                await _registrationCodeService.GenerateRegistrationCodeAsync(
                    dto.StudentId,
                    dto.RegistrationDate);

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Registration Code generated successfully.",
                data = registrationCode
            });
        }
    }
}
