using LeadManagement.Application.DTOs.Qualification;
using LeadManagement.Application.Interfaces.Repositories.Qualification;
using LeadManagement.Application.Interfaces.Services;
using LeadManagement.Domain.Entities;

namespace LeadManagement.Application.Services
{
    public class QualificationService : IQualificationService
    {
        private readonly IQualificationRepository _repository;

        public QualificationService(IQualificationRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> CreateAsync(CreateQualificationDto qualification)
        {
            if (string.IsNullOrWhiteSpace(qualification.Qualification))
                throw new ArgumentException("Qualification is required.");

            if (qualification.Qualification.Length > 100)
                throw new ArgumentException("Qualification cannot exceed 100 characters.");

            var entity = new TblQualification
            {
                Qualification = qualification.Qualification.Trim(),
                Flag = 0
            };

            return await _repository.InsertAsync(entity);
        }

        public async Task<bool> UpdateAsync(
            int qualificationId,
            UpdateQualificationDto qualification)
        {
            if (qualificationId <= 0)
                throw new ArgumentException("Invalid qualification ID.");

            if (string.IsNullOrWhiteSpace(qualification.Qualification))
                throw new ArgumentException("Qualification is required.");

            if (qualification.Qualification.Length > 100)
                throw new ArgumentException("Qualification cannot exceed 100 characters.");

            var existing = await _repository.GetByIdAsync(qualificationId);

            if (existing == null || existing.Flag != 0)
                return false;

            var entity = new TblQualification
            {
                QualificationId = qualificationId,
                Qualification = qualification.Qualification.Trim(),
                Flag = existing.Flag
            };

            return await _repository.UpdateAsync(entity);
        }

        public async Task<bool> DeleteAsync(int qualificationId)
        {
            if (qualificationId <= 0)
                throw new ArgumentException("Invalid qualification ID.");

            return await _repository.DeleteAsync(qualificationId);
        }

        public async Task<bool> RestoreAsync(int qualificationId)
        {
            if (qualificationId <= 0)
                throw new ArgumentException("Invalid qualification ID.");

            return await _repository.RestoreAsync(qualificationId);
        }

        public async Task<QualificationDto?> GetByIdAsync(int qualificationId)
        {
            if (qualificationId <= 0)
                throw new ArgumentException("Invalid qualification ID.");

            var entity = await _repository.GetByIdAsync(qualificationId);

            if (entity == null)
                return null;

            return new QualificationDto
            {
                QualificationId = entity.QualificationId,
                Qualification = entity.Qualification
            };
        }

        public async Task<IEnumerable<QualificationDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();

            return entities.Select(entity => new QualificationDto
            {
                QualificationId = entity.QualificationId,
                Qualification = entity.Qualification
            });
        }
    }
}