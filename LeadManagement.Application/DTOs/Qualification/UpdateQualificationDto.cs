using System.ComponentModel.DataAnnotations;

namespace LeadManagement.Application.DTOs.Qualification
{
    public class UpdateQualificationDto
    {
        [Required(ErrorMessage = "Qualification is required.")]
       
        public string? Qualification { get; set; }
    }
}