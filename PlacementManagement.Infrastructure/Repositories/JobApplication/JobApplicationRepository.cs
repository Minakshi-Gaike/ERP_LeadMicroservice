
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PlacementManagement.Application.DTOs;
using PlacementManagement.Application.Interfaces;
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

    public async Task<int> ApplyForJobAsync(
        string aspNetUserId,
        ApplyJobRequestDto dto)
    {
        var connectionString = _context.Database.GetConnectionString();

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(
            "erpsystem.sp_JobApplications",
            connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add(
            "@AspNetUserId",
            SqlDbType.NVarChar,
            450).Value = aspNetUserId;

        command.Parameters.Add(
            "@JobId",
            SqlDbType.Int).Value = dto.JobId;

        await using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return reader.GetInt32(
                reader.GetOrdinal("ApplicationId"));
        }

        throw new InvalidOperationException(
            "Job application was not created.");
    }
}
