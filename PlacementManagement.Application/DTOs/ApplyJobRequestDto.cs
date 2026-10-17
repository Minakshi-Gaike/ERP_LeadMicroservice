
using System.ComponentModel.DataAnnotations;

namespace PlacementManagement.Application.DTOs;

public class ApplyJobRequestDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid job.")]
    public int JobId { get; set; }
}
