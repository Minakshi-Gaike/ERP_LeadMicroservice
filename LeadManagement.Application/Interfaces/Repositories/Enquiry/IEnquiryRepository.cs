
using LeadManagement.Application.DTOs.Enquiry;

namespace LeadManagement.Application.Interfaces.Repositories.Enquiry
{
    public interface IEnquiryRepository
    {
        // CREATE
        Task<int> CreateAsync(CreateEnquiryDto enquiry);

        // UPDATE
        Task<bool> UpdateAsync(int EnquiryId, UpdateEnquiryDto enquiry);

        // CHECK DUPLICATE EMAIL
        Task<bool> EmailExistsAsync(
            string emailAddress,
            int? excludeEnquiryId = null);

        // CHECK DUPLICATE MOBILE
        Task<bool> MobileExistsAsync(
            string mobileNumber,
            int? excludeEnquiryId = null);

        // GET BY ID
        Task<EnquiryDto?> GetByIdAsync(int enquiryId);

        // GET ALL
        Task<IEnumerable<EnquiryDto>> GetAllAsync();

        // GET DELETED ENQUIRIES
        Task<IEnumerable<EnquiryDto>> GetDeletedEnquiriesAsync();

        // DELETE
        Task<bool> DeleteAsync(int enquiryId);

        // RESTORE
        Task<bool> RestoreAsync(int enquiryId);

        // GET CANDIDATES
        Task<IEnumerable<EnquiryDto>> GetCandidatesAsync();
    }
}
