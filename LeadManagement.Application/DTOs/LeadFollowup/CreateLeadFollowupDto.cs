using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LeadManagement.Application.DTOs.LeadFollowup
{
    public class CreateLeadFollowupDto
    {
        [Required(ErrorMessage = "Lead ID is required.")]

        public int LeadId { get; set; }

       // [Required(ErrorMessage = "CandidateName is required.")]

        //public string? CandidateName { get; set; }

        [Required(ErrorMessage = "FollowUpDate is required.")]

        public DateTime? FollowUpDate { get; set; }

        [Required(ErrorMessage = "FollowUpBy is required.")]
        public string? FollowUpBy { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "status is required.")]
        public string? Status { get; set; }

        [Required(ErrorMessage = "NextFollowupDate is required.")]
        public DateTime? NextFollowupDate { get; set; }

        
    }
}