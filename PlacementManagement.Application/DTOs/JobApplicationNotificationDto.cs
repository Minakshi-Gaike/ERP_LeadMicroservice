
namespace PlacementManagement.Application.DTOs;

public class JobApplicationNotificationDto
{
    public long NotificationId { get; set; }

    public int ApplicationId { get; set; }

    public int StudentRegistrationId { get; set; }

    public string StudentName { get; set; } = string.Empty;

    public int JobId { get; set; }

    public string JobTitle { get; set; } = string.Empty;

    public string CompanyName { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public bool IsRead { get; set; }
}
