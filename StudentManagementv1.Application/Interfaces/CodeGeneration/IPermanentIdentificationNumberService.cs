namespace StudentManagementv1.Application.Interfaces.CodeGeneration
{
    public interface IPermanentIdentificationNumberService
    {
        Task<string> GeneratePermanentIdentificationNumberAsync(int branchId);
    }
}