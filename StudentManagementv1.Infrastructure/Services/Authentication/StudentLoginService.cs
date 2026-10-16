using Microsoft.AspNetCore.Identity;
using StudentManagementv1.Application.DTOs.Authentication;
using StudentManagementv1.Application.Interfaces;
using StudentManagementv1.Application.Interfaces.Authentication;
using StudentManagementv1.Infrastructure.Persistence.Identity;

namespace StudentManagementv1.Infrastructure.Services.Authentication
{
    public class StudentLoginService : IStudentLoginService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtService _jwtService;

        public StudentLoginService(
            UserManager<ApplicationUser> userManager,
            IJwtService jwtService)
        {
            _userManager = userManager;
            _jwtService = jwtService;
        }

        public async Task<StudentLoginResponseDto> LoginAsync(StudentLoginRequestDto request)
        {
            var user = await _userManager.FindByNameAsync(request.StudentCode.Trim());

            if (user == null ||
                !await _userManager.CheckPasswordAsync(user, request.Password))
            {
                return new StudentLoginResponseDto
                {
                    StatusCode = 401,
                    Message = "Invalid student code or password."
                };
            }

            if (!user.IsActive)
            {
                return new StudentLoginResponseDto
                {
                    StatusCode = 403,
                    Message = "Your account is inactive."
                };
            }

            if (!await _userManager.IsInRoleAsync(user, "Student"))
            {
                return new StudentLoginResponseDto
                {
                    StatusCode = 403,
                    Message = "Access denied."
                };
            }

            var token = await _jwtService.GenerateTokenAsync(user.Id);

            return new StudentLoginResponseDto
            {
                StatusCode = 200,
                Message = "Login successful.",
                Token = token
            };
        }
    }
}