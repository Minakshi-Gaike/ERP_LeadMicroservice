
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PlacementManagement.Application.DTOs;
using PlacementManagement.Application.Interfaces.Repositories;
using PlacementManagement.Application.Interfaces.Repositories.JobApplicationNotification;
using PlacementManagement.Infrastructure.Persistence;
using System.Data;

namespace PlacementManagement.Infrastructure.Repositories;

public class JobApplicationNotificationRepository
    : IJobApplicationNotificationRepository
{
    private readonly ApplicationDbContext _context;

    public JobApplicationNotificationRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    // 1. Get all job application notifications
    public async Task<List<JobApplicationNotificationDto>> GetAllAsync()
    {
        return await _context.Database
            .SqlQueryRaw<JobApplicationNotificationDto>(
                @"
                SELECT
                    NotificationId,
                    ApplicationId,
                    StudentRegistrationId,
                    StudentName,
                    JobId,
                    JobTitle,
                    CompanyName,
                    Message,
                    CreatedAt,
                    IsRead
                FROM erpsystem.tbl_job_application_notifications
                ORDER BY CreatedAt DESC, NotificationId DESC
                ")
            .ToListAsync();
    }

    // 2. Get the number of unread notifications
    public async Task<int> GetUnreadCountAsync()
    {
        var result = await _context.Database
            .SqlQueryRaw<int>(
                @"
                SELECT COUNT(*) AS [Value]
                FROM erpsystem.tbl_job_application_notifications
                WHERE IsRead = 0
                ")
            .SingleAsync();

        return result;
    }

    // 3. Mark a notification as read
    public async Task<bool> MarkAsReadAsync(long notificationId)
    {
        var connectionString =
            _context.Database.GetConnectionString();

        await using var connection =
            new SqlConnection(connectionString);

        await connection.OpenAsync();

        const string sql = @"
            UPDATE erpsystem.tbl_job_application_notifications
            SET IsRead = 1
            WHERE NotificationId = @NotificationId
              AND IsRead = 0;
        ";

        await using var command = new SqlCommand(sql, connection);

        command.Parameters.Add(
            "@NotificationId",
            SqlDbType.BigInt).Value = notificationId;

        var rowsAffected = await command.ExecuteNonQueryAsync();

        return rowsAffected > 0;
    }
}
