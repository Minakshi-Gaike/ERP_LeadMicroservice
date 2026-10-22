
using PlacementManagement.Application.DTOs;

namespace PlacementManagement.Application.Interfaces.Services;

public interface IJobApplicationNotificationService
{
    Task<List<JobApplicationNotificationDto>> GetAllAsync();

    Task<int> GetUnreadCountAsync();

    Task<bool> MarkAsReadAsync(long notificationId);
}
