
using StudentManagementv1.Application.Contracts;
using StudentManagementv1.Application.DTOs.StudentPayment;
using StudentManagementv1.Application.Exceptions;
using StudentManagementv1.Application.Interfaces;
using StudentManagementv1.Application.Interfaces.StudentPayment;

namespace StudentManagementv1.Infrastructure.Services.StudentPayment
{
    public class StudentPaymentService : IStudentPaymentService
    {
        private readonly IGenericRepository _repository;

        private const string StoredProcedure =
            "erpsystem.sp_tblstudent_payments";

        public StudentPaymentService(IGenericRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<StudentPaymentResponseDto>> GetAllAsync()
        {
            return await _repository
                .ExecuteQueryAsync<StudentPaymentResponseDto>(
                    StoredProcedure,
                    new StoredProcedureParameter
                    {
                        Name = "@Type",
                        Value = "GetAll"
                    });
        }

        public async Task<StudentPaymentResponseDto> GetByIdAsync(int paymentId)
        {
            if (paymentId <= 0)
            {
                throw new BadRequestException(
                    "Please provide a valid payment ID greater than zero.");
            }

            var result =
                await _repository.ExecuteQueryAsync<StudentPaymentResponseDto>(
                    StoredProcedure,
                    new StoredProcedureParameter
                    {
                        Name = "@Type",
                        Value = "GetById"
                    },
                    new StoredProcedureParameter
                    {
                        Name = "@payment_id",
                        Value = paymentId
                    });

            var payment = result.FirstOrDefault();

            if (payment == null)
            {
                throw new NotFoundException(
                    $"Payment with ID {paymentId} was not found or is inactive.");
            }

            return payment;
        }

        public async Task<StudentPaymentResponseDto> UpdateAsync(int paymentId,
            UpdateStudentPaymentDto request)
        {
            if (paymentId <= 0)
            {
                throw new BadRequestException(
                    "Please provide a valid payment ID greater than zero.");
            }

            if (request == null)
            {
                throw new BadRequestException(
                    "Payment details are missing.");
            }

            await GetByIdAsync(paymentId);

            if (!request.RegistrationId.HasValue ||
                request.RegistrationId.Value <= 0)
            {
                throw new BadRequestException(
                    "Please provide a valid registration ID.");
            }

            if (request.PaymentAmount.HasValue &&
                request.PaymentAmount.Value < 0)
            {
                throw new BadRequestException(
                    "Payment amount cannot be negative.");
            }

            if (request.IsPaid.HasValue &&
                request.IsPaid.Value != 0 &&
                request.IsPaid.Value != 1)
            {
                throw new BadRequestException(
                    "IsPaid must be 0 or 1.");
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
                    Name = "@payment_id",
                    Value = paymentId
                },
                new StoredProcedureParameter
                {
                    Name = "@payment_date",
                    Value = request.PaymentDate
                },
                new StoredProcedureParameter
                {
                    Name = "@payment_amount",
                    Value = request.PaymentAmount
                },
                new StoredProcedureParameter
                {
                    Name = "@payment_mode",
                    Value = request.PaymentMode
                },
                new StoredProcedureParameter
                {
                    Name = "@payment_description",
                    Value = request.PaymentDescription
                },
                new StoredProcedureParameter
                {
                    Name = "@is_paid",
                    Value = request.IsPaid
                },
                new StoredProcedureParameter
                {
                    Name = "@registration_id",
                    Value = request.RegistrationId
                });

            return await GetByIdAsync(paymentId);
        }

        public async Task DeleteAsync(int paymentId)
        {
            if (paymentId <= 0)
            {
                throw new BadRequestException(
                    "Please provide a valid payment ID greater than zero.");
            }

            await GetByIdAsync(paymentId);

            await _repository.ExecuteNonQueryAsync(
                StoredProcedure,
                new StoredProcedureParameter
                {
                    Name = "@Type",
                    Value = "Delete"
                },
                new StoredProcedureParameter
                {
                    Name = "@payment_id",
                    Value = paymentId
                });
        }

        public async Task<StudentPaymentResponseDto> RestoreAsync(int paymentId)
        {
            if (paymentId <= 0)
            {
                throw new BadRequestException(
                    "Please provide a valid payment ID greater than zero.");
            }

            var result =
                await _repository.ExecuteQueryAsync<RestoreStudentPaymentResultDto>(
                    StoredProcedure,
                    new StoredProcedureParameter
                    {
                        Name = "@Type",
                        Value = "Restore"
                    },
                    new StoredProcedureParameter
                    {
                        Name = "@payment_id",
                        Value = paymentId
                    });

            var resultCode = result.FirstOrDefault()?.ResultCode;

            if (resultCode == 0)
            {
                throw new NotFoundException(
                    $"Payment with ID {paymentId} was not found.");
            }

            if (resultCode == 2)
            {
                throw new ConflictException(
                    $"Payment with ID {paymentId} is already active.");
            }

            if (resultCode != 1)
            {
                throw new InvalidOperationException(
                    "The payment restore operation could not be completed.");
            }

            return await GetByIdAsync(paymentId);
        }
    }
}
