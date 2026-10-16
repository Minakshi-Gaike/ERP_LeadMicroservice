using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagementv1.Application.DTOs.Registration
{
    public class RegisterStudentResponseDto
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
    }

}
