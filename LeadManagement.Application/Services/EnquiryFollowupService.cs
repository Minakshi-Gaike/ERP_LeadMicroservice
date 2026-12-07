
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using LeadManagement.Application.DTOs.EnquiryFollowup;
using LeadManagement.Application.Interfaces.Repositories.EnquiryFollowup;
using LeadManagement.Application.Interfaces.Services;
using LeadManagement.Domain.Entities.EnquiryFollowup;
using Microsoft.Extensions.Logging;

namespace LeadManagement.Application.Services
{
    public class EnquiryFollowupService : IEnquiryFollowupService
    {
        private readonly IEnquiryFollowupRepository _followupRepository;
        private readonly ILogger<EnquiryFollowupService> _logger;

        private static readonly HashSet<string> AllowedStatuses =
            new(StringComparer.OrdinalIgnoreCase)
            {
                "Hot",
                "Cold",
                "Warm",
                "Completed",
                "Cancelled",
                "Rescheduled",
                "Pending",
                "Call Back",
                "Contacted",
                "Not Reachable",
                "Interested",
                "Not Interested",
                "Demo Scheduled",
                "Demo Completed",
                "Negotiation",
                "Payment Issue",
                "Converted",
                "Other"
            };

        public EnquiryFollowupService(
            IEnquiryFollowupRepository followupRepository,
            ILogger<EnquiryFollowupService> logger)
        {
            _followupRepository = followupRepository;
            _logger = logger;
        }

        // =====================================================
        // COMMON VALIDATION
        // =====================================================

        private static void ValidateStatus(string? status)
        {
            if (string.IsNullOrWhiteSpace(status))
                throw new ArgumentException("Follow-up status is required.");

            if (!AllowedStatuses.Contains(status.Trim()))
            {
                throw new ArgumentException(
                    "Invalid follow-up status. Please use an allowed status.");
            }
        }

        private static void ValidateFollowupDetails(
            int? enquiryId,
            int? sourceId,
            DateTime? followUpDate,
            string? followUpBy,
            string? description,
            string? status,
            DateTime? nextFollowupDate)
        {
            if (!enquiryId.HasValue || enquiryId.Value <= 0)
                throw new ArgumentException("Invalid enquiry ID.");

            if (!followUpDate.HasValue)
                throw new ArgumentException("Follow-up date is required.");

            if (string.IsNullOrWhiteSpace(followUpBy))
                throw new ArgumentException("Follow-up by is required.");

            if (followUpBy.Trim().Length > 100)
                throw new ArgumentException(
                    "Follow-up by cannot exceed 100 characters.");

            if (!string.IsNullOrWhiteSpace(description) &&
                description.Length > 8000)
            {
                throw new ArgumentException(
                    "Description cannot exceed 8000 characters.");
            }

            ValidateStatus(status);

            if (nextFollowupDate.HasValue &&
                nextFollowupDate.Value.Date < followUpDate.Value.Date)
            {
                throw new ArgumentException(
                    "Next follow-up date cannot be earlier than follow-up date.");
            }

            if (sourceId.HasValue && sourceId.Value <= 0)
                throw new ArgumentException("Invalid source ID.");
        }

        // =====================================================
        // CREATE
        // =====================================================

        public async Task<int> CreateAsync(
            CreateEnquiryFollowupDto followup)
        {
            ArgumentNullException.ThrowIfNull(followup);

            _logger.LogInformation(
                "Creating enquiry follow-up. EnquiryId: {EnquiryId}",
                followup.EnquiryId);

            ValidateFollowupDetails(
                followup.EnquiryId,
                followup.SourceId,
                followup.FollowUpDate,
                followup.FollowUpBy,
                followup.Description,
                followup.Status,
                followup.NextFollowupDate);

            var entity = new TblEnquiryFollowup
            {
                EnquiryId = followup.EnquiryId,
                SourceId = followup.SourceId,
                FollowUpDate = followup.FollowUpDate,
                FollowUpBy = followup.FollowUpBy!.Trim(),
                Description = followup.Description?.Trim(),
                Status = followup.Status!.Trim(),
                NextFollowupDate = followup.NextFollowupDate
            };

            var followupId =
                await _followupRepository.InsertAsync(entity);

            _logger.LogInformation(
                "Enquiry follow-up created successfully. FollowupId: {FollowupId}",
                followupId);

            return followupId;
        }

        // =====================================================
        // UPDATE
        // =====================================================

        public async Task<bool> UpdateAsync(
            UpdateEnquiryFollowupDto followup)
        {
            ArgumentNullException.ThrowIfNull(followup);

            _logger.LogInformation(
                "Updating enquiry follow-up. FollowupId: {FollowupId}",
                followup.FollowupId);

            if (followup.FollowupId <= 0)
                throw new ArgumentException("Invalid follow-up ID.");

            ValidateFollowupDetails(
                followup.EnquiryId,
                followup.SourceId,
                followup.FollowUpDate,
                followup.FollowUpBy,
                followup.Description,
                followup.Status,
                followup.NextFollowupDate);

            var entity = new TblEnquiryFollowup
            {
                FollowupId = followup.FollowupId,
                EnquiryId = followup.EnquiryId,
                SourceId = followup.SourceId,
                FollowUpDate = followup.FollowUpDate,
                FollowUpBy = followup.FollowUpBy!.Trim(),
                Description = followup.Description?.Trim(),
                Status = followup.Status!.Trim(),
                NextFollowupDate = followup.NextFollowupDate
            };

            var result =
                await _followupRepository.UpdateAsync(entity);

            if (!result)
            {
                _logger.LogWarning(
                    "Enquiry follow-up not found for update. FollowupId: {FollowupId}",
                    followup.FollowupId);

                throw new KeyNotFoundException("Follow-up not found.");
            }

            _logger.LogInformation(
                "Enquiry follow-up updated successfully. FollowupId: {FollowupId}",
                followup.FollowupId);

            return true;
        }

        // =====================================================
        // DELETE
        // =====================================================

        public async Task<bool> DeleteAsync(int followupId)
        {
            _logger.LogInformation(
                "Deleting enquiry follow-up. FollowupId: {FollowupId}",
                followupId);

            if (followupId <= 0)
                throw new ArgumentException("Invalid follow-up ID.");

            var result =
                await _followupRepository.DeleteAsync(followupId);

            if (!result)
            {
                _logger.LogWarning(
                    "Enquiry follow-up not found for deletion. FollowupId: {FollowupId}",
                    followupId);

                throw new KeyNotFoundException("Follow-up not found.");
            }

            _logger.LogInformation(
                "Enquiry follow-up deleted successfully. FollowupId: {FollowupId}",
                followupId);

            return true;
        }

        // =====================================================
        // RESTORE
        // =====================================================

        public async Task<bool> RestoreAsync(int followupId)
        {
            _logger.LogInformation(
                "Restoring enquiry follow-up. FollowupId: {FollowupId}",
                followupId);

            if (followupId <= 0)
                throw new ArgumentException("Invalid follow-up ID.");

            var result =
                await _followupRepository.RestoreAsync(followupId);

            if (!result)
            {
                _logger.LogWarning(
                    "Deleted enquiry follow-up not found for restore. FollowupId: {FollowupId}",
                    followupId);

                throw new KeyNotFoundException(
                    "Deleted follow-up not found.");
            }

            _logger.LogInformation(
                "Enquiry follow-up restored successfully. FollowupId: {FollowupId}",
                followupId);

            return true;
        }

        // =====================================================
        // GET BY ID
        // =====================================================

        public async Task<EnquiryFollowupDto?> GetByIdAsync(int followupId)
        {
            _logger.LogInformation(
                "Getting enquiry follow-up by ID. FollowupId: {FollowupId}",
                followupId);

            if (followupId <= 0)
                throw new ArgumentException("Invalid follow-up ID.");

            var entity =
                await _followupRepository.GetByIdAsync(followupId);

            if (entity == null)
            {
                _logger.LogWarning(
                    "Enquiry follow-up not found. FollowupId: {FollowupId}",
                    followupId);

                return null;
            }

            return new EnquiryFollowupDto
            {
                FollowupId = entity.FollowupId,
                CandidateName = entity.CandidateName,
                EnquiryId = entity.EnquiryId,
                SourceId = entity.SourceId,
                SourceName = entity.SourceName,
                FollowUpDate = entity.FollowUpDate,
                FollowUpBy = entity.FollowUpBy,
                Description = entity.Description,
                Status = entity.Status,
                NextFollowupDate = entity.NextFollowupDate
            };
        }

        // =====================================================
        // GET ALL
        // =====================================================

        public async Task<IEnumerable<EnquiryFollowupDto>> GetAllAsync()
        {
            _logger.LogInformation(
                "Getting all active enquiry follow-ups.");

            var entities =
                await _followupRepository.GetAllAsync();

            var followups = entities.Select(entity =>
                new EnquiryFollowupDto
                {
                    FollowupId = entity.FollowupId,
                    CandidateName = entity.CandidateName,
                    EnquiryId = entity.EnquiryId,
                    SourceId = entity.SourceId,
                    SourceName = entity.SourceName,
                    FollowUpDate = entity.FollowUpDate,
                    FollowUpBy = entity.FollowUpBy,
                    Description = entity.Description,
                    Status = entity.Status,
                    NextFollowupDate = entity.NextFollowupDate
                }).ToList();

            _logger.LogInformation(
                "Retrieved {Count} enquiry follow-ups.",
                followups.Count);

            return followups;
        }

        // =====================================================
        // GET BY ENQUIRY ID
        // =====================================================

        public async Task<IEnumerable<EnquiryFollowupDto>> GetByEnquiryIdAsync(
            int enquiryId)
        {
            _logger.LogInformation(
                "Getting enquiry follow-ups by EnquiryId: {EnquiryId}",
                enquiryId);

            if (enquiryId <= 0)
                throw new ArgumentException("Invalid enquiry ID.");

            var entities =
                await _followupRepository.GetByEnquiryIdAsync(enquiryId);

            var followups = entities.Select(entity =>
                new EnquiryFollowupDto
                {
                    FollowupId = entity.FollowupId,
                    CandidateName = entity.CandidateName,
                    EnquiryId = entity.EnquiryId,
                    SourceId = entity.SourceId,
                    SourceName = entity.SourceName,
                    FollowUpDate = entity.FollowUpDate,
                    FollowUpBy = entity.FollowUpBy,
                    Description = entity.Description,
                    Status = entity.Status,
                    NextFollowupDate = entity.NextFollowupDate
                }).ToList();

            _logger.LogInformation(
                "Retrieved {Count} enquiry follow-ups for EnquiryId: {EnquiryId}",
                followups.Count,
                enquiryId);

            return followups;
        }
        public async Task<bool> EnquiryExistsAsync(int enquiryId)
        {
            if (enquiryId <= 0)
                return false;

            return await _followupRepository.EnquiryExistsAsync(enquiryId);
        }
    }
}
