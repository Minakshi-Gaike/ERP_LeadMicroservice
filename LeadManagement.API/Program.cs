
using LeadManagement.API.Middleware;
using LeadManagement.Application.Interfaces.Repositories;
using LeadManagement.Application.Interfaces.Repositories.Enquiry;
using LeadManagement.Application.Interfaces.Repositories.EnquiryFollowup;
using LeadManagement.Application.Interfaces.Repositories.Lead;
using LeadManagement.Application.Interfaces.Repositories.LeadFollowup;
using LeadManagement.Application.Interfaces.Repositories.LeadSource;
using LeadManagement.Application.Interfaces.Repositories.Qualification;
using LeadManagement.Application.Interfaces.Repositories.TrainingCourse;
using LeadManagement.Application.Interfaces.Services;
using LeadManagement.Application.Interfaces.Services.Enquiry;
using LeadManagement.Application.Interfaces.Services.Lead;
using LeadManagement.Application.Services;
using LeadManagement.Application.Services.Enquiry;
using LeadManagement.Application.Services.Lead;
using LeadManagement.Infrastructure.Repositories;
using LeadManagement.Infrastructure.Repositories.Enquiry;
using LeadManagement.Infrastructure.Repositories.EnquiryFollowup;
using LeadManagement.Infrastructure.Repositories.Lead;
using LeadManagement.Infrastructure.Repositories.LeadSource;
using LeadManagement.Infrastructure.Repositories.TrainingCourse;
using LeadManagement.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Serilog;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// =====================================================
// SERILOG CONFIGURATION
// =====================================================

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        "Logs/leadmanagement-.log",
        rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// =====================================================
// CORS CONFIGURATION
// =====================================================

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// =====================================================
// JWT AUTHENTICATION CONFIGURATION
// =====================================================

var jwtSettings = builder.Configuration.GetSection("JwtSettings");

var jwtKey = jwtSettings["Key"];
var jwtIssuer = jwtSettings["Issuer"];
var jwtAudience = jwtSettings["Audience"];

if (string.IsNullOrWhiteSpace(jwtKey) ||
    string.IsNullOrWhiteSpace(jwtIssuer) ||
    string.IsNullOrWhiteSpace(jwtAudience))
{
    throw new InvalidOperationException(
        "JWT configuration is missing. Check JwtSettings in appsettings.json.");
}

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,

            ValidateAudience = true,
            ValidAudience = jwtAudience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)),

            ValidateLifetime = true,

            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.Name,

            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// =====================================================
// CONTROLLERS AND MODEL VALIDATION
// =====================================================

builder.Services
    .AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    x => x.Key,
                    x => x.Value!.Errors
                        .Select(e =>
                            string.IsNullOrWhiteSpace(e.ErrorMessage)
                                ? "Invalid value."
                                : e.ErrorMessage)
                        .ToArray()
                );

            var response = new
            {
                statusCode = StatusCodes.Status400BadRequest,
                message = "One or more validation errors occurred.",
                errors,
                traceId = context.HttpContext.TraceIdentifier
            };

            return new BadRequestObjectResult(response);
        };
    });

// =====================================================
// SWAGGER WITH JWT BEARER AUTHENTICATION
// =====================================================
// =====================================================
// SWAGGER WITH JWT BEARER AUTHENTICATION
// =====================================================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT Bearer Token"
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});


// =====================================================
// REPOSITORY REGISTRATION
// =====================================================

builder.Services.AddScoped<ILeadRepository, LeadRepository>();
builder.Services.AddScoped<ITrainingCourseRepository, TrainingCourseRepository>();
builder.Services.AddScoped<IEnquiryFollowupRepository, EnquiryFollowupRepository>();
builder.Services.AddScoped<IEnquiryRepository, EnquiryRepository>();
builder.Services.AddScoped<ILeadFollowupRepository, LeadFollowupRepository>();
builder.Services.AddScoped<IQualificationRepository, QualificationRepository>();
builder.Services.AddScoped<ILeadSourceRepository, LeadSourceRepository>();
builder.Services.AddScoped<ILeadImportRepository, LeadImportRepository>();

// =====================================================
// SERVICE REGISTRATION
// =====================================================

builder.Services.AddScoped<ILeadService, LeadService>();
builder.Services.AddScoped<ITrainingCourseService, TrainingCourseService>();
builder.Services.AddScoped<IEnquiryFollowupService, EnquiryFollowupService>();
builder.Services.AddScoped<IEnquiryService, EnquiryService>();
builder.Services.AddScoped<ILeadFollowupService, LeadFollowupService>();
builder.Services.AddScoped<IQualificationService, QualificationService>();
builder.Services.AddScoped<ILeadSourceService, LeadSourceService>();
builder.Services.AddScoped<ILeadImportService, LeadImportService>();

// =====================================================
// BUILD APPLICATION
// =====================================================

var app = builder.Build();

// =====================================================
// GLOBAL EXCEPTION HANDLING
// =====================================================

app.UseMiddleware<ExceptionHandlingMiddleware>();

// =====================================================
// SWAGGER
// =====================================================

app.UseSwagger();
app.UseSwaggerUI();

// =====================================================
// HTTPS
// =====================================================

app.UseHttpsRedirection();

// =====================================================
// ROUTING AND CORS
// =====================================================

app.UseRouting();

app.UseCors("AllowAll");

// =====================================================
// AUTHENTICATION AND AUTHORIZATION
// =====================================================

app.UseAuthentication();

app.UseAuthorization();

// =====================================================
// CONTROLLERS
// =====================================================

app.MapControllers();

// =====================================================
// RUN APPLICATION
// =====================================================

try
{
    Log.Information("LeadManagement API starting...");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "LeadManagement API terminated unexpectedly.");
}
finally
{
    Log.CloseAndFlush();
}
