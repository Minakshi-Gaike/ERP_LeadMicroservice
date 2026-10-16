using StudentManagementv1.Application.Configuration;
using StudentManagementv1.Application.Interfaces;
using StudentManagementv1.Application.Interfaces.Authentication;
using StudentManagementv1.Application.Interfaces.Branch;
using StudentManagementv1.Application.Interfaces.CodeGeneration;
using StudentManagementv1.Application.Interfaces.Course;
using StudentManagementv1.Application.Interfaces.Qualification;
using StudentManagementv1.Application.Interfaces.Registration;
using StudentManagementv1.Application.Interfaces.StudentDetails;
using StudentManagementv1.Application.Interfaces.StudentPayment;
using StudentManagementv1.Application.Interfaces.StudentQualification;
using StudentManagementv1.Application.Interfaces.StudentRegistration;
using StudentManagementv1.Infrastructure.Repositories;
using StudentManagementv1.Infrastructure.Services;
using StudentManagementv1.Infrastructure.Services.Authentication;
using StudentManagementv1.Infrastructure.Services.Branch;
using StudentManagementv1.Infrastructure.Services.CodeGeneration;
using StudentManagementv1.Infrastructure.Services.Course;
using StudentManagementv1.Infrastructure.Services.Qualification;
using StudentManagementv1.Infrastructure.Services.Registration;
using StudentManagementv1.Infrastructure.Services.StudentDetails;
using StudentManagementv1.Infrastructure.Services.StudentPayment;
using StudentManagementv1.Infrastructure.Services.StudentQualification;
using StudentManagementv1.Infrastructure.Services.StudentRegistration;


namespace StudentManagementv1.API.Configuration
{
    public static class ServiceConfiguration
    {
        public static IServiceCollection AddServiceConfiguration(
            this IServiceCollection services,
            IConfiguration configuration)
        {

            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                    .AllowAnyHeader()
                    .AllowAnyMethod();
                });
            });

            services.Configure<JwtSettings>(
                configuration.GetSection("Jwt"));

            services.AddScoped<IJwtService, JwtService>();

            services.AddScoped<IGenericRepository, GenericRepository>();

            services.AddScoped<IStudentDetailsService, StudentDetailsService>();

            services.AddScoped<IStudentQualificationService,StudentQualificationService>();

            services.AddScoped<IRegistrationService,RegistrationService>();

            services.AddScoped<IStudentPaymentService,StudentPaymentService>();

            services.AddScoped<IRegistrationCodeService, RegistrationCodeService>();

            services.AddHttpClient<IBranchServiceClient, BranchServiceClient>(client =>
            {
                client.BaseAddress = new Uri(
                    configuration["ServiceUrls:UserManagement"]!
                );
            });

            services.AddHttpClient<IBranchServiceClient, BranchServiceClient>();

            services.AddScoped<IPermanentIdentificationNumberService,PermanentIdentificationNumberService>();

            services.AddHttpClient<IQualificationServiceClient, QualificationServiceClient>(client =>
            {
                client.BaseAddress = new Uri(
                    configuration["ServiceUrls:LeadManagement"]!
                );
            });

            services.AddHttpClient<ICourseServiceClient, CourseServiceClient>(client =>
            {
                client.BaseAddress = new Uri(
                    configuration["ServiceUrls:LeadManagement"]!
                );
            });

            services.AddScoped<IStudentRegistrationService, StudentRegistrationService>();

            services.AddScoped<IPasswordGenerationService, PasswordGenerationService>();

            services.AddScoped<IStudentCodeService, StudentCodeService>();

            services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));

            services.AddScoped<IEmailService, EmailService>();

            services.AddScoped<IStudentLoginService, StudentLoginService>();

            return services;
        }
    }
}