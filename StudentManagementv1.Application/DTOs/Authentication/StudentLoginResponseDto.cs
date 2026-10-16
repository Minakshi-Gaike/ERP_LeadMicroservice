using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagementv1.Application.DTOs.Authentication
{
    public class StudentLoginResponseDto
    {
        public int StatusCode { get; set; }

        public string Message { get; set; } = string.Empty;

        public string Token { get; set; } = string.Empty;
    }
}
