
using System;
using System.ComponentModel.DataAnnotations;

namespace LeadManagement.Application.DTOs.EnquiryFollowup
{
    public class UpdateEnquiryFollowupDto
    {
        [Required(ErrorMessage = "Follow-up ID is required.")]
       // [Range(1, int.MaxValue, ErrorMessage = "Invalid Follow-up ID.")]
        public int FollowupId { get; set; }

        [Required(ErrorMessage = "Enquiry ID is required.")]
       // [Range(1, int.MaxValue, ErrorMessage = "Invalid Enquiry ID.")]
        public int? EnquiryId { get; set; }

        [Required(ErrorMessage = "SourceId is required.")]
       // [Range(1, int.MaxValue, ErrorMessage = "Invalid Source ID.")]
        public int? SourceId { get; set; }

        [Required(ErrorMessage = "Follow-up date is required.")]
        public DateTime? FollowUpDate { get; set; }

        [Required(ErrorMessage = "Follow-up by is required.")]
        public string? FollowUpBy { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        public string? Status { get; set; }

        [Required(ErrorMessage = "Next follow-up date is required.")]
        public DateTime? NextFollowupDate { get; set; }
    }
}
