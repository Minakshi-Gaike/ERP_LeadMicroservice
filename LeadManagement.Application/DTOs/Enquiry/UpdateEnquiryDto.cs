
using System;
using System.ComponentModel.DataAnnotations;

namespace LeadManagement.Application.DTOs.Enquiry
{
    public class UpdateEnquiryDto
    {
        [Required(ErrorMessage = "Enquiry ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please provide a valid Enquiry ID.")]
        public int EnquiryId { get; set; }

        public DateTime? EnquiryDate { get; set; }

        [Required(ErrorMessage = "Candidate name is required.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Candidate name must be between 2 and 100 characters.")]
        public string? CandidateName { get; set; }

        [StringLength(20, ErrorMessage = "Gender cannot exceed 20 characters.")]
        public string? Gender { get; set; }

        [StringLength(500, ErrorMessage = "Local address cannot exceed 500 characters.")]
        public string? LocalAddress { get; set; }

        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(254, ErrorMessage = "Email address cannot exceed 254 characters.")]
        public string? EmailAddress { get; set; }

        [Phone(ErrorMessage = "Please enter a valid mobile number.")]
        [StringLength(15, ErrorMessage = "Mobile number cannot exceed 15 characters.")]
        public string? MobileNumber { get; set; }

        public DateTime? BirthDate { get; set; }
        public int? QualificationID { get; set; }

        [StringLength(100, ErrorMessage = "Qualification cannot exceed 100 characters.")]
        
        public string? Qualification { get; set; }

        [StringLength(100, ErrorMessage = "Lead source cannot exceed 100 characters.")]
        public string? LeadSources { get; set; }
        public int? SourceId { get; set; }

        [StringLength(150, ErrorMessage = "Enquiry for cannot exceed 150 characters.")]
        public string? EnquiryFors { get; set; }

        [StringLength(500, ErrorMessage = "Interested topics cannot exceed 500 characters.")]
        public string? InterestedTopics { get; set; }

        [StringLength(30, ErrorMessage = "Status cannot exceed 30 characters.")]
        public string? Status { get; set; }

        [StringLength(100, ErrorMessage = "Branch name cannot exceed 100 characters.")]
        public string? BranchName { get; set; }
    }
}
