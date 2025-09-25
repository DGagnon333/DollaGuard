using DollaGuard.Infrastructure.Data;
using DollaGuard.Infrastructure.Mapping;
using DollaGuard.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Azure.Functions.Worker;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication(builder =>
    {
        // Configure middleware pipeline for Azure Functions
        // Note: Authentication and Authorization middleware are not configured here
        // They are handled differently in Azure Functions
    })
    .ConfigureServices((hostContext, services) =>
    {
        var configuration = hostContext.Configuration;

        // Application Insights for monitoring
        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();

        // Add AutoMapper
        services.AddAutoMapper(typeof(AutoMapperProfile));

        // Add Entity Framework
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // Add Authentication (for validation, not middleware)
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(configuration["Jwt:Key"] ?? "default-key"))
                };
            });

        services.AddAuthorization();

        // Add Business Services
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IBankingAccountService, BankingAccountService>();
        services.AddScoped<IExpenseService, ExpenseService>();

        // Add CORS for Azure Functions
        services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", policy =>
            {
                policy.AllowAnyOrigin()
                      .AllowAnyMethod()
                      .AllowAnyHeader();
            });
        });
    })
    .Build();

// Ensure database is created on startup
using (var scope = host.Services.CreateScope())
{
    try
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        // In development, ensure database is created
        if (dbContext.Database.IsSqlServer())
        {
            dbContext.Database.EnsureCreated();
        }
    }
    catch (Exception ex)
    {
        // Log the error but don't fail the startup
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while ensuring the database was created.");
    }
}

host.Run();
