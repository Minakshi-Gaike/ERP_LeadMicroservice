using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagementv1.Application.DTOs.StudentQualification;
using StudentManagementv1.Application.Interfaces.StudentQualification;

namespace StudentManagementv1.API.Controllers.StudentQualification
{
    //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,Roles = "Accountant")]
    [ApiController]
    [Route("api/[controller]")]
    public class StudentQualificationController : ControllerBase
    {
        private readonly IStudentQualificationService _service;

        public StudentQualificationController(IStudentQualificationService service)
        {
            _service = service;
        }

        [HttpGet("get-all")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            return Ok(result);
        }

        [HttpGet("get-by-id/{qualificationId:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int qualificationId)
        {
            var result = await _service.GetByIdAsync(qualificationId);

            return Ok(result);
        }

        [HttpPut("update/{qualificationId:int}")]
        public async Task<IActionResult> Update(int qualificationId,UpdateStudentQualificationDto request)
        {
            var result = await _service.UpdateAsync(qualificationId,request);

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Student qualification updated successfully.",
                data = result
            });
        }

        [HttpDelete("delete/{qualificationId:int}")]
        public async Task<IActionResult> Delete(int qualificationId)
        {
            await _service.DeleteAsync(qualificationId);

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Student qualification deleted successfully."
            });
        }

        [HttpPut("restore/{qualificationId:int}")]
        public async Task<IActionResult> Restore(int qualificationId)
        {
            var result = await _service.RestoreAsync(qualificationId);

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Student qualification restored successfully.",
                data = result
            });
        }
    }
}
