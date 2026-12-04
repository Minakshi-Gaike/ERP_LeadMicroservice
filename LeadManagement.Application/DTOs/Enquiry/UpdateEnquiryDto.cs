
using System;
using System.ComponentModel.DataAnnotations;

namespace LeadManagement.Application.DTOs.Enquiry
{
    public class UpdateEnquiryDto
    {
        [Required(ErrorMessage = "Enquiry ID is required.")]
        public int EnquiryId { get; set; }
        [Required(ErrorMessage = "EnquiryDate is required.")]
        public DateTime? EnquiryDate { get; set; }

        [Required(ErrorMessage = "Candidate name is required.")]
        public string? CandidateName { get; set; }
        [Required(ErrorMessage = "Gender is required.")]
        public string? Gender { get; set; }

        public string? LocalAddress { get; set; }
        [Required(ErrorMessage = "EmailAddress is required.")]
        public string? EmailAddress { get; set; }
        [Required(ErrorMessage = "Mobile Number is required.")]
        public string? MobileNumber { get; set; }
        [Required(ErrorMessage = "BirthDate is required.")]
        public DateTime? BirthDate { get; set; }
        //[Required(ErrorMessage = "Candidate name is required.")]
        //public int? QualificationID { get; set; }

        [Required(ErrorMessage = "Qualification is required.")]
        public string? Qualification { get; set; }
        [Required(ErrorMessage = "SourceId is required.")]
        //public string? LeadSources { get; set; }
        //[Required(ErrorMessage = "Candidate name is required.")]
        public int? SourceId { get; set; }
        [Required(ErrorMessage = "EnquiryFors is required.")]
        public string? EnquiryFors { get; set; }
        [Required(ErrorMessage = "InterestedTopics is required.")]
        public string? InterestedTopics { get; set; }
        [Required(ErrorMessage = "Status is required.")]
        public string? Status { get; set; }
        [Required(ErrorMessage = "BranchName is required.")]
        public string? BranchName { get; set; }
    }
}
