using StudentManagementv1.Application.DTOs.Qualification;
using StudentManagementv1.Application.Interfaces.Qualification;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace StudentManagementv1.Infrastructure.Services.Qualification
{
    public class QualificationServiceClient : IQualificationServiceClient
    {
        private readonly HttpClient _httpClient;

        public QualificationServiceClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<QualificationDto>> GetAllAsync()
        {
            var result = await _httpClient
                .GetFromJsonAsync<List<QualificationDto>>(
                    "api/Qualification");

            return result ?? new List<QualificationDto>();
        }
    }
}
