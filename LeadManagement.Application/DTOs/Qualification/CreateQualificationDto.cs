using System.ComponentModel.DataAnnotations;

namespace LeadManagement.Application.DTOs.Qualification
{
    public class CreateQualificationDto
    {
        [Required(ErrorMessage = "Qualification is required.")]
        public string? Qualification { get; set; }
    }
}