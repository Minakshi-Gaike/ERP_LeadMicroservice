
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PlacementManagement.Application.Interfaces.Repositories;
using PlacementManagement.Application.Interfaces.Repositories.JobApplicationNotification;
using PlacementManagement.Application.Interfaces.Services;
using PlacementManagement.Application.Services;
using PlacementManagement.Infrastructure.Persistence;
using PlacementManagement.Infrastructure.Repositories;

namespace PlacementManagement.Infrastructure.Configuration;

public static class DatabaseConfiguration
{
    public static IServiceCollection AddPlacementDatabaseConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        // Job Application Notification registrations
        services.AddScoped<
            IJobApplicationNotificationRepository,
            JobApplicationNotificationRepository>();

        services.AddScoped<
            IJobApplicationNotificationService,
            JobApplicationNotificationService>();

        return services;
    }
}
