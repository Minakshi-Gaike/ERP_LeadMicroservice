using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagementv1.Application.DTOs.StudentPayment
{
    public class StudentPaymentResponseDto
    {
        public int PaymentId { get; set; }

        public DateTime? PaymentDate { get; set; }

        public double? PaymentAmount { get; set; }

        public string? PaymentMode { get; set; }

        public string? PaymentDescription { get; set; }

        public int? IsPaid { get; set; }

        public int? RegistrationId { get; set; }

        public string? RegistrationCode { get; set; }

        public int? StudentId { get; set; }

        public string? StudentName { get; set; }

        public string? LastName { get; set; }
    }
}
