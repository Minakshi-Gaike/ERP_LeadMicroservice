
using LeadManagement.Application.DTOs.LeadSource;
using LeadManagement.Application.Interfaces.Repositories.LeadSource;
using LeadManagement.Application.Interfaces.Services;
using LeadManagement.Domain.Entities.LeadSource;
using Microsoft.Extensions.Logging;

namespace LeadManagement.Application.Services
{
    public class LeadSourceService : ILeadSourceService
    {
        private readonly ILeadSourceRepository _sourceRepository;
        private readonly ILogger<LeadSourceService> _logger;

        public LeadSourceService(
            ILeadSourceRepository sourceRepository,
            ILogger<LeadSourceService> logger)
        {
            _sourceRepository = sourceRepository;
            _logger = logger;
        }

        // CREATE
        public async Task<int> CreateAsync(CreateLeadSourceDto source)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            _logger.LogInformation(
                "Creating lead source. SourceName: {SourceName}",
                source.SourceName);

            if (string.IsNullOrWhiteSpace(source.SourceName))
                throw new ArgumentException("Source name is required.");

            var sourceName = source.SourceName.Trim();

            if (sourceName.Length < 2 || sourceName.Length > 100)
                throw new ArgumentException(
                    "Source name must be between 2 and 100 characters.");

            if (await _sourceRepository.SourceNameExistsAsync(sourceName))
            {
                _logger.LogWarning(
                    "Duplicate lead source name: {SourceName}",
                    sourceName);

                throw new InvalidOperationException(
                    "A lead source with this name already exists.");
            }

            var entity = new TblLeadSource
            {
                SourceName = sourceName,
                Flag = 0
            };

            var sourceId = await _sourceRepository.InsertAsync(entity);

            _logger.LogInformation(
                "Lead source created successfully. SourceId: {SourceId}",
                sourceId);

            return sourceId;
        }

        // UPDATE
        public async Task<bool> UpdateAsync(
            int sourceId,
            UpdateLeadSourceDto source)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            _logger.LogInformation(
                "Updating lead source. SourceId: {SourceId}",
                sourceId);

            if (sourceId <= 0)
                throw new ArgumentException("Invalid source ID.");

            if (string.IsNullOrWhiteSpace(source.SourceName))
                throw new ArgumentException("Source name is required.");

            var sourceName = source.SourceName.Trim();

            if (sourceName.Length < 2 || sourceName.Length > 100)
                throw new ArgumentException(
                    "Source name must be between 2 and 100 characters.");

            if (await _sourceRepository.SourceNameExistsAsync(
                sourceName, sourceId))
            {
                _logger.LogWarning(
                    "Duplicate lead source name: {SourceName}",
                    sourceName);

                throw new InvalidOperationException(
                    "Another lead source with this name already exists.");
            }

            var entity = new TblLeadSource
            {
                SourceId = sourceId,
                SourceName = sourceName
            };

            var result = await _sourceRepository.UpdateAsync(entity);

            if (result)
            {
                _logger.LogInformation(
                    "Lead source updated successfully. SourceId: {SourceId}",
                    sourceId);
            }
            else
            {
                _logger.LogWarning(
                    "Lead source not found for update. SourceId: {SourceId}",
                    sourceId);
            }

            return result;
        }

        // DELETE
        public async Task<bool> DeleteAsync(int sourceId)
        {
            if (sourceId <= 0)
                throw new ArgumentException("Invalid source ID.");

            _logger.LogInformation(
                "Deleting lead source. SourceId: {SourceId}", sourceId);

            var result = await _sourceRepository.DeleteAsync(sourceId);

            return result;
        }

        // RESTORE
        public async Task<bool> RestoreAsync(int sourceId)
        {
            if (sourceId <= 0)
                throw new ArgumentException("Invalid source ID.");

            _logger.LogInformation(
                "Restoring lead source. SourceId: {SourceId}", sourceId);

            var result = await _sourceRepository.RestoreAsync(sourceId);

            return result;
        }

        // GET BY ID
        public async Task<LeadSourceDto?> GetByIdAsync(int sourceId)
        {
            if (sourceId <= 0)
                throw new ArgumentException("Invalid source ID.");

            _logger.LogInformation(
                "Getting lead source. SourceId: {SourceId}", sourceId);

            var entity = await _sourceRepository.GetByIdAsync(sourceId);

            if (entity == null)
                return null;

            return new LeadSourceDto
            {
                SourceId = entity.SourceId,
                SourceName = entity.SourceName,
                Flag = entity.Flag
            };
        }

        // GET ALL
        public async Task<IEnumerable<LeadSourceDto>> GetAllAsync()
        {
            _logger.LogInformation("Getting all active lead sources.");

            var entities = await _sourceRepository.GetAllAsync();

            return entities.Select(entity => new LeadSourceDto
            {
                SourceId = entity.SourceId,
                SourceName = entity.SourceName,
                Flag = entity.Flag
            });
        }
    }
}
