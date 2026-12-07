
using Dapper;
using LeadManagement.Application.Interfaces.Repositories.EnquiryFollowup;
using LeadManagement.Domain.Entities.EnquiryFollowup;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace LeadManagement.Infrastructure.Repositories.EnquiryFollowup
{
    public class EnquiryFollowupRepository : IEnquiryFollowupRepository
    {
        private readonly IConfiguration _configuration;

        private const string StoredProcedure =
            "erpsystem.sp_tblenquiry_followups";

        public EnquiryFollowupRepository(IConfiguration configuration)
        {
            _configuration = configuration;

            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
        }

        private SqlConnection CreateConnection()
        {
            var connectionString =
                _configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "DefaultConnection connection string is missing.");
            }

            return new SqlConnection(connectionString);
        }

        // =====================================================
        // INSERT
        // =====================================================

        public async Task<int> InsertAsync(TblEnquiryFollowup followup)
        {
            using var connection = CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@Action", "INSERT");
            parameters.Add("@enquiry_id", followup.EnquiryId);
            parameters.Add("@source_id", followup.SourceId);
            parameters.Add("@follow_up_date", followup.FollowUpDate);
            parameters.Add("@follow_up_by", followup.FollowUpBy);
            parameters.Add("@description", followup.Description);
            parameters.Add("@status", followup.Status);
            parameters.Add("@next_followup_date", followup.NextFollowupDate);

            var result = await connection.QuerySingleAsync<dynamic>(
                StoredProcedure,
                parameters,
                commandType: CommandType.StoredProcedure);

            return Convert.ToInt32((object)result.followup_id);
        }

        // =====================================================
        // UPDATE
        // =====================================================

        public async Task<bool> UpdateAsync(TblEnquiryFollowup followup)
        {
            using var connection = CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@Action", "UPDATE");
            parameters.Add("@followup_id", followup.FollowupId);
            parameters.Add("@enquiry_id", followup.EnquiryId);
            parameters.Add("@source_id", followup.SourceId);
            parameters.Add("@follow_up_date", followup.FollowUpDate);
            parameters.Add("@follow_up_by", followup.FollowUpBy);
            parameters.Add("@description", followup.Description);
            parameters.Add("@status", followup.Status);
            parameters.Add("@next_followup_date", followup.NextFollowupDate);

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                StoredProcedure,
                parameters,
                commandType: CommandType.StoredProcedure);

            return result != null;
        }

        // =====================================================
        // DELETE
        // =====================================================

        public async Task<bool> DeleteAsync(int followupId)
        {
            using var connection = CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@Action", "DELETE");
            parameters.Add("@followup_id", followupId);

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                StoredProcedure,
                parameters,
                commandType: CommandType.StoredProcedure);

            return result != null;
        }

        // =====================================================
        // RESTORE
        // =====================================================

        public async Task<bool> RestoreAsync(int followupId)
        {
            using var connection = CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@Action", "RESTORE");
            parameters.Add("@followup_id", followupId);

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                StoredProcedure,
                parameters,
                commandType: CommandType.StoredProcedure);

            return result != null;
        }

        // =====================================================
        // GET BY ID
        // =====================================================

        public async Task<TblEnquiryFollowup?> GetByIdAsync(int followupId)
        {
            using var connection = CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@Action", "GETBYID");
            parameters.Add("@followup_id", followupId);

            return await connection.QueryFirstOrDefaultAsync<TblEnquiryFollowup>(
                StoredProcedure,
                parameters,
                commandType: CommandType.StoredProcedure);
        }

        // =====================================================
        // GET ALL
        // =====================================================

        public async Task<IEnumerable<TblEnquiryFollowup>> GetAllAsync()
        {
            using var connection = CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@Action", "GETALL");

            return await connection.QueryAsync<TblEnquiryFollowup>(
                StoredProcedure,
                parameters,
                commandType: CommandType.StoredProcedure);
        }

        // =====================================================
        // GET BY ENQUIRY ID
        // =====================================================

        public async Task<IEnumerable<TblEnquiryFollowup>> GetByEnquiryIdAsync(
            int enquiryId)
        {
            using var connection = CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@Action", "GETBYENQUIRYID");
            parameters.Add("@enquiry_id", enquiryId);

            return await connection.QueryAsync<TblEnquiryFollowup>(
                StoredProcedure,
                parameters,
                commandType: CommandType.StoredProcedure);
        }
        // =====================================================
        // CHECK ENQUIRY EXISTS
        // =====================================================

       
        public async Task<bool> EnquiryExistsAsync(int enquiryId)
        {
            using var connection = CreateConnection();

            const string sql = @"
        SELECT CASE
            WHEN EXISTS
            (
                SELECT 1
                FROM erpsystem.tblenquiries
                WHERE enquiry_id = @EnquiryId
                  AND DeletedAt IS NULL
            )
            THEN CAST(1 AS BIT)
            ELSE CAST(0 AS BIT)
        END;";

            return await connection.ExecuteScalarAsync<bool>(
                sql,
                new { EnquiryId = enquiryId });
        }
    }
}
