
using LeadManagement.Application.DTOs.EnquiryFollowup;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LeadManagement.Application.Interfaces.Services
{
    public interface IEnquiryFollowupService
    {
        // CREATE
        Task<int> CreateAsync(CreateEnquiryFollowupDto followup);

        // UPDATE
        Task<bool> UpdateAsync(UpdateEnquiryFollowupDto followup);

        // DELETE
        Task<bool> DeleteAsync(int followupId);

        // RESTORE
        Task<bool> RestoreAsync(int followupId);

        // GET BY ID
        Task<EnquiryFollowupDto?> GetByIdAsync(int followupId);

        // GET ALL
        Task<IEnumerable<EnquiryFollowupDto>> GetAllAsync();

        // GET BY ENQUIRY ID
        Task<IEnumerable<EnquiryFollowupDto>> GetByEnquiryIdAsync(int enquiryId);
        // CHECK ENQUIRY EXISTS
        Task<bool> EnquiryExistsAsync(int enquiryId);
    }
}
