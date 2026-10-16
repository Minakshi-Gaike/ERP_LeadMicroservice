using Microsoft.EntityFrameworkCore;
using StudentManagementv1.Application.Exceptions;
using StudentManagementv1.Application.Interfaces.Branch;
using StudentManagementv1.Application.Interfaces.CodeGeneration;
using StudentManagementv1.Infrastructure.Persistence.Context;

namespace StudentManagementv1.Infrastructure.Services.CodeGeneration
{
    public class RegistrationCodeService : IRegistrationCodeService
    {
        private readonly ApplicationDbContext _context;
        private readonly IBranchServiceClient _branchServiceClient;

        public RegistrationCodeService(ApplicationDbContext context,IBranchServiceClient branchServiceClient)
        {
            _context = context;
            _branchServiceClient = branchServiceClient;
        }

        public async Task<string> GenerateRegistrationCodeAsync(int branchId,DateTime registrationDate)
        {
            var branchCode = await _branchServiceClient.GetBranchCodeAsync(branchId);

            if (string.IsNullOrWhiteSpace(branchCode))
            {
                throw new NotFoundException("Branch not found.");
            }

            var prefix = $"{branchCode}{registrationDate:yy}{registrationDate:MM}";

            var lastRegistrationCode = await _context.StudentRegistrations.Where(x => x.RegistrationCode != null &&
                    x.RegistrationCode.StartsWith(prefix)).OrderByDescending(x => x.RegistrationId)
                    .Select(x => x.RegistrationCode).FirstOrDefaultAsync();

            int nextNumber = 1;

            if (!string.IsNullOrWhiteSpace(lastRegistrationCode))
            {
                var sequencePart = lastRegistrationCode.Substring(prefix.Length);

                if (int.TryParse(sequencePart, out int lastNumber))
                {
                    nextNumber = lastNumber + 1;
                }
            }

            if (nextNumber > 999)
            {
                throw new InvalidOperationException(
                    "Registration code sequence limit reached for this branch and month.");
            }

            return $"{prefix}{nextNumber:D3}";
        }
    }
}