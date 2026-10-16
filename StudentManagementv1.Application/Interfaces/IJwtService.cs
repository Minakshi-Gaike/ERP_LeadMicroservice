using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagementv1.Application.Interfaces
{
    public interface IJwtService
    {
        Task<string> GenerateTokenAsync(string userId);
    }
}
