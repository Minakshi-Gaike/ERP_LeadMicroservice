
using StudentManagementv1.Application.DTOs.Branch;
using StudentManagementv1.Application.Interfaces.Branch;
using System.Net.Http.Json;

namespace StudentManagementv1.Infrastructure.Services.Branch
{
    public class BranchServiceClient : IBranchServiceClient
    {
        private readonly HttpClient _httpClient;

        public BranchServiceClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string?> GetBranchCodeAsync(int branchId)
        {
            var response =
                await _httpClient.GetFromJsonAsync<BranchByIdApiResponse>(
                    $"api/Branch/get-by-id/{branchId}");

            return response?.Data?.BranchCode;
        }

        public async Task<List<BranchDto>> GetAllBranchesAsync()
        {
            var response =
                await _httpClient.GetFromJsonAsync<BranchListApiResponse>(
                    "api/Branch/get-all");

            return response?.Data ?? new List<BranchDto>();
        }
    }

    internal class BranchByIdApiResponse
    {
        public int StatusCode { get; set; }

        public string? Message { get; set; }

        public BranchDto? Data { get; set; }
    }

    internal class BranchListApiResponse
    {
        public int StatusCode { get; set; }

        public string? Message { get; set; }

        public List<BranchDto>? Data { get; set; }
    }
}

