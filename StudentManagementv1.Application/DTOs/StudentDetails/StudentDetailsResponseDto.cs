using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagementv1.Application.DTOs.StudentDetails
{
    public class StudentDetailsResponseDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string? ParentName { get; set; }
        public string? LastName { get; set; }
        public string? Gender { get; set; }
        public string? MobileNumber { get; set; }
        public string EmailAddress { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }
        public string? ProfilePhoto { get; set; }
        public string? Qualification { get; set; }
        public string? ParentNumber { get; set; }
        public int? BranchId { get; set; }
        public string? BranchName { get; set; }
        public string? BranchCode { get; set; }
        public string? StudentCode { get; set; }  
        public string? WhatsappNumber { get; set; }
        public string? LocalAddress { get; set; }
        public string? PermanentAddress { get; set; }
        public string PermanentIdentificationNumber { get; set; } = string.Empty;
        public string? AadharCardNumber { get; set; }
        public string? AadharCardPhoto { get; set; }
        
    }
}
