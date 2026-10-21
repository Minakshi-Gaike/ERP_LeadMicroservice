
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using PlacementManagement.Application.Interfaces;
using PlacementManagement.Application.Interfaces.Repositories;
using PlacementManagement.Application.Interfaces.Services;
using PlacementManagement.Application.Services;
using PlacementManagement.Infrastructure.Configuration;
using PlacementManagement.Infrastructure.Repositories;
using PlacementManagement.Infrastructure.Repositories.JobVacancy;
using System.Text;
using PlacementManagement.Infrastructure.Clients;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddTransient<StudentManagementClient>();


// HttpClient Configuration for Student Management API
builder.Services.AddHttpClient("StudentManagement", client =>
{
    var baseUrl = builder.Configuration[
        "StudentManagementApi:BaseUrl"];

    if (string.IsNullOrWhiteSpace(baseUrl) ||
        !Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri) ||
        (uri.Scheme != Uri.UriSchemeHttps &&
         uri.Scheme != Uri.UriSchemeHttp))
    {
        throw new InvalidOperationException(
            "Student Management API BaseUrl is missing or invalid in appsettings.json.");
    }

    client.BaseAddress = uri;
    client.Timeout = TimeSpan.FromSeconds(30);
});

// Register Student Management Client
builder.Services.AddTransient<
    IStudentManagementClient,
    StudentManagementClient>();
// Register Student Management Client
builder.Services.AddTransient<IStudentManagementClient, StudentManagementClient>();


// Database Configuration
builder.Services.AddPlacementDatabaseConfiguration(
    builder.Configuration);

// Repository Dependency Injection
builder.Services.AddScoped<IJobVacancyRepository, JobVacancyRepository>();

builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();
builder.Services.AddScoped<IJobApplicationRepository, JobApplicationRepository>();

//Services
builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<IJobVacancyService, JobVacancyService>(); 
builder.Services.AddScoped<IJobApplicationService,  JobApplicationService>();


// JWT Authentication Configuration
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    // Student Management JWT
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],

            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    builder.Configuration["Jwt:Key"]
                    ?? throw new InvalidOperationException(
                        "Student Management JWT Key is not configured.")))
        };
    });
    //// User Management JWT
    //.AddJwtBearer("UserManagementBearer", options =>
    //{
    //    options.TokenValidationParameters = new TokenValidationParameters
    //    {
    //        ValidateIssuer = true,
    //        ValidIssuer = builder.Configuration["UserManagementJwt:Issuer"],

    //        ValidateAudience = true,
    //        ValidAudience = builder.Configuration["UserManagementJwt:Audience"],

    //        ValidateLifetime = true,

    //        ValidateIssuerSigningKey = true,
    //        IssuerSigningKey = new SymmetricSecurityKey(
    //            Encoding.UTF8.GetBytes(
    //                builder.Configuration["UserManagementJwt:Key"]
    //                ?? throw new InvalidOperationException(
    //                    "User Management JWT Key is not configured.")))
    //    };
    //});



// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();


builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer",
        new Microsoft.OpenApi.OpenApiSecurityScheme
        {
            Type = Microsoft.OpenApi.SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Enter the Student Management JWT token."
        });

    options.AddSecurityRequirement(document =>
        new Microsoft.OpenApi.OpenApiSecurityRequirement
        {
            [
                new Microsoft.OpenApi.OpenApiSecuritySchemeReference(
                    "Bearer", document)
            ] = []
        });
});


var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

// Authentication must come before Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
