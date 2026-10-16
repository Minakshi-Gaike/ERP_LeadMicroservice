using Microsoft.AspNetCore.Mvc;
using StudentManagementv1.Application.Interfaces.CodeGeneration;
using StudentManagementv1.Application.DTOs.CodeGeneration;

namespace StudentManagementv1.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PermanentIdentificationNumberController : ControllerBase
    {
        private readonly IPermanentIdentificationNumberService _permanentIdentificationNumberService;

        public PermanentIdentificationNumberController(IPermanentIdentificationNumberService
                permanentIdentificationNumberService)
        {
            _permanentIdentificationNumberService = permanentIdentificationNumberService;
        }

        [HttpPost("generate")]
        public async Task<IActionResult> Generate(
            GeneratePermanentIdentificationNumberRequestDto dto)
        {
            var permanentIdentificationNumber =
                await _permanentIdentificationNumberService
                    .GeneratePermanentIdentificationNumberAsync(
                        dto.StudentId);

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message =
                    "Permanent identification number generated successfully.",
                data = permanentIdentificationNumber
            });
        }
    }
}