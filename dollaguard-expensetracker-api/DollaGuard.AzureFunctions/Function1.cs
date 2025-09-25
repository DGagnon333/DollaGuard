using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace DollaGuard.AzureFunctions;

public class InfoFunction
{
    private readonly ILogger<InfoFunction> _logger;

    public InfoFunction(ILogger<InfoFunction> logger)
    {
        _logger = logger;
    }

    [Function("HealthCheck")]
    public IActionResult HealthCheck([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "health")] HttpRequest req)
    {
        _logger.LogInformation("Health check requested.");
        
        return new OkObjectResult(new 
        { 
            status = "Healthy", 
            timestamp = DateTime.UtcNow,
            service = "DollaGuard Azure Functions API",
            version = Assembly.GetExecutingAssembly().GetName().Version?.ToString()
        });
    }

    [Function("ApiInfo")]
    public IActionResult GetApiInfo([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "")] HttpRequest req)
    {
        _logger.LogInformation("API info requested.");

        var baseUrl = $"{req.Scheme}://{req.Host.Value}";
        
        return new OkObjectResult(new 
        {
            name = "DollaGuard Expense Tracker API",
            version = "v1.0",
            description = "Azure Functions-based API for tracking personal expenses and managing banking accounts",
            baseUrl = baseUrl,
            endpoints = new
            {
                auth = new
                {
                    register = $"{baseUrl}/api/auth/register",
                    login = $"{baseUrl}/api/auth/login"
                },
                expenses = new
                {
                    list = $"{baseUrl}/api/expenses",
                    create = $"{baseUrl}/api/expenses",
                    get = $"{baseUrl}/api/expenses/{{id}}",
                    update = $"{baseUrl}/api/expenses/{{id}}",
                    delete = $"{baseUrl}/api/expenses/{{id}}",
                    categories = $"{baseUrl}/api/expenses/categories",
                    merchants = $"{baseUrl}/api/expenses/merchants"
                },
                bankingAccounts = new
                {
                    list = $"{baseUrl}/api/banking-accounts",
                    create = $"{baseUrl}/api/banking-accounts",
                    get = $"{baseUrl}/api/banking-accounts/{{id}}",
                    update = $"{baseUrl}/api/banking-accounts/{{id}}",
                    delete = $"{baseUrl}/api/banking-accounts/{{id}}",
                    connect = $"{baseUrl}/api/banking-accounts/connect"
                },
                health = $"{baseUrl}/api/health"
            },
            documentation = "This is the migrated Azure Functions version of the DollaGuard API with full banking account management"
        });
    }
}