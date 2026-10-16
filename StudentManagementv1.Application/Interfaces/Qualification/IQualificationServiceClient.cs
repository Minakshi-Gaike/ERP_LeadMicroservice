using System;
using System.Collections.Generic;
using System.Text;
using StudentManagementv1.Application.DTOs.Qualification;

namespace StudentManagementv1.Application.Interfaces.Qualification
{
    public interface IQualificationServiceClient
    {
        Task<List<QualificationDto>> GetAllAsync();
    }
}
