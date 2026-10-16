using System.Net.Mail;
using StudentManagementv1.Application.Contracts;
using StudentManagementv1.Application.DTOs.StudentDetails;
using StudentManagementv1.Application.Exceptions;
using StudentManagementv1.Application.Interfaces;
using StudentManagementv1.Application.Interfaces.StudentDetails;
using StudentManagementv1.Application.Interfaces.Branch;

namespace StudentManagementv1.Infrastructure.Services.StudentDetails
{
    public class StudentDetailsService : IStudentDetailsService
    {
        private readonly IGenericRepository _repository;
        private readonly IBranchServiceClient _branchServiceClient;

        private const string StoredProcedure = "erpsystem.sp_tblstudent_details";

        public StudentDetailsService(IGenericRepository repository,
            IBranchServiceClient branchServiceClient)
        {
            _repository = repository;
            _branchServiceClient = branchServiceClient;
        }

        public async Task<List<StudentDetailsResponseDto>> GetAllAsync()
        {
            return await _repository.ExecuteQueryAsync<StudentDetailsResponseDto>(
                StoredProcedure,
                new StoredProcedureParameter
                {
                    Name = "@Type",
                    Value = "GetAll"
                });
        }

        public async Task<StudentDetailsResponseDto> GetByIdAsync(
            int studentId)
        {
            if (studentId <= 0)
            {
                throw new BadRequestException(
                    "Please provide a valid student ID greater than zero.");
            }

            var result =
                await _repository.ExecuteQueryAsync<StudentDetailsResponseDto>(
                    StoredProcedure,
                    new StoredProcedureParameter
                    {
                        Name = "@Type",
                        Value = "GetById"
                    },
                    new StoredProcedureParameter
                    {
                        Name = "@student_id",
                        Value = studentId
                    });

            var student = result.FirstOrDefault();

            if (student == null)
            {
                throw new NotFoundException(
                    $"Student details for ID {studentId} were not found. " +
                    "Please check the ID or confirm that the student is active.");
            }

            return student;
        }

        public async Task<StudentDetailsResponseDto> UpdateAsync(int studentId,
            UpdateStudentDetailsDto request)
        {
            if (studentId <= 0)
            {
                throw new BadRequestException(
                    "Please provide a valid student ID greater than zero.");
            }

            if (request == null)
            {
                throw new BadRequestException(
                    "Student details are missing. Please provide the information to update.");
            }

            if (string.IsNullOrWhiteSpace(request.StudentName))
            {
                throw new BadRequestException(
                    "Student name is required. Please enter the student's name.");
            }

            if (request.StudentName.Trim().Length > 100)
            {
                throw new BadRequestException(
                    "Student name cannot exceed 100 characters. Please shorten the name.");
            }

            if (string.IsNullOrWhiteSpace(request.EmailAddress))
            {
                throw new BadRequestException(
                    "Email address is required. Please enter a valid email address.");
            }

            var email = request.EmailAddress.Trim();

            if (!MailAddress.TryCreate(email, out _))
            {
                throw new BadRequestException(
                    "The email address format is invalid. Please enter an address such as name@example.com.");
            }

            if (email.Length > 100)
            {
                throw new BadRequestException(
                    "Email address cannot exceed 100 characters.");
            }

            var students = await GetAllAsync();

            var duplicateEmail = students.Any(s =>
                s.StudentId != studentId &&
                !string.IsNullOrWhiteSpace(s.EmailAddress) &&
                string.Equals(
                    s.EmailAddress.Trim(),
                    email,
                    StringComparison.OrdinalIgnoreCase));

            if (duplicateEmail)
            {
                throw new ConflictException(
                    "This email address is already registered with another student.");
            }

            if (!request.BranchId.HasValue || request.BranchId.Value <= 0)
            {
                throw new BadRequestException(
                    "Please select a valid branch.");
            }

            var branches = await _branchServiceClient.GetAllBranchesAsync();

            var branchExists = branches.Any(
                b => b.BranchId == request.BranchId.Value);

            if (!branchExists)
            {
                throw new BadRequestException(
                    "The selected branch does not exist or is inactive. Please select an active branch.");
            }

            // Confirm that the student exists and is active.
            await GetByIdAsync(studentId);

            await _repository.ExecuteNonQueryAsync(
                StoredProcedure,
                new StoredProcedureParameter
                {
                    Name = "@Type",
                    Value = "Update"
                },
                new StoredProcedureParameter
                {
                    Name = "@student_id",
                    Value = studentId
                },
                new StoredProcedureParameter
                {
                    Name = "@student_name",
                    Value = request.StudentName.Trim()
                },
                new StoredProcedureParameter
                {
                    Name = "@gender",
                    Value = request.Gender
                },
                new StoredProcedureParameter
                {
                    Name = "@mobile_number",
                    Value = request.MobileNumber
                },
                new StoredProcedureParameter
                {
                    Name = "@email_address",
                    Value = email
                },
                new StoredProcedureParameter
                {
                    Name = "@birth_date",
                    Value = request.BirthDate
                },
                new StoredProcedureParameter
                {
                    Name = "@profile_photo",
                    Value = request.ProfilePhoto
                },
                new StoredProcedureParameter
                {
                    Name = "@qualification",
                    Value = request.Qualification
                },
                new StoredProcedureParameter
                {
                    Name = "@parent_name",
                    Value = request.ParentName
                },
                new StoredProcedureParameter
                {
                    Name = "@parent_number",
                    Value = request.ParentNumber
                },
                new StoredProcedureParameter
                {
                    Name = "@last_name",
                    Value = request.LastName
                },
                new StoredProcedureParameter
                {
                    Name = "@whatsapp_number",
                    Value = request.WhatsappNumber
                },
                new StoredProcedureParameter
                {
                    Name = "@local_address",
                    Value = request.LocalAddress
                },
                new StoredProcedureParameter
                {
                    Name = "@permanent_address",
                    Value = request.PermanentAddress
                },
                new StoredProcedureParameter
                {
                    Name = "@aadhar_card_number",
                    Value = request.AadharCardNumber
                },
                new StoredProcedureParameter
                {
                    Name = "@aadhar_card_photo",
                    Value = request.AadharCardPhoto
                },
                new StoredProcedureParameter
                {
                    Name = "@branch_id",
                    Value = request.BranchId
                });

            return await GetByIdAsync(studentId);
        }

        public async Task DeleteAsync(int studentId)
        {
            if (studentId <= 0)
            {
                throw new BadRequestException(
                    "Please provide a valid student ID greater than zero.");
            }

            // Confirm that the student exists and is active.
            await GetByIdAsync(studentId);

            await _repository.ExecuteNonQueryAsync(
                StoredProcedure,
                new StoredProcedureParameter
                {
                    Name = "@Type",
                    Value = "Delete"
                },
                new StoredProcedureParameter
                {
                    Name = "@student_id",
                    Value = studentId
                });
        }

        public async Task<StudentDetailsResponseDto> RestoreAsync(int studentId)
        {
            if (studentId <= 0)
            {
                throw new BadRequestException(
                    "Please provide a valid student ID greater than zero.");
            }

            var result =
                await _repository.ExecuteQueryAsync<RestoreStudentResultDto>(
                    StoredProcedure,
                    new StoredProcedureParameter
                    {
                        Name = "@Type",
                        Value = "Restore"
                    },
                    new StoredProcedureParameter
                    {
                        Name = "@student_id",
                        Value = studentId
                    });

            var resultCode = result.FirstOrDefault()?.ResultCode;

            if (resultCode == 0)
            {
                throw new NotFoundException(
                    $"Student with ID {studentId} was not found.");
            }

            if (resultCode == 2)
            {
                throw new ConflictException(
                    $"Student with ID {studentId} is already active and cannot be restored.");
            }

            if (resultCode != 1)
            {
                throw new InvalidOperationException(
                    "The student restore operation could not be completed.");
            }

            return await GetByIdAsync(studentId);
        }
    }
}

