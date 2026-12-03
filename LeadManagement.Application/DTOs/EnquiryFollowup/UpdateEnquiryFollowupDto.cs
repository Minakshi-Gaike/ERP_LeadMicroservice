using System;
using System.ComponentModel.DataAnnotations;

namespace LeadManagement.Application.DTOs.EnquiryFollowup
{
    public class UpdateEnquiryFollowupDto
    {
        [Required(ErrorMessage = "Follow-up ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Follow-up ID.")]
        public int FollowupId { get; set; }

        [Required(ErrorMessage = "Enquiry ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Enquiry ID.")]
        public int? EnquiryId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Source ID must be greater than 0.")]
        public int? SourceId { get; set; }

        [Required(ErrorMessage = "Follow-up date is required.")]
        public DateTime? FollowUpDate { get; set; }

        [Required(ErrorMessage = "Follow-up by is required.")]
        [StringLength(100, ErrorMessage = "Follow-up by cannot exceed 100 characters.")]
        public string? FollowUpBy { get; set; }

        [StringLength(8000, ErrorMessage = "Description cannot exceed 8000 characters.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        public string? Status { get; set; }

        public DateTime? NextFollowupDate { get; set; }
    }
}