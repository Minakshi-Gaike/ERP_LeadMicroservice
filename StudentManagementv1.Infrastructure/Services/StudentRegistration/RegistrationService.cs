using StudentManagementv1.Application.DTOs.StudentRegistration;
using StudentManagementv1.Application.Exceptions;
using StudentManagementv1.Application.Interfaces.StudentRegistration;
using StudentManagementv1.Application.Interfaces;
using StudentManagementv1.Application.Contracts;

namespace StudentManagementv1.Infrastructure.Services.StudentRegistration
{
    public class RegistrationService : IRegistrationService
    {
        private readonly IGenericRepository _repository;

        private const string StoredProcedure =
            "erpsystem.sp_tblstudent_registrations";

        public RegistrationService(IGenericRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<RegistrationResponseDto>> GetAllAsync()
        {
            return await _repository.ExecuteQueryAsync<RegistrationResponseDto>(
                StoredProcedure,
                new StoredProcedureParameter
                {
                    Name = "@Type",
                    Value = "GetAll"
                });
        }

        public async Task<RegistrationResponseDto> GetByIdAsync(
            int registrationId)
        {
            if (registrationId <= 0)
            {
                throw new BadRequestException(
                    "Please provide a valid registration ID greater than zero.");
            }

            var result =
                await _repository.ExecuteQueryAsync<RegistrationResponseDto>(
                    StoredProcedure,
                    new StoredProcedureParameter
                    {
                        Name = "@Type",
                        Value = "GetById"
                    },
                    new StoredProcedureParameter
                    {
                        Name = "@registration_id",
                        Value = registrationId
                    });

            var registration = result.FirstOrDefault();

            if (registration == null)
            {
                throw new NotFoundException(
                    $"Student registration with ID {registrationId} was not found.");
            }

            return registration;
        }

        public async Task<RegistrationResponseDto> UpdateAsync(int registrationId,
             UpdateRegistrationDto request)
        {
            if (registrationId <= 0)
            {
                throw new BadRequestException(
                    "Please provide a valid registration ID greater than zero.");
            }

            if (request == null)
            {
                throw new BadRequestException(
                    "Student registration details are required.");
            }

            // Confirm that the registration exists and is active.
            await GetByIdAsync(registrationId);

            if (request.StudentId == null || request.StudentId <= 0)
            {
                throw new BadRequestException(
                    "Please provide a valid student ID.");
            }

            if (request.CourseId == null || request.CourseId <= 0)
            {
                throw new BadRequestException(
                    "Please provide a valid course ID.");
            }

            if (string.IsNullOrWhiteSpace(request.RegistrationCode))
            {
                throw new BadRequestException(
                    "Registration code is required.");
            }

            if (request.RegistrationCode.Length > 20)
            {
                throw new BadRequestException(
                    "Registration code cannot exceed 20 characters.");
            }

            if (request.RegistrationDate == null)
            {
                throw new BadRequestException(
                    "Registration date is required.");
            }

            if (request.Discount < 0)
            {
                throw new BadRequestException(
                    "Discount cannot be negative.");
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
                    Name = "@registration_id",
                    Value = registrationId
                },
                new StoredProcedureParameter
                {
                    Name = "@student_id",
                    Value = request.StudentId
                },
                new StoredProcedureParameter
                {
                    Name = "@registration_date",
                    Value = request.RegistrationDate
                },
                new StoredProcedureParameter
                {
                    Name = "@discount",
                    Value = request.Discount
                },
                new StoredProcedureParameter
                {
                    Name = "@current_status",
                    Value = request.CurrentStatus
                },
                new StoredProcedureParameter
                {
                    Name = "@course_id",
                    Value = request.CourseId
                },
                new StoredProcedureParameter
                {
                    Name = "@lead_id",
                    Value = request.LeadId
                },
                new StoredProcedureParameter
                {
                    Name = "@registration_code",
                    Value = request.RegistrationCode.Trim()
                });

            return await GetByIdAsync(registrationId);
        }

        public async Task DeleteAsync(int registrationId)
        {
            if (registrationId <= 0)
            {
                throw new BadRequestException(
                    "Please provide a valid registration ID greater than zero.");
            }

            // Confirm that the registration exists and is active.
            await GetByIdAsync(registrationId);

            await _repository.ExecuteNonQueryAsync(
                StoredProcedure,
                new StoredProcedureParameter
                {
                    Name = "@Type",
                    Value = "Delete"
                },
                new StoredProcedureParameter
                {
                    Name = "@registration_id",
                    Value = registrationId
                });
        }

        public async Task<RegistrationResponseDto> RestoreAsync(int registrationId)
        {
            if (registrationId <= 0)
            {
                throw new BadRequestException(
                    "Please provide a valid registration ID greater than zero.");
            }

            var result =
                await _repository.ExecuteQueryAsync<RestoreRegistrationResultDto>(
                    StoredProcedure,
                    new StoredProcedureParameter
                    {
                        Name = "@Type",
                        Value = "Restore"
                    },
                    new StoredProcedureParameter
                    {
                        Name = "@registration_id",
                        Value = registrationId
                    });

            var resultCode = result.FirstOrDefault()?.ResultCode;

            if (resultCode == 0)
            {
                throw new NotFoundException(
                    $"Student registration with ID {registrationId} was not found.");
            }

            if (resultCode == 2)
            {
                throw new ConflictException(
                    $"Student registration with ID {registrationId} is already active and cannot be restored.");
            }

            if (resultCode != 1)
            {
                throw new InvalidOperationException(
                    "The student registration restore operation could not be completed.");
            }

            return await GetByIdAsync(registrationId);
        }
    }
}
