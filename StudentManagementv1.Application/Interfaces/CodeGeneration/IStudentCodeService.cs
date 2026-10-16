using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagementv1.Application.Interfaces.CodeGeneration
{
    public interface IStudentCodeService
    {
        Task<string> GenerateStudentCodeAsync();
    }
}
