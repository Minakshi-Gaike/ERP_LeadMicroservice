
using Dapper;
using LeadManagement.Application.DTOs.Enquiry;
using LeadManagement.Application.Interfaces.Repositories.Enquiry;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace LeadManagement.Infrastructure.Repositories.Enquiry
{
    public class EnquiryRepository : IEnquiryRepository
    {
        private readonly IConfiguration _configuration;

        public EnquiryRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));
        }

        // =====================================================
        // CHECK EMAIL EXISTS
        // =====================================================

        public async Task<bool> EmailExistsAsync(
            string emailAddress,
            int? excludeEnquiryId = null)
        {
            using var connection = CreateConnection();

            const string query = @"
                SELECT CASE WHEN EXISTS
                (
                    SELECT 1
                    FROM erpsystem.tblenquiries
                    WHERE LOWER(LTRIM(RTRIM(email_address))) =
                          LOWER(LTRIM(RTRIM(@EmailAddress)))
                      AND DeletedAt IS NULL
                      AND (@ExcludeEnquiryId IS NULL
                           OR enquiry_id <> @ExcludeEnquiryId)
                )
                THEN 1 ELSE 0 END;";

            return await connection.ExecuteScalarAsync<bool>(
                query,
                new
                {
                    EmailAddress = emailAddress,
                    ExcludeEnquiryId = excludeEnquiryId
                });
        }

        // =====================================================
        // CHECK MOBILE EXISTS
        // =====================================================

        public async Task<bool> MobileExistsAsync(
            string mobileNumber,
            int? excludeEnquiryId = null)
        {
            using var connection = CreateConnection();

            const string query = @"
                SELECT CASE WHEN EXISTS
                (
                    SELECT 1
                    FROM erpsystem.tblenquiries
                    WHERE LTRIM(RTRIM(mobile_number)) =
                          LTRIM(RTRIM(@MobileNumber))
                      AND DeletedAt IS NULL
                      AND (@ExcludeEnquiryId IS NULL
                           OR enquiry_id <> @ExcludeEnquiryId)
                )
                THEN 1 ELSE 0 END;";

            return await connection.ExecuteScalarAsync<bool>(
                query,
                new
                {
                    MobileNumber = mobileNumber,
                    ExcludeEnquiryId = excludeEnquiryId
                });
        }

        // =====================================================
        // CREATE
        // =====================================================

        public async Task<int> CreateAsync(EnquiryDto enquiry)
        {
            using var connection = CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@Action", "INSERT");
            parameters.Add("@enquiry_date", enquiry.EnquiryDate);
            parameters.Add("@candidate_name", enquiry.CandidateName);
            parameters.Add("@gender", enquiry.Gender);
            parameters.Add("@local_address", enquiry.LocalAddress);
            parameters.Add("@email_address", enquiry.EmailAddress);
            parameters.Add("@mobile_number", enquiry.MobileNumber);
            parameters.Add("@birth_date", enquiry.BirthDate);
            parameters.Add("@enquiry_fors", enquiry.EnquiryFors);
            parameters.Add("@interested_topics", enquiry.InterestedTopics);
            parameters.Add("@status", enquiry.Status);

            return await connection.QuerySingleAsync<int>(
                "erpsystem.sp_tblenquiries",
                parameters,
                commandType: CommandType.StoredProcedure);
        }

        // =====================================================
        // UPDATE
        // =====================================================

        public async Task<bool> UpdateAsync(UpdateEnquiryDto enquiry)
        {
            using var connection = CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@Action", "UPDATE");
            parameters.Add("@enquiry_id", enquiry.EnquiryId);
            parameters.Add("@enquiry_date", enquiry.EnquiryDate);
            parameters.Add("@candidate_name", enquiry.CandidateName);
            parameters.Add("@gender", enquiry.Gender);
            parameters.Add("@local_address", enquiry.LocalAddress);
            parameters.Add("@email_address", enquiry.EmailAddress);
            parameters.Add("@mobile_number", enquiry.MobileNumber);
            parameters.Add("@birth_date", enquiry.BirthDate);
            parameters.Add("@qualification_id", enquiry.QualificationID);
            parameters.Add("@qualification", enquiry.Qualification);
            parameters.Add("@source_id", enquiry.SourceId);
            parameters.Add("@lead_sources", enquiry.LeadSources);
            parameters.Add("@enquiry_fors", enquiry.EnquiryFors);
            parameters.Add("@interested_topics", enquiry.InterestedTopics);
            parameters.Add("@status", enquiry.Status);

            await connection.ExecuteAsync(
                "erpsystem.sp_tblenquiries",
                parameters,
                commandType: CommandType.StoredProcedure);

            return true;
        }

        // =====================================================
        // GET BY ID
        // =====================================================

        public async Task<EnquiryDto?> GetByIdAsync(int enquiryId)
        {
            using var connection = CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@Action", "GETBYID");
            parameters.Add("@enquiry_id", enquiryId);

            return await connection.QueryFirstOrDefaultAsync<EnquiryDto>(
                "erpsystem.sp_tblenquiries",
                parameters,
                commandType: CommandType.StoredProcedure);
        }

        // =====================================================
        // GET ALL
        // =====================================================

        public async Task<IEnumerable<EnquiryDto>> GetAllAsync()
        {
            using var connection = CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@Action", "GETALL");

            return await connection.QueryAsync<EnquiryDto>(
                "erpsystem.sp_tblenquiries",
                parameters,
                commandType: CommandType.StoredProcedure);
        }

        // =====================================================
        // DELETE
        // =====================================================

        public async Task<bool> DeleteAsync(int enquiryId)
        {
            using var connection = CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@Action", "DELETE");
            parameters.Add("@enquiry_id", enquiryId);

            await connection.ExecuteAsync(
                "erpsystem.sp_tblenquiries",
                parameters,
                commandType: CommandType.StoredProcedure);

            return true;
        }

        // =====================================================
        // RESTORE
        // =====================================================

        public async Task<bool> RestoreAsync(int enquiryId)
        {
            using var connection = CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@Action", "RESTORE");
            parameters.Add("@enquiry_id", enquiryId);

            await connection.ExecuteAsync(
                "erpsystem.sp_tblenquiries",
                parameters,
                commandType: CommandType.StoredProcedure);

            return true;
        }

        // =====================================================
        // GET CANDIDATES
        // =====================================================

        public async Task<IEnumerable<EnquiryDto>> GetCandidatesAsync()
        {
            using var connection = CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@Action", "GETCANDIDATES");

            return await connection.QueryAsync<EnquiryDto>(
                "erpsystem.sp_tblenquiries",
                parameters,
                commandType: CommandType.StoredProcedure);
        }
    }
}
