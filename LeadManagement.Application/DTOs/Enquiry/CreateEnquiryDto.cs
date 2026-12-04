
using System;
using System.ComponentModel.DataAnnotations;

namespace LeadManagement.Application.DTOs.Enquiry
{
    public class CreateEnquiryDto
    {

        [Required(ErrorMessage = "LeadId is required.")]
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

        [Phone(ErrorMessage = "Please enter a valid mobile number.")]
        public string? MobileNumber { get; set; }
        [Required(ErrorMessage = "BirthDate is required.")]
        public DateTime? BirthDate { get; set; }
        //[Required(ErrorMessage = "QualificationID is required.")]
        // public int? QualificationID { get; set; }
        [Required(ErrorMessage = "Qualification is required.")]
        public string? Qualification { get; set; }
        [Required(ErrorMessage = "SourceId is required.")]

        public int? SourceId { get; set; }

        //[StringLength(100, ErrorMessage = "Lead source cannot exceed 100 characters.")]
        // public string? LeadSources { get; set; }

        [Required(ErrorMessage = "EnquiryFors is required.")]
        public string? EnquiryFors { get; set; }

        [Required(ErrorMessage = "InterestedTopics is required.")]
        public string? InterestedTopics { get; set; }

        [Required(ErrorMessage = "Status is required.")]

        public string? Status { get; set; }
        [Required(ErrorMessage = "BranchId is required.")]
        public int? BranchId { get; set; }

        //[StringLength(100, ErrorMessage = "Branch name cannot exceed 100 characters.")]
        //public string? BranchName { get; set; }
    }
}
