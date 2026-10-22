
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PlacementManagement.Application.DTOs;
using PlacementManagement.Application.Interfaces.Repositories;
using PlacementManagement.Infrastructure.Persistence;
using System.Data;

namespace PlacementManagement.Infrastructure.Repositories;

public class JobApplicationRepository : IJobApplicationRepository
{
    private readonly ApplicationDbContext _context;

    public JobApplicationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> GetRegistrationIdByUserIdAsync(
        string aspNetUserId)
    {
        var connectionString = _context.Database.GetConnectionString();

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        const string sql = @"
            SELECT TOP (1) r.registration_id
            FROM erpsystem.AspNetUsers AS u
            INNER JOIN erpsystem.tblstudent_details AS sd
                ON (
                    u.Email = sd.email_address
                    OR u.PhoneNumber = sd.mobile_number
                    OR u.UserName = sd.student_code
                )
            INNER JOIN erpsystem.tblstudent_registrations AS r
                ON r.student_id = sd.student_id
            WHERE u.Id = @AspNetUserId
              AND r.DeletedAt IS NULL
            ORDER BY r.registration_id DESC;";

        await using var command = new SqlCommand(sql, connection);

        command.Parameters.Add(
            "@AspNetUserId",
            SqlDbType.NVarChar,
            450).Value = aspNetUserId;

        var result = await command.ExecuteScalarAsync();

        if (result == null || result == DBNull.Value)
        {
            throw new InvalidOperationException(
                "No student registration found for the logged-in user.");
        }

        return Convert.ToInt32(result);
    }

    public async Task<int> ApplyForJobAsync(
        string aspNetUserId,
        ApplyJobRequestDto dto)
    {
        var connectionString = _context.Database.GetConnectionString();

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        await using var transaction =
            (SqlTransaction)await connection.BeginTransactionAsync();

        try
        {
            int applicationId;

            // Step 1: Create the job application
            await using (var command = new SqlCommand(
                "erpsystem.sp_JobApplications",
                connection,
                transaction))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add(
                    "@AspNetUserId",
                    SqlDbType.NVarChar,
                    450).Value = aspNetUserId;

                command.Parameters.Add(
                    "@JobId",
                    SqlDbType.Int).Value = dto.JobId;

                await using var reader = await command.ExecuteReaderAsync();

                if (!await reader.ReadAsync())
                {
                    throw new InvalidOperationException(
                        "Job application was not created.");
                }

                applicationId = reader.GetInt32(
                    reader.GetOrdinal("ApplicationId"));

                // Read the other returned fields to validate the SP response.
                _ = reader.GetInt32(
                    reader.GetOrdinal("StudentRegistrationId"));

                _ = reader.GetInt32(
                    reader.GetOrdinal("JobId"));

                _ = reader.GetString(
                    reader.GetOrdinal("ApplicationStatus"));
            }

            // Step 2: Save the HR notification
            const string notificationSql = @"
                INSERT INTO erpsystem.tbl_job_application_notifications
                (
                    ApplicationId,
                    StudentRegistrationId,
                    StudentName,
                    JobId,
                    JobTitle,
                    CompanyName,
                    Message
                )
                SELECT
                    ja.ApplicationId,
                    ja.StudentRegistrationId,
                    CONCAT(
                        ISNULL(sd.student_name, ''),
                        CASE
                            WHEN NULLIF(sd.last_name, '') IS NOT NULL
                            THEN CONCAT(' ', sd.last_name)
                            ELSE ''
                        END
                    ),
                    ja.JobId,
                    jv.JobTitle,
                    c.CompanyName,
                    CONCAT(
                        'New job application received from ',
                        ISNULL(sd.student_name, 'Student'),
                        ' for ',
                        jv.JobTitle,
                        '.'
                    )
                FROM erpsystem.tblJobApplications AS ja
                INNER JOIN erpsystem.tblstudent_registrations AS sr
                    ON sr.registration_id = ja.StudentRegistrationId
                INNER JOIN erpsystem.tblstudent_details AS sd
                    ON sd.student_id = sr.student_id
                INNER JOIN erpsystem.tblJobVacancies AS jv
                    ON jv.JobId = ja.JobId
                INNER JOIN erpsystem.tblcompanies AS c
                    ON c.CompanyId = jv.CompanyId
                WHERE ja.ApplicationId = @ApplicationId;";

            await using (var notificationCommand = new SqlCommand(
                notificationSql,
                connection,
                transaction))
            {
                notificationCommand.Parameters.Add(
                    "@ApplicationId",
                    SqlDbType.Int).Value = applicationId;

                var rowsInserted =
                    await notificationCommand.ExecuteNonQueryAsync();

                if (rowsInserted == 0)
                {
                    throw new InvalidOperationException(
                        "Notification details could not be found for this application.");
                }
            }

            await transaction.CommitAsync();

            return applicationId;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<List<JobApplicationResponseDto>>
        GetAllApplicationsAsync()
    {
        return await _context.Database
            .SqlQueryRaw<JobApplicationResponseDto>(
                "EXEC erpsystem.sp_GetAllJobApplications")
            .ToListAsync();
    }

        public async Task<JobApplicationResponseDto?> UpdateJobApplicationStatusAsync(
        int applicationId,
        string applicationStatus,
        string? remarks)
    {
        var connectionString = _context.Database.GetConnectionString();

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(
            "erpsystem.sp_UpdateJobApplicationStatus",
            connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add(
            "@ApplicationId",
            SqlDbType.Int).Value = applicationId;

        command.Parameters.Add(
            "@ApplicationStatus",
            SqlDbType.VarChar,
            30).Value = applicationStatus;

        command.Parameters.Add(
            "@Remarks",
            SqlDbType.VarChar,
            1000).Value = (object?)remarks ?? DBNull.Value;

        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            return null;
        }

        return new JobApplicationResponseDto
        {
            ApplicationId = reader.GetInt32(
                reader.GetOrdinal("ApplicationId")),

            StudentRegistrationId = reader.GetInt32(
                reader.GetOrdinal("StudentRegistrationId")),

            JobId = reader.GetInt32(
                reader.GetOrdinal("JobId")),

            ApplicationStatus = reader.GetString(
                reader.GetOrdinal("ApplicationStatus")),

            Remarks = reader.IsDBNull(reader.GetOrdinal("Remarks"))
                ? null
                : reader.GetString(reader.GetOrdinal("Remarks"))
        };
    }


    public async Task<List<JobApplicationResponseDto>> GetStudentJobApplicationsAsync(
        string aspNetUserId)
    {
        return await _context.Database
            .SqlQueryRaw<JobApplicationResponseDto>(
                "EXEC erpsystem.sp_GetStudentJobApplications @AspNetUserId = {0}",
                aspNetUserId)
            .ToListAsync();
    }


}
