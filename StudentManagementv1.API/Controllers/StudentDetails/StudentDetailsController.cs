using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagementv1.Application.DTOs.StudentDetails;
using StudentManagementv1.Application.Interfaces.StudentDetails;

namespace StudentManagementv1.API.Controllers.StudentDetails
{
    //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,Roles = "Accountant")]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentDetailsController : ControllerBase
    {
        private readonly IStudentDetailsService _studentDetailsService;

        public StudentDetailsController(IStudentDetailsService studentDetailsService)
        {
            _studentDetailsService = studentDetailsService;
        }

        [HttpGet("get-all")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var result = await _studentDetailsService.GetAllAsync();

            return Ok(new
            {
                statusCode = 200,
                message = "Student details retrieved successfully.",
                data = result
            });
        }

        [HttpGet("get-by-id/{studentId:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int studentId)
        {
            var result = await _studentDetailsService.GetByIdAsync(studentId);

            return Ok(new
            {
                statusCode = 200,
                message = "Student details retrieved successfully.",
                data = result
            });
        }

        [HttpPut("update/{studentId:int}")]
        public async Task<IActionResult> Update(int studentId,UpdateStudentDetailsDto request)
        {
            var result = await _studentDetailsService.UpdateAsync(
                studentId,
                request);

            return Ok(new
            {
                statusCode = 200,
                message = "Student details updated successfully.",
                data = result
            });
        }

        [HttpDelete("delete/{studentId:int}")]
        public async Task<IActionResult> Delete(int studentId)
        {
            await _studentDetailsService.DeleteAsync(studentId);

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Student details deleted successfully."
            });
        }

        [HttpPut("restore/{studentId:int}")]
        public async Task<IActionResult> Restore(int studentId)
        {
            var result = await _studentDetailsService.RestoreAsync(studentId);

            return Ok(new
            {
                statusCode = 200,
                message = "Student details restored successfully.",
                data = result
            });
        }
    }
}
