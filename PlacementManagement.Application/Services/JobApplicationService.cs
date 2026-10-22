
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

        Console.WriteLine(
    $"RegistrationId: {registration?.RegistrationId}, " +
    $"CurrentStatus: '{registration?.CurrentStatus}'");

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


        var currentStatus = registration.CurrentStatus?.Trim();

        if (!string.Equals(currentStatus, "Active", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(currentStatus, "Registered", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Only students with Active or Registered status can apply for jobs. " +
                $"RegistrationId: {registration.RegistrationId}, " +
                $"CurrentStatus: '{currentStatus ?? "NULL"}'.");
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

    public async Task<JobApplicationResponseDto?> UpdateJobApplicationStatusAsync(
        int applicationId,
        string applicationStatus,
        string? remarks)
    {
        if (applicationId <= 0)
        {
            throw new ArgumentException(
                "Please provide a valid application ID.",
                nameof(applicationId));
        }

        var allowedStatuses = new[]
        {
            "Applied",
            "Shortlisted",
            "Rejected",
            "Selected"
        };

        if (string.IsNullOrWhiteSpace(applicationStatus) ||
            !allowedStatuses.Contains(
                applicationStatus,
                StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Status must be Applied, Shortlisted, Rejected, or Selected.",
                nameof(applicationStatus));
        }

        if (remarks?.Length > 1000)
        {
            throw new ArgumentException(
                "Remarks cannot exceed 1000 characters.",
                nameof(remarks));
        }

        var normalizedStatus = allowedStatuses.First(
            status => string.Equals(
                status,
                applicationStatus,
                StringComparison.OrdinalIgnoreCase));

        return await _repository.UpdateJobApplicationStatusAsync(
            applicationId,
            normalizedStatus,
            remarks);
    }


    public async Task<List<JobApplicationResponseDto>> GetStudentJobApplicationsAsync(
        string aspNetUserId)
    {
        if (string.IsNullOrWhiteSpace(aspNetUserId))
        {
            throw new ArgumentException("Student user ID is required.");
        }

        return await _repository.GetStudentJobApplicationsAsync(aspNetUserId);
    }


}
