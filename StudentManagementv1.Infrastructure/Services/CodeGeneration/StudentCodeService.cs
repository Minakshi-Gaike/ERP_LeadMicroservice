using Microsoft.EntityFrameworkCore;
using StudentManagementv1.Application.Interfaces.CodeGeneration;
using StudentManagementv1.Infrastructure.Persistence.Context;

namespace StudentManagementv1.Infrastructure.Services.CodeGeneration
{
    public class StudentCodeService : IStudentCodeService
    {
        private readonly ApplicationDbContext _context;

        public StudentCodeService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> GenerateStudentCodeAsync()
        {
            var lastStudentCode = await _context.StudentDetails
                .Where(x => x.StudentCode != null &&
                            x.StudentCode.StartsWith("CTIS"))
                .OrderByDescending(x => x.StudentId)
                .Select(x => x.StudentCode)
                .FirstOrDefaultAsync();

            int nextNumber = 1;

            if (!string.IsNullOrWhiteSpace(lastStudentCode))
            {
                var numberPart = lastStudentCode.Substring(4);

                if (int.TryParse(numberPart, out int lastNumber))
                {
                    nextNumber = lastNumber + 1;
                }
            }

            return $"CTIS{nextNumber:D4}";
        }
    }
}