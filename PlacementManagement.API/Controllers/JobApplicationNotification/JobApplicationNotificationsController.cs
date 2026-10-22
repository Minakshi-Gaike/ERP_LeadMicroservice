
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlacementManagement.Application.Interfaces.Services;

namespace PlacementManagement.API.Controllers;

[Authorize(Roles = "HR")]
[Route("api/[controller]")]
[ApiController]
public class JobApplicationNotificationsController : ControllerBase
{
    private readonly IJobApplicationNotificationService _service;

    public JobApplicationNotificationsController(
        IJobApplicationNotificationService service)
    {
        _service = service;
    }

    // GET: api/JobApplicationNotifications
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var notifications = await _service.GetAllAsync();
        return Ok(notifications);
    }

    // GET: api/JobApplicationNotifications/unread-count
    [HttpGet("unread-count")]
    public async Task<IActionResult> GetUnreadCount()
    {
        var count = await _service.GetUnreadCountAsync();

        return Ok(new
        {
            unreadCount = count
        });
    }

    // PUT: api/JobApplicationNotifications/{id}/read
    [HttpPut("{id:long}/read")]
    public async Task<IActionResult> MarkAsRead(long id)
    {
        if (id <= 0)
        {
            return BadRequest(new
            {
                message = "Notification ID must be greater than zero."
            });
        }

        var updated = await _service.MarkAsReadAsync(id);

        if (!updated)
        {
            return NotFound(new
            {
                message = "Notification was not found or is already marked as read."
            });
        }

        return Ok(new
        {
            message = "Notification marked as read successfully."
        });
    }
}
