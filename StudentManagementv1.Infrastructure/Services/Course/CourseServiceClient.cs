using StudentManagementv1.Application.DTOs.Course;
using StudentManagementv1.Application.Interfaces.Course;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace StudentManagementv1.Infrastructure.Services.Course
{
    public class CourseServiceClient : ICourseServiceClient
    {
        private readonly HttpClient _httpClient;

        public CourseServiceClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<CourseDto>> GetAllCoursesAsync()
        {
            var response =
                await _httpClient.GetFromJsonAsync<List<CourseDto>>(
                    "api/TrainingCourse");

            return response ?? new List<CourseDto>();
        }

        public async Task<CourseDto?> GetCourseByIdAsync(int courseId)
        {
            return await _httpClient.GetFromJsonAsync<CourseDto>(
                $"api/TrainingCourse/{courseId}");
        }
    }
}
