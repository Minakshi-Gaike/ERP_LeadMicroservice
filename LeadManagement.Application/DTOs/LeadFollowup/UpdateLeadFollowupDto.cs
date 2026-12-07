
using System;
using System.ComponentModel.DataAnnotations;

namespace LeadManagement.Application.DTOs.LeadFollowup
{
    public class UpdateLeadFollowupDto
    {
        [Required(ErrorMessage = "Lead ID is required.")]
        public int LeadId { get; set; }

        [Required(ErrorMessage = "CandidateName is required.")]
        //public string? CandidateName { get; set; }
       // [Required(ErrorMessage = "FollowUpDate is required.")]
        public DateTime? FollowUpDate { get; set; }
        [Required(ErrorMessage = "FollowUpBy is required.")]

        public string? FollowUpBy { get; set; }
        [Required(ErrorMessage = "Description is required.")]
        public string? Description { get; set; }
        [Required(ErrorMessage = "Status is required.")]

        public string? Status { get; set; }

        [Required(ErrorMessage = "NextFollowupDate is required.")]
        public DateTime? NextFollowupDate { get; set; }
    }
}
