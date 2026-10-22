
using Microsoft.Extensions.DependencyInjection;
using PlacementManagement.Application.Interfaces;
using PlacementManagement.Application.Interfaces.Repositories;
using PlacementManagement.Application.Interfaces.Repositories.company;
using PlacementManagement.Application.Interfaces.Repositories.JobApplicationNotification;
using PlacementManagement.Application.Interfaces.Services;
using PlacementManagement.Application.Services;
using PlacementManagement.Infrastructure.Repositories;
using PlacementManagement.Infrastructure.Repositories.JobVacancy;

namespace PlacementManagement.Infrastructure.Configuration;

public static class Registration
{
    public static IServiceCollection AddPlacementServices(
        this IServiceCollection services)
    {
        // Repositories
        services.AddScoped<IJobVacancyRepository, JobVacancyRepository>();
        services.AddScoped<ICompanyRepository, CompanyRepository>();
        services.AddScoped<IJobApplicationRepository, JobApplicationRepository>();

        services.AddScoped<IJobApplicationNotificationRepository,JobApplicationNotificationRepository>();

        // Services
        services.AddScoped<ICompanyService, CompanyService>();
        services.AddScoped<IJobVacancyService, JobVacancyService>();
        services.AddScoped<IJobApplicationService, JobApplicationService>();

        services.AddScoped<IJobApplicationNotificationService,JobApplicationNotificationService>();

        return services;
    }
}
