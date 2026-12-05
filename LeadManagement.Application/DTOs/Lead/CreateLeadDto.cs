
using System;
using System.ComponentModel.DataAnnotations;

namespace LeadManagement.Application.DTOs.Lead
{
    public class CreateLeadDto
    {
        [Required(ErrorMessage = "Candidate name is required.")]
         public string? CandidateName { get; set; }

        [Required(ErrorMessage = "Email address is required.")]
       // [EmailAddress(ErrorMessage = "Invalid email address format.")]
         public string? EmailAddress { get; set; }

        [Required(ErrorMessage = "Mobile number is required.")]
        public string? MobileNumber { get; set; }
        [Required(ErrorMessage = "TrainingType required.")]
        public string? TrainingType { get; set; }

        public string? Description { get; set; }
        [Required(ErrorMessage = "Status is required.")]
        public string? Status { get; set; }
        [Required(ErrorMessage = "LeadDate is required.")]
        public DateTime? LeadDate { get; set; }
        [Required(ErrorMessage = "SourceId is required.")]
        public int? SourceId { get; set; }
    }
}
