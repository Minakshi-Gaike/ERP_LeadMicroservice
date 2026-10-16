using StudentManagementv1.Application.DTOs.StudentQualification;
using StudentManagementv1.Application.Exceptions;
using StudentManagementv1.Application.Interfaces;
using StudentManagementv1.Application.Interfaces.StudentQualification;
using StudentManagementv1.Application.Contracts;

namespace StudentManagementv1.Infrastructure.Services.StudentQualification
{
    public class StudentQualificationService : IStudentQualificationService
    {
        private readonly IGenericRepository _repository;

        private const string StoredProcedure =
            "erpsystem.sp_tblstudent_qualifications";

        public StudentQualificationService(IGenericRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<StudentQualificationResponseDto>> GetAllAsync()
        {
            return await _repository.ExecuteQueryAsync<StudentQualificationResponseDto>(
                StoredProcedure,
                new StoredProcedureParameter
                {
                    Name = "@Type",
                    Value = "GetAll"
                });
        }

        public async Task<StudentQualificationResponseDto> GetByIdAsync(
            int qualificationId)
        {
            if (qualificationId <= 0)
            {
                throw new BadRequestException(
                    "Please provide a valid qualification ID greater than zero.");
            }

            var result =
                await _repository.ExecuteQueryAsync<StudentQualificationResponseDto>(
                    StoredProcedure,
                    new StoredProcedureParameter
                    {
                        Name = "@Type",
                        Value = "GetById"
                    },
                    new StoredProcedureParameter
                    {
                        Name = "@qualification_id",
                        Value = qualificationId
                    });

            var qualification = result.FirstOrDefault();

            if (qualification == null)
            {
                throw new NotFoundException(
                    $"Student qualification with ID {qualificationId} was not found.");
            }

            return qualification;
        }

        public async Task<StudentQualificationResponseDto> UpdateAsync(int qualificationId,
            UpdateStudentQualificationDto request)
        {
            if (qualificationId <= 0)
            {
                throw new BadRequestException(
                    "Please provide a valid qualification ID greater than zero.");
            }

            if (request == null)
            {
                throw new BadRequestException(
                    "Student qualification details are required.");
            }

            // Confirm that the qualification exists and is active.
            await GetByIdAsync(qualificationId);

            if (request.StudentId == null || request.StudentId <= 0)
            {
                throw new BadRequestException(
                    "Please provide a valid student ID.");
            }

            if (string.IsNullOrWhiteSpace(request.Qualification))
            {
                throw new BadRequestException(
                    "Qualification is required.");
            }

            if (request.PassingYear == null ||
                request.PassingYear < 1900 ||
                request.PassingYear > 2100)
            {
                throw new BadRequestException(
                    "Please provide a valid passing year.");
            }

            if (string.IsNullOrWhiteSpace(request.University))
            {
                throw new BadRequestException(
                    "University is required.");
            }

            if (string.IsNullOrWhiteSpace(request.Medium))
            {
                throw new BadRequestException(
                    "Medium is required.");
            }

            if (request.Percentage == null ||
                request.Percentage < 0 ||
                request.Percentage > 100)
            {
                throw new BadRequestException(
                    "Percentage must be between 0 and 100.");
            }

            await _repository.ExecuteNonQueryAsync(
                StoredProcedure,
                new StoredProcedureParameter
                {
                    Name = "@Type",
                    Value = "Update"
                },
                new StoredProcedureParameter
                {
                    Name = "@qualification_id",
                    Value = qualificationId
                },
                new StoredProcedureParameter
                {
                    Name = "@student_id",
                    Value = request.StudentId
                },
                new StoredProcedureParameter
                {
                    Name = "@qualification",
                    Value = request.Qualification.Trim()
                },
                new StoredProcedureParameter
                {
                    Name = "@passing_year",
                    Value = request.PassingYear
                },
                new StoredProcedureParameter
                {
                    Name = "@university",
                    Value = request.University.Trim()
                },
                new StoredProcedureParameter
                {
                    Name = "@medium",
                    Value = request.Medium.Trim()
                },
                new StoredProcedureParameter
                {
                    Name = "@percentage",
                    Value = request.Percentage
                });

            return await GetByIdAsync(qualificationId);
        }

        public async Task DeleteAsync(int qualificationId)
        {
            if (qualificationId <= 0)
            {
                throw new BadRequestException(
                    "Please provide a valid qualification ID greater than zero.");
            }

            // Confirm that the qualification exists and is active.
            await GetByIdAsync(qualificationId);

            await _repository.ExecuteNonQueryAsync(
                StoredProcedure,
                new StoredProcedureParameter
                {
                    Name = "@Type",
                    Value = "Delete"
                },
                new StoredProcedureParameter
                {
                    Name = "@qualification_id",
                    Value = qualificationId
                });
        }

        public async Task<StudentQualificationResponseDto> RestoreAsync(int qualificationId)
        {
            if (qualificationId <= 0)
            {
                throw new BadRequestException(
                    "Please provide a valid qualification ID greater than zero.");
            }

            var result =
                await _repository.ExecuteQueryAsync<RestoreQualificationResultDto>(
                    StoredProcedure,
                    new StoredProcedureParameter
                    {
                        Name = "@Type",
                        Value = "Restore"
                    },
                    new StoredProcedureParameter
                    {
                        Name = "@qualification_id",
                        Value = qualificationId
                    });

            var resultCode = result.FirstOrDefault()?.ResultCode;

            if (resultCode == 0)
            {
                throw new NotFoundException(
                    $"Student qualification with ID {qualificationId} was not found.");
            }

            if (resultCode == 2)
            {
                throw new ConflictException(
                    $"Student qualification with ID {qualificationId} is already active and cannot be restored.");
            }

            if (resultCode != 1)
            {
                throw new InvalidOperationException(
                    "The student qualification restore operation could not be completed.");
            }

            return await GetByIdAsync(qualificationId);
        }
    }
}
