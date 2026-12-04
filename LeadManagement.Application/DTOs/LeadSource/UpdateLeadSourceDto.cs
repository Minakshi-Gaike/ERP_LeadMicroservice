using System.ComponentModel.DataAnnotations;

namespace LeadManagement.Application.DTOs.LeadSource
{
    public class UpdateLeadSourceDto
    {
        [Required(ErrorMessage = "Source name is required.")]
       public string? SourceName { get; set; }
    }
}