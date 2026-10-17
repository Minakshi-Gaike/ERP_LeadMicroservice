
namespace PlacementManagement.Domain.Entities;

public class Company
{
    public int CompanyId { get; set; }

    public string CompanyName { get; set; } = string.Empty;


    public string? Description { get; set; }

    public string? Website { get; set; }

    public string? ContactPersonName { get; set; }

    public string? ContactPersonRole { get; set; }

    public string? ContactEmail { get; set; }

    public string? ContactNumber { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsHiring { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }
}
