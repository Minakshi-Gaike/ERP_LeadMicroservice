using StudentManagementv1.Application.Contracts;

namespace StudentManagementv1.Application.Interfaces
{
    public interface IGenericRepository
    {
        Task<List<T>> ExecuteQueryAsync<T>(
            string storedProcedure,
            params StoredProcedureParameter[] parameters)
            where T : class;

        Task<int> ExecuteNonQueryAsync(
            string storedProcedure,
            params StoredProcedureParameter[] parameters);
    }
}