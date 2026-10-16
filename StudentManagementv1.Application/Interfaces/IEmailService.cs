using StudentManagementv1.Application.DTOs.Email;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagementv1.Application.Interfaces
{
    public interface IEmailService 
    { 
        Task SendEmailAsync(EmailRequestDto request); 
    }
}
