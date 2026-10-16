namespace StudentManagementv1.Application.DTOs.Registration
{
    public class StudentPaymentDataDto
    {
        public int RegistrationId { get; set; }

        public DateTime PaymentDate { get; set; }

        public double PaymentAmount { get; set; }

        public string PaymentMode { get; set; } = string.Empty;

        public string? PaymentDescription { get; set; }

        public int? IsPaid { get; set; }
    }
}