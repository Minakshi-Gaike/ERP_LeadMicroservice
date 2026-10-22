using PlacementManagement.Application.DTOs;

namespace PlacementManagement.Application.Interfaces.Repositories.JobApplicationNotification;

public interface IJobApplicationNotificationRepository
{
    Task<List<JobApplicationNotificationDto>> GetAllAsync();

    Task<int> GetUnreadCountAsync();

    Task<bool> MarkAsReadAsync(long notificationId);
}
