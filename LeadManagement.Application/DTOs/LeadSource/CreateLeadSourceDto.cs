using System.ComponentModel.DataAnnotations;

namespace LeadManagement.Application.DTOs.LeadSource
{
    public class CreateLeadSourceDto
    {
        [Required(ErrorMessage = "Source name is required.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Source name must be between 2 and 100 characters.")]
        public string? SourceName { get; set; }
    }
}