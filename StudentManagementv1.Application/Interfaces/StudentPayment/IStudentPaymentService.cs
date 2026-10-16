using StudentManagementv1.Application.DTOs.StudentPayment;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagementv1.Application.Interfaces.StudentPayment
{
    public interface IStudentPaymentService
    {
        Task<List<StudentPaymentResponseDto>> GetAllAsync();

        Task<StudentPaymentResponseDto> GetByIdAsync(int paymentId);

        Task<StudentPaymentResponseDto> UpdateAsync(     int paymentId,
            UpdateStudentPaymentDto request);

        Task DeleteAsync(int paymentId);

        Task<StudentPaymentResponseDto> RestoreAsync(int paymentId);
    }
}
