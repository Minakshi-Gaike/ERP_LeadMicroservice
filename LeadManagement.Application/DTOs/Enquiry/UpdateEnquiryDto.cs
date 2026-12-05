
using System;
using System.ComponentModel.DataAnnotations;

namespace LeadManagement.Application.DTOs.Enquiry
{
    public class UpdateEnquiryDto
    {
        [Required(ErrorMessage = "Enquiry ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Enquiry ID.")]
        public int EnquiryId { get; set; }

        [Required(ErrorMessage = "LeadId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Lead ID.")]
        public int? LeadId { get; set; }

        [Required(ErrorMessage = "EnquiryDate is required.")]
        public DateTime? EnquiryDate { get; set; }

        [Required(ErrorMessage = "Candidate name is required.")]
        public string? CandidateName { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        public string? Gender { get; set; }

        public string? LocalAddress { get; set; }

        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string? EmailAddress { get; set; }

        [RegularExpression(@"^[0-9]{10}$",
            ErrorMessage = "Mobile Number must contain exactly 10 digits.")]
        public string? MobileNumber { get; set; }

        [Required(ErrorMessage = "BirthDate is required.")]
        public DateTime? BirthDate { get; set; }

        [Required(ErrorMessage = "Qualification is required.")]
        public string? Qualification { get; set; }

        [Required(ErrorMessage = "SourceId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Source ID.")]
        public int? SourceId { get; set; }

        public string? LeadSources { get; set; }

        [Required(ErrorMessage = "EnquiryFors is required.")]
        public string? EnquiryFors { get; set; }

        [Required(ErrorMessage = "InterestedTopics is required.")]
        public string? InterestedTopics { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        public string? Status { get; set; }

        [Required(ErrorMessage = "BranchId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Branch ID.")]
        public int? BranchId { get; set; }
    }
}
