
using PlacementManagement.Application.DTOs;
using PlacementManagement.Application.Interfaces.Repositories;
using PlacementManagement.Application.Interfaces.Repositories.JobApplicationNotification;
using PlacementManagement.Application.Interfaces.Services;

namespace PlacementManagement.Application.Services;

public class JobApplicationNotificationService
    : IJobApplicationNotificationService
{
    private readonly IJobApplicationNotificationRepository _repository;

    public JobApplicationNotificationService(
        IJobApplicationNotificationRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<JobApplicationNotificationDto>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<int> GetUnreadCountAsync()
    {
        return await _repository.GetUnreadCountAsync();
    }

    public async Task<bool> MarkAsReadAsync(long notificationId)
    {
        if (notificationId <= 0)
        {
            throw new ArgumentException(
                "Notification ID must be greater than zero.");
        }

        return await _repository.MarkAsReadAsync(notificationId);
    }
}
