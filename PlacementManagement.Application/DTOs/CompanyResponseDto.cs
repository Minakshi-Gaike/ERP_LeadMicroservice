
namespace PlacementManagement.Application.DTOs;

public class CompanyResponseDto
{
    public int CompanyId { get; set; }

    public string CompanyName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? Website { get; set; }

    public string? ContactPersonName { get; set; }

    public string? ContactPersonRole { get; set; }

    public string? ContactEmail { get; set; }

    public string? ContactNumber { get; set; }

    public bool IsActive { get; set; }

    public bool IsHiring { get; set; }

    public DateTime CreatedAt { get; set; }
}
