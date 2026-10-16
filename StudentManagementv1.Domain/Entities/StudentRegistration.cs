using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagementv1.Domain.Entities
{
    public class StudentRegistration
    {
        public int RegistrationId { get; set; }

        public int? StudentId { get; set; }

        public DateTime? RegistrationDate { get; set; }

        public double? Discount { get; set; }

        public string? CurrentStatus { get; set; }

        public int? CourseId { get; set; }

        public int? LeadId { get; set; }

        public string RegistrationCode { get; set; } = string.Empty;
    }
}
