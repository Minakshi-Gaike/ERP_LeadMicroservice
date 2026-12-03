using LeadManagement.Application.DTOs.LeadSource;

namespace LeadManagement.Application.Interfaces.Services
{
    public interface ILeadSourceService
    {
        Task<int> CreateAsync(CreateLeadSourceDto source);

        Task<bool> UpdateAsync(int sourceId, UpdateLeadSourceDto source);

        Task<bool> DeleteAsync(int sourceId);

        Task<bool> RestoreAsync(int sourceId);

        Task<LeadSourceDto?> GetByIdAsync(int sourceId);

        Task<IEnumerable<LeadSourceDto>> GetAllAsync();
    }
}