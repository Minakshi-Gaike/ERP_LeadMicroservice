using System;
using System.Collections.Generic;
using System.Text;
using StudentManagementv1.Application.DTOs.Branch;

namespace StudentManagementv1.Application.Interfaces.Branch
{
    public interface IBranchServiceClient
    {
        Task<string?> GetBranchCodeAsync(int branchId);
        Task<List<BranchDto>> GetAllBranchesAsync();
    }
}
