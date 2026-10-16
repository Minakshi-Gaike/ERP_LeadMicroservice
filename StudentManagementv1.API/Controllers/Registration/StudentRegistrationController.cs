
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagementv1.Application.DTOs.Registration;
using StudentManagementv1.Application.Interfaces.Branch;
using StudentManagementv1.Application.Interfaces.Course;
using StudentManagementv1.Application.Interfaces.Registration;

namespace StudentManagementv1.API.Controllers.Registration
{
    //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,Roles = "Accountant")]
    [ApiController]
    [Route("api/[controller]")]
    public class StudentRegistrationController : ControllerBase
    {
        private readonly IStudentRegistrationService _studentRegistrationService;
        private readonly ICourseServiceClient _courseServiceClient;
        private readonly IBranchServiceClient _branchServiceClient;

        public StudentRegistrationController(
            IStudentRegistrationService studentRegistrationService,
            ICourseServiceClient courseServiceClient,
            IBranchServiceClient branchServiceClient)
        {
            _studentRegistrationService = studentRegistrationService;
            _courseServiceClient = courseServiceClient;
            _branchServiceClient = branchServiceClient;
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterStudent(RegisterStudentRequestDto request)
        {
            var result =
                await _studentRegistrationService.RegisterStudentAsync(request);

            return StatusCode(
                result.StatusCode,
                new
                {
                    statusCode = result.StatusCode,
                    message = result.Message
                });
        }

        [HttpGet("dropdown-data")]
        [AllowAnonymous]
        public async Task<IActionResult> GetRegistrationDropdownData()
        {
            var branches =
                await _branchServiceClient.GetAllBranchesAsync();

            var courses =
                await _courseServiceClient.GetAllCoursesAsync();

            var response = new RegistrationDropdownResponseDto
            {
                Branches = branches,
                Courses = courses
            };

            return Ok(response);
        }

        
        [HttpGet("get-all")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllStudentRegistrations()
        {
            var result =
                await _studentRegistrationService.GetAllAsync();

            return Ok(new
            {
                statusCode = 200,
                message = "Student registration details fetched successfully.",
                data = result
            });
        }

        [HttpGet("get-by-id/{studentId:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetStudentRegistrationById(int studentId)
        {
            var result =
                await _studentRegistrationService.GetByIdAsync(studentId);

            return Ok(new
            {
                statusCode = 200,
                message = "Student registration details fetched successfully.",
                data = result
            });
        }

        [HttpGet("course-fees/{courseId:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCourseFees(int courseId,decimal discount = 0)
        {
            var result = await _studentRegistrationService.GetCourseFeesAsync(courseId, discount);

            return Ok(new
            {
                statusCode = 200,
                message = "Course fees fetched successfully.",
                data = result
            });
        }

        [HttpPost("register-existing-student-course")]
        public async Task<IActionResult> RegisterExistingStudentCourse(RegisterExistingStudentCourseRequestDto request)
        {
            var response =
                await _studentRegistrationService.RegisterExistingStudentCourseAsync(
                    request);

            return StatusCode(response.StatusCode, response);
        }
    }
}
