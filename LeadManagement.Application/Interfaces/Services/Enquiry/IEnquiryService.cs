using LeadManagement.Application.DTOs.Enquiry;

namespace LeadManagement.Application.Interfaces.Services.Enquiry
{
    public interface IEnquiryService
    {
        Task<int> CreateAsync(CreateEnquiryDto enquiry);

        Task<bool> UpdateAsync(int EnquiryId, UpdateEnquiryDto enquiry);

        Task<EnquiryDto?> GetByIdAsync(int enquiryId);

        Task<IEnumerable<EnquiryDto>> GetAllAsync();

        Task<bool> DeleteAsync(int enquiryId);

        Task<bool> RestoreAsync(int enquiryId);

        Task<IEnumerable<EnquiryDto>> GetCandidatesAsync();
        Task<IEnumerable<EnquiryDto>> GetDeletedEnquiriesAsync();
    }
}