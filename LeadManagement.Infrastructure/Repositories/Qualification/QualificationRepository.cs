using Dapper;
using LeadManagement.Application.Interfaces.Repositories.Qualification;
using LeadManagement.Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace LeadManagement.Infrastructure.Repositories
{
    public class QualificationRepository : IQualificationRepository
    {
        private readonly IConfiguration _configuration;

        public QualificationRepository(IConfiguration configuration)
        {
            _configuration = configuration;

            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
        }

        private SqlConnection CreateConnection()
        {
            return new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));
        }

        // INSERT
        public async Task<int> InsertAsync(TblQualification qualification)
        {
            using var connection = CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@Type", "Insert");
            parameters.Add("@qualification", qualification.Qualification);

            await connection.ExecuteAsync(
                "erpsystem.sp_tblqualifications",
                parameters,
                commandType: CommandType.StoredProcedure);

            // Get generated Qualification ID
            var qualificationId = await connection.QuerySingleAsync<int>(
                @"SELECT TOP 1 qualification_id
                  FROM erpsystem.tblqualifications
                  WHERE qualification = @qualification
                    AND flag = 0
                  ORDER BY qualification_id DESC",
                new
                {
                    qualification = qualification.Qualification
                });

            return qualificationId;
        }

        // UPDATE
        public async Task<bool> UpdateAsync(TblQualification qualification)
        {
            using var connection = CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@Type", "Update");
            parameters.Add("@qualification_id", qualification.QualificationId);
            parameters.Add("@qualification", qualification.Qualification);

            var rowsAffected = await connection.QuerySingleAsync<int>(
                "erpsystem.sp_tblqualifications",
                parameters,
                commandType: CommandType.StoredProcedure);

            return rowsAffected > 0;
        }

        // DELETE
        public async Task<bool> DeleteAsync(int qualificationId)
        {
            using var connection = CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@Type", "Delete");
            parameters.Add("@qualification_id", qualificationId);

            var rowsAffected = await connection.QuerySingleAsync<int>(
                "erpsystem.sp_tblqualifications",
                parameters,
                commandType: CommandType.StoredProcedure);

            return rowsAffected > 0;
        }

        // RESTORE
        public async Task<bool> RestoreAsync(int qualificationId)
        {
            using var connection = CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@Type", "Restore");
            parameters.Add("@qualification_id", qualificationId);

            var rowsAffected = await connection.QuerySingleAsync<int>(
                "erpsystem.sp_tblqualifications",
                parameters,
                commandType: CommandType.StoredProcedure);

            return rowsAffected > 0;
        }

        // GET BY ID
        public async Task<TblQualification?> GetByIdAsync(int qualificationId)
        {
            using var connection = CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@Type", "GetById");
            parameters.Add("@qualification_id", qualificationId);

            return await connection.QueryFirstOrDefaultAsync<TblQualification>(
                "erpsystem.sp_tblqualifications",
                parameters,
                commandType: CommandType.StoredProcedure);
        }

        // GET ALL
        public async Task<IEnumerable<TblQualification>> GetAllAsync()
        {
            using var connection = CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@Type", "GetAll");

            return await connection.QueryAsync<TblQualification>(
                "erpsystem.sp_tblqualifications",
                parameters,
                commandType: CommandType.StoredProcedure);
        }
    }
}