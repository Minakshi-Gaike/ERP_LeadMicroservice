
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using PlacementManagement.Application.Interfaces;
using PlacementManagement.Application.Interfaces.Services;
using PlacementManagement.Infrastructure.Clients;
using PlacementManagement.Infrastructure.Configuration;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// HttpClient Configuration for Student Management API
builder.Services.AddHttpClient("StudentManagement", client =>
{
    var baseUrl = builder.Configuration["StudentManagementApi:BaseUrl"];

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

// Database Configuration
builder.Services.AddPlacementDatabaseConfiguration(
    builder.Configuration);

// Register Repositories and Services
builder.Services.AddPlacementServices();

// JWT Authentication Configuration
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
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
        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                var logger = context.HttpContext.RequestServices
                    .GetRequiredService<ILogger<Program>>();

                logger.LogError(
                    context.Exception,
                    "JWT authentication failed.");

                return Task.CompletedTask;
            }
        };
    });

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

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
