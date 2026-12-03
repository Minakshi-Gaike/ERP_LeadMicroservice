
using System;
using System.ComponentModel.DataAnnotations;

namespace LeadManagement.Application.DTOs.Lead
{
    public class CreateLeadDto
    {
        [Required(ErrorMessage = "Candidate name is required.")]
        [StringLength(150, ErrorMessage = "Candidate name cannot exceed 150 characters.")]
        public string? CandidateName { get; set; }

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        [StringLength(150, ErrorMessage = "Email address cannot exceed 150 characters.")]
        public string? EmailAddress { get; set; }

        [Required(ErrorMessage = "Mobile number is required.")]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Mobile number must contain exactly 10 digits.")]
        public string? MobileNumber { get; set; }

        public string? TrainingType { get; set; }

        public string? Description { get; set; }

        public string? Status { get; set; }

        public DateTime? LeadDate { get; set; }

        public int? SourceId { get; set; }
    }
}
