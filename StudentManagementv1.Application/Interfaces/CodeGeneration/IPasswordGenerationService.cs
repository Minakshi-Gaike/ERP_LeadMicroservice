using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagementv1.Application.Interfaces.CodeGeneration
{
    public interface IPasswordGenerationService
    {
        string GeneratePassword(int length = 10);
    }
}
