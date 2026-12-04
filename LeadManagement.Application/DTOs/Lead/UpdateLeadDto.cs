
using System.ComponentModel.DataAnnotations;

namespace LeadManagement.Application.DTOs.Lead
{
    public class UpdateLeadDto
    {
        [Required(ErrorMessage = "Lead ID is required.")]
        public int LeadId { get; set; }

        [Required(ErrorMessage = "Candidate name is required.")]
        public string? CandidateName { get; set; }

        [Required(ErrorMessage = "Email address is required.")]
        public string? EmailAddress { get; set; }

        [Required(ErrorMessage = "Mobile number is required.")]
        public string? MobileNumber { get; set; }
        [Required(ErrorMessage = "TrainingType is required.")]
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
