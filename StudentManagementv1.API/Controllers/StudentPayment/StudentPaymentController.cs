using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagementv1.Application.DTOs.StudentPayment;
using StudentManagementv1.Application.Interfaces.StudentPayment;

namespace StudentManagementv1.API.Controllers.StudentPayment
{
    //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,Roles = "Accountant")]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentPaymentController : ControllerBase
    {
        private readonly IStudentPaymentService _studentPaymentService;

        public StudentPaymentController(IStudentPaymentService studentPaymentService)
        {
            _studentPaymentService = studentPaymentService;
        }

        [HttpGet("get-all")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var result = await _studentPaymentService.GetAllAsync();

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Student payments retrieved successfully.",
                data = result
            });
        }

        [HttpGet("get-by-id/{paymentId:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int paymentId)
        {
            var result = await _studentPaymentService.GetByIdAsync(paymentId);

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Student payment retrieved successfully.",
                data = result
            });
        }

        [HttpPut("update/{paymentId:int}")]
        public async Task<IActionResult> Update(int paymentId,UpdateStudentPaymentDto request)
        {
            var result = await _studentPaymentService.UpdateAsync(paymentId,request);

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Student payment updated successfully.",
                data = result
            });
        }

        [HttpDelete("delete/{paymentId:int}")]
        public async Task<IActionResult> Delete(int paymentId)
        {
            await _studentPaymentService.DeleteAsync(paymentId);

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Student payment deleted successfully."
            });
        }

        [HttpPut("restore/{paymentId:int}")]
        public async Task<IActionResult> Restore(int paymentId)
        {
            var result = await _studentPaymentService.RestoreAsync(paymentId);

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Student payment restored successfully.",
                data = result
            });
        }
    }
}
