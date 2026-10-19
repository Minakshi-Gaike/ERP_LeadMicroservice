
using System.Net.Http;
using System.Net.Http.Json;
using PlacementManagement.Application.DTOs;
using PlacementManagement.Application.Interfaces.Services;

namespace PlacementManagement.Infrastructure.Clients;

public class StudentManagementClient : IStudentManagementClient
{
    private readonly HttpClient _httpClient;

    public StudentManagementClient(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("StudentManagement");
    }

    public async Task<StudentRegistrationApiResponseDto?> GetRegistrationByIdAsync(
        int registrationId)
    {
        if (registrationId <= 0)
        {
            throw new ArgumentException(
                "Please provide a valid registration ID.",
                nameof(registrationId));
        }

        var response = await _httpClient.GetAsync(
            $"api/Registration/get-by-id/{registrationId}");

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<StudentRegistrationApiResponseDto>();
    }
}
