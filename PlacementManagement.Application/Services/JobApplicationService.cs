
using PlacementManagement.Application.DTOs;
using PlacementManagement.Application.Interfaces.Repositories;
using PlacementManagement.Application.Interfaces.Services;

namespace PlacementManagement.Application.Services;

public class JobApplicationService : IJobApplicationService
{
    private readonly IJobApplicationRepository _repository;
    private readonly IStudentManagementClient _studentManagementClient;

    public JobApplicationService(
        IJobApplicationRepository repository,
        IStudentManagementClient studentManagementClient)
    {
        _repository = repository;
        _studentManagementClient = studentManagementClient;
    }

    public async Task<int> ApplyForJobAsync(
        string aspNetUserId,
        ApplyJobRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(aspNetUserId))
        {
            throw new ArgumentException(
                "User ID is required.",
                nameof(aspNetUserId));
        }

        if (dto == null || dto.JobId <= 0)
        {
            throw new ArgumentException(
                "Please select a valid job.",
                nameof(dto));
        }

        // Step 1: Find the logged-in student's registration ID.
        var registrationId =
            await _repository.GetRegistrationIdByUserIdAsync(aspNetUserId);

        // Step 2: Get registration details from Student Management API.
        var registration =
            await _studentManagementClient.GetRegistrationByIdAsync(registrationId);

        if (registration == null)
        {
            throw new InvalidOperationException(
                "Student registration details could not be retrieved.");
        }

        if (registration.RegistrationId != registrationId)
        {
            throw new InvalidOperationException(
                "The returned student registration does not match the logged-in user.");
        }

        if (!string.Equals(
                registration.CurrentStatus,
                "Active",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Only students with an active registration can apply for jobs.");
        }

        // Step 3: Submit the application using the existing repository.
        return await _repository.ApplyForJobAsync(

            aspNetUserId,
            dto);
    }

    public async Task<List<JobApplicationResponseDto>> GetAllApplicationsAsync()
    {
        return await _repository.GetAllApplicationsAsync();
    }

}
