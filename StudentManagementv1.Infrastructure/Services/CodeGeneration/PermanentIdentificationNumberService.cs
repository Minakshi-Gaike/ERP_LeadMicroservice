using Microsoft.EntityFrameworkCore;
using StudentManagementv1.Application.Exceptions;
using StudentManagementv1.Application.Interfaces.Branch;
using StudentManagementv1.Application.Interfaces.CodeGeneration;
using StudentManagementv1.Infrastructure.Persistence.Context;

namespace StudentManagementv1.Infrastructure.Services.CodeGeneration
{
    public class PermanentIdentificationNumberService: IPermanentIdentificationNumberService
    {
        private readonly ApplicationDbContext _context;
        private readonly IBranchServiceClient _branchServiceClient;

        public PermanentIdentificationNumberService(ApplicationDbContext context, IBranchServiceClient branchServiceClient)
        {
            _context = context;
            _branchServiceClient = branchServiceClient;
        }

        public async Task<string> GeneratePermanentIdentificationNumberAsync(int branchId)
        {
            var branchCode = await _branchServiceClient.GetBranchCodeAsync(branchId);

            if (string.IsNullOrWhiteSpace(branchCode))
            {
                throw new NotFoundException("Branch not found.");
            }

            var lastPin = await _context.StudentDetails.Where(x => x.BranchId == branchId &&
                    x.PermanentIdentificationNumber != null &&
                    x.PermanentIdentificationNumber.StartsWith(branchCode + "S")).OrderByDescending(x => x.StudentId)
                    .Select(x => x.PermanentIdentificationNumber).FirstOrDefaultAsync();

            int nextNumber = 1;

            if (!string.IsNullOrWhiteSpace(lastPin))
            {
                var numberPart = lastPin.Substring((branchCode + "S").Length);

                if (int.TryParse(numberPart, out int lastNumber))
                {
                    nextNumber = lastNumber + 1;
                }
            }

            return $"{branchCode}S{nextNumber:D6}";
        }
    }
}