
using LeadManagement.Application.DTOs.Enquiry;
using LeadManagement.Application.Interfaces.Repositories.Enquiry;
using LeadManagement.Application.Interfaces.Services.Enquiry;

namespace LeadManagement.Application.Services.Enquiry
{
    public class EnquiryService : IEnquiryService
    {
        private readonly IEnquiryRepository _enquiryRepository;

        public EnquiryService(IEnquiryRepository enquiryRepository)
        {
            _enquiryRepository = enquiryRepository;
        }

        // =====================================================
        // CREATE ENQUIRY
        // =====================================================

        public async Task<int> CreateAsync(EnquiryDto enquiry)
        {
            // Check duplicate email
            if (!string.IsNullOrWhiteSpace(enquiry.EmailAddress))
            {
                bool emailExists =
                    await _enquiryRepository.EmailExistsAsync(
                        enquiry.EmailAddress.Trim());

                if (emailExists)
                {
                    throw new InvalidOperationException(
                        "Email Address already exists.");
                }
            }

            // Check duplicate mobile
            if (!string.IsNullOrWhiteSpace(enquiry.MobileNumber))
            {
                bool mobileExists =
                    await _enquiryRepository.MobileExistsAsync(
                        enquiry.MobileNumber.Trim());

                if (mobileExists)
                {
                    throw new InvalidOperationException(
                        "Mobile Number already exists.");
                }
            }

            return await _enquiryRepository.CreateAsync(enquiry);
        }

        // =====================================================
        // UPDATE ENQUIRY
        // =====================================================

        public async Task<bool> UpdateAsync(UpdateEnquiryDto enquiry)
        {
            // Check duplicate email excluding current enquiry
            if (!string.IsNullOrWhiteSpace(enquiry.EmailAddress))
            {
                bool emailExists =
                    await _enquiryRepository.EmailExistsAsync(
                        enquiry.EmailAddress.Trim(),
                        enquiry.EnquiryId);

                if (emailExists)
                {
                    throw new InvalidOperationException(
                        "Email Address already exists.");
                }
            }

            // Check duplicate mobile excluding current enquiry
            if (!string.IsNullOrWhiteSpace(enquiry.MobileNumber))
            {
                bool mobileExists =
                    await _enquiryRepository.MobileExistsAsync(
                        enquiry.MobileNumber.Trim(),
                        enquiry.EnquiryId);

                if (mobileExists)
                {
                    throw new InvalidOperationException(
                        "Mobile Number already exists.");
                }
            }

            return await _enquiryRepository.UpdateAsync(enquiry);
        }

        // =====================================================
        // GET BY ID
        // =====================================================

        public async Task<EnquiryDto?> GetByIdAsync(int enquiryId)
        {
            return await _enquiryRepository.GetByIdAsync(enquiryId);
        }

        // =====================================================
        // GET ALL
        // =====================================================

        public async Task<IEnumerable<EnquiryDto>> GetAllAsync()
        {
            return await _enquiryRepository.GetAllAsync();
        }

        // =====================================================
        // DELETE
        // =====================================================

        public async Task<bool> DeleteAsync(int enquiryId)
        {
            return await _enquiryRepository.DeleteAsync(enquiryId);
        }

        // =====================================================
        // RESTORE
        // =====================================================

        public async Task<bool> RestoreAsync(int enquiryId)
        {
            return await _enquiryRepository.RestoreAsync(enquiryId);
        }

        // =====================================================
        // GET CANDIDATES
        // =====================================================

        public async Task<IEnumerable<EnquiryDto>> GetCandidatesAsync()
        {
            return await _enquiryRepository.GetCandidatesAsync();
        }
    }
}
