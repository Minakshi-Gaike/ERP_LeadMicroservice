using System.ComponentModel.DataAnnotations;

namespace LeadManagement.Application.DTOs.LeadSource
{
    public class LeadSourceDto
    {
        public int SourceId { get; set; }

        
        public string? SourceName { get; set; }

       // public int? Flag { get; set; }
    }
}