using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagementv1.Application.DTOs.StudentPayment
{
    public class UpdateStudentPaymentDto
    {
        public int PaymentId { get; set; }

        public DateTime? PaymentDate { get; set; }

        public double? PaymentAmount { get; set; }

        public string? PaymentMode { get; set; }

        public string? PaymentDescription { get; set; }

        public int? IsPaid { get; set; }

        public int? RegistrationId { get; set; }
    }
}
