using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagementv1.Application.DTOs.Authentication;
using StudentManagementv1.Application.Interfaces.Authentication;

namespace StudentManagementv1.API.Controllers.Authentication
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentLoginController : ControllerBase
    {
        private readonly IStudentLoginService _studentLoginService;

        public StudentLoginController(IStudentLoginService studentLoginService)
        {
            _studentLoginService = studentLoginService;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(StudentLoginRequestDto request)
        {
            var result = await _studentLoginService.LoginAsync(request);

            return StatusCode(
                result.StatusCode,
                new
                {
                    statusCode = result.StatusCode,
                    message = result.Message,
                    data = result.StatusCode == StatusCodes.Status200OK
                        ? new { token = result.Token }
                        : null
                });
        }
    }
}