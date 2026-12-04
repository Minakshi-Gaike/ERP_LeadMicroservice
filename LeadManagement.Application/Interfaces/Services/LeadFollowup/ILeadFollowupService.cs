using LeadManagement.Application.DTOs.LeadFollowup;

namespace LeadManagement.Application.Interfaces.Services
{
    public interface ILeadFollowupService
    {
        Task<int> CreateAsync(CreateLeadFollowupDto followup);

        Task<bool> UpdateAsync( int followupId,  UpdateLeadFollowupDto followup);
        Task<bool> DeleteAsync(int followupId);

        Task<bool> RestoreAsync(int followupId);

        Task<LeadFollowupDto?> GetByIdAsync(int followupId);

        Task<IEnumerable<LeadFollowupDto>> GetAllAsync();
        Task<IEnumerable<LeadFollowupDto>> GetByLeadIdAsync(int leadId);
    }
}