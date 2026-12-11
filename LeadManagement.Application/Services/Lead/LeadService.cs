using LeadManagement.Application.DTOs.Lead;
using LeadManagement.Application.Interfaces.Repositories.Lead;
using LeadManagement.Application.Interfaces.Services.Lead;
using LeadManagement.Domain.Entities;
using LeadManagement.Domain.Entities.Lead;
using Microsoft.Extensions.Logging;
using System.Net.Mail;

namespace LeadManagement.Application.Services.Lead
{
    public class LeadService : ILeadService
    {
        private readonly ILeadRepository _leadRepository;
        private readonly ILogger<LeadService> _logger;

        public LeadService(
            ILeadRepository leadRepository,
            ILogger<LeadService> logger)
        {
            _leadRepository = leadRepository;
            _logger = logger;
        }

        // =====================================================
        // CREATE
        // =====================================================


        public async Task<int> CreateAsync(CreateLeadDto lead)
        {
            _logger.LogInformation(
                "Creating new lead. Email: {Email}, Mobile: {Mobile}, SourceId: {SourceId}",
                lead.EmailAddress,
                lead.MobileNumber,
                lead.SourceId);

            if (await _leadRepository.EmailExistsAsync(
                lead.EmailAddress!.Trim()))
            {
                throw new InvalidOperationException(
                    "A lead with this email address already exists.");
            }

            if (await _leadRepository.MobileExistsAsync(
                lead.MobileNumber!.Trim()))
            {
                throw new InvalidOperationException(
                    "A lead with this mobile number already exists.");
            }

            var entity = new TblLead
            {
                CandidateName = lead.CandidateName!.Trim(),
                EmailAddress = lead.EmailAddress.Trim(),
                MobileNumber = lead.MobileNumber.Trim(),
                TrainingType = lead.TrainingType?.Trim(),
                Description = lead.Description?.Trim(),
                Status = lead.Status?.Trim(),
                LeadDate = lead.LeadDate,
                SourceId = lead.SourceId
            };

            var leadId = await _leadRepository.InsertAsync(entity);

            _logger.LogInformation(
                "Lead created successfully. LeadId: {LeadId}",
                leadId);

            return leadId;
        }

        // =====================================================
        // UPDATE
        // =====================================================

            public async Task<bool> UpdateAsync(UpdateLeadDto lead)
        {
            _logger.LogInformation(
                "Updating lead. LeadId: {LeadId}, SourceId: {SourceId}",
                lead.LeadId,
                lead.SourceId);

            // VALIDATE LEAD ID
            if (lead.LeadId <= 0)
            {
                throw new ArgumentException("Invalid Lead ID.");
            }

            // CHECK ACTIVE LEAD
            var existingLead =
                await _leadRepository.GetByIdAsync(lead.LeadId);

            if (existingLead == null)
            {
                _logger.LogWarning(
                    "Lead not found or deleted. LeadId: {LeadId}",
                    lead.LeadId);

                return false;
            }

            // CHECK DUPLICATE EMAIL
            if (await _leadRepository.EmailExistsAsync(
                lead.EmailAddress!.Trim(),
                lead.LeadId))
            {
                throw new InvalidOperationException(
                    "Another lead with this email address already exists.");
            }

            // CHECK DUPLICATE MOBILE
            if (await _leadRepository.MobileExistsAsync(
                lead.MobileNumber!.Trim(),
                lead.LeadId))
            {
                throw new InvalidOperationException(
                    "Another lead with this mobile number already exists.");
            }

            var entity = new TblLead
            {
                LeadId = lead.LeadId,
                CandidateName = lead.CandidateName!.Trim(),
                EmailAddress = lead.EmailAddress.Trim(),
                MobileNumber = lead.MobileNumber.Trim(),
                TrainingType = lead.TrainingType?.Trim(),
                Description = lead.Description?.Trim(),
                Status = lead.Status?.Trim(),
                LeadDate = lead.LeadDate,
                SourceId = lead.SourceId
            };

            var result = await _leadRepository.UpdateAsync(entity);

            if (result)
            {
                _logger.LogInformation(
                    "Lead updated successfully. LeadId: {LeadId}",
                    lead.LeadId);
            }

            return result;
        }



        // =====================================================
        // DELETE
        // =====================================================

        public async Task<bool> DeleteAsync(int leadId)
        {
            _logger.LogInformation(
                "Deleting lead. LeadId: {LeadId}",
                leadId);

            if (leadId <= 0)
                throw new ArgumentException(
                    "Invalid lead ID.");

            var result =
                await _leadRepository.DeleteAsync(leadId);

            if (result)
            {
                _logger.LogInformation(
                    "Lead deleted successfully. LeadId: {LeadId}",
                    leadId);
            }
            else
            {
                _logger.LogWarning(
                    "Lead delete failed or lead not found. LeadId: {LeadId}",
                    leadId);
            }

            return result;
        }

        // =====================================================
        // RESTORE
        // =====================================================

        public async Task<bool> RestoreAsync(int leadId)
        {
            _logger.LogInformation(
                "Restoring lead. LeadId: {LeadId}",
                leadId);

            if (leadId <= 0)
                throw new ArgumentException(
                    "Invalid lead ID.");

            var result =
                await _leadRepository.RestoreAsync(leadId);

            if (result)
            {
                _logger.LogInformation(
                    "Lead restored successfully. LeadId: {LeadId}",
                    leadId);
            }
            else
            {
                _logger.LogWarning(
                    "Lead restore failed or lead not found. LeadId: {LeadId}",
                    leadId);
            }

            return result;
        }

        // =====================================================
        // GET BY ID
        // =====================================================

        public async Task<LeadDto?> GetByIdAsync(int leadId)
        {
            _logger.LogInformation(
                "Getting lead by ID. LeadId: {LeadId}",
                leadId);

            if (leadId <= 0)
                throw new ArgumentException(
                    "Invalid lead ID.");

            var entity =
                await _leadRepository.GetByIdAsync(leadId);

            if (entity == null)
            {
                _logger.LogWarning(
                    "Lead not found. LeadId: {LeadId}",
                    leadId);

                return null;
            }

            return new LeadDto
            {
                LeadId = entity.LeadId,
                CandidateName = entity.CandidateName,
                EmailAddress = entity.EmailAddress,
                MobileNumber = entity.MobileNumber,
                TrainingType = entity.TrainingType,
                Description = entity.Description,
                Status = entity.Status,
                LeadDate = entity.LeadDate,
                SourceId = entity.SourceId,
                SourceName = entity.SourceName
            };
        }

        // =====================================================
        // GET ALL
        // =====================================================

        public async Task<IEnumerable<LeadDto>> GetAllAsync()
        {
            _logger.LogInformation(
                "Getting all active leads.");

            var entities =
                await _leadRepository.GetAllAsync();

            _logger.LogInformation(
                "Retrieved {Count} leads.",
                entities.Count());

            return entities.Select(entity => new LeadDto
            {
                LeadId = entity.LeadId,
                CandidateName = entity.CandidateName,
                EmailAddress = entity.EmailAddress,
                MobileNumber = entity.MobileNumber,
                TrainingType = entity.TrainingType,
                Description = entity.Description,
                Status = entity.Status,
                LeadDate = entity.LeadDate,
                SourceId = entity.SourceId,
                SourceName = entity.SourceName
            });
        }

        // =====================================================
        // GET BY SOURCE ID
        // =====================================================

        public async Task<IEnumerable<LeadDto>> GetBySourceIdAsync(
            int sourceId)
        {
            _logger.LogInformation(
                "Getting leads by SourceId. SourceId: {SourceId}",
                sourceId);

            if (sourceId <= 0)
                throw new ArgumentException(
                    "Invalid source ID.");

            var entities =
                await _leadRepository.GetBySourceIdAsync(sourceId);

            _logger.LogInformation(
                "Retrieved {Count} leads for SourceId: {SourceId}",
                entities.Count(),
                sourceId);

            return entities.Select(entity => new LeadDto
            {
                LeadId = entity.LeadId,
                CandidateName = entity.CandidateName,
                EmailAddress = entity.EmailAddress,
                MobileNumber = entity.MobileNumber,
                TrainingType = entity.TrainingType,
                Description = entity.Description,
                Status = entity.Status,
                LeadDate = entity.LeadDate,
                SourceId = entity.SourceId,
                SourceName = entity.SourceName
            });
        }

        // =====================================================
        // EMAIL VALIDATION
        // =====================================================

        private bool IsValidEmail(string email)
        {
            try
            {
                var mailAddress = new MailAddress(email);

                return mailAddress.Address.Equals(
                    email,
                    StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        // =====================================================
        // MOBILE VALIDATION
        // =====================================================

        private bool IsValidMobile(string mobile)
        {
            return mobile.Length == 10 &&
                   mobile.All(char.IsDigit);
        }

        // =====================================================
        // GET DELETED LEADS
        // =====================================================

        public async Task<IEnumerable<LeadDto>> GetDeletedLeadsAsync()
        {
            _logger.LogInformation(
                "Getting all deleted leads.");

            var entities =
                await _leadRepository.GetDeletedLeadsAsync();

            _logger.LogInformation(
                "Retrieved {Count} deleted leads.",
                entities.Count());

            return entities.Select(entity => new LeadDto
            {
                LeadId = entity.LeadId,
                CandidateName = entity.CandidateName,
                EmailAddress = entity.EmailAddress,
                MobileNumber = entity.MobileNumber,
                TrainingType = entity.TrainingType,
                Description = entity.Description,
                Status = entity.Status,
                LeadDate = entity.LeadDate,
                SourceId = entity.SourceId,
                SourceName = entity.SourceName
            });
        }

    }
}