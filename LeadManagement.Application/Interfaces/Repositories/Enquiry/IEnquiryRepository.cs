using LeadManagement.Application.DTOs.Enquiry;

namespace LeadManagement.Application.Interfaces.Repositories.Enquiry
{
    public interface IEnquiryRepository
    {
        Task<int> CreateAsync(EnquiryDto enquiry);

        Task<bool> UpdateAsync(UpdateEnquiryDto enquiry);

        Task<EnquiryDto?> GetByIdAsync(int enquiryId);

        Task<IEnumerable<EnquiryDto>> GetAllAsync();

        Task<bool> DeleteAsync(int enquiryId);

        Task<bool> RestoreAsync(int enquiryId);

        Task<IEnumerable<EnquiryDto>> GetCandidatesAsync();
    }
}