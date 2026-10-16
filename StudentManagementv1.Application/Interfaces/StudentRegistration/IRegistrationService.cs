using StudentManagementv1.Application.DTOs.StudentRegistration;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagementv1.Application.Interfaces.StudentRegistration
{
    public interface IRegistrationService
    {
        Task<List<RegistrationResponseDto>> GetAllAsync();

        Task<RegistrationResponseDto> GetByIdAsync(int registrationId);

        Task<RegistrationResponseDto> UpdateAsync(int registrationId,
            UpdateRegistrationDto request);

        Task DeleteAsync(int registrationId);

        Task<RegistrationResponseDto> RestoreAsync(int registrationId);
    }
}
