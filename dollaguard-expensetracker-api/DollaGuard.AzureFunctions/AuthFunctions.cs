using DollaGuard.Infrastructure.Services;
using DollaGuard.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using System.Text.Json;

namespace DollaGuard.AzureFunctions;

public class AuthFunctions
{
    private readonly ILogger<AuthFunctions> _logger;
    private readonly IAuthService _authService;

    public AuthFunctions(ILogger<AuthFunctions> logger, IAuthService authService)
    {
        _logger = logger;
        _authService = authService;
    }

    [Function("Register")]
    public async Task<IActionResult> Register([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "auth/register")] HttpRequest req)
    {
        _logger.LogInformation("Processing user registration request.");

        try
        {
            var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            var createUserDto = JsonSerializer.Deserialize<CreateUserDto>(requestBody, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (createUserDto == null)
            {
                return new BadRequestObjectResult(new { message = "Invalid request body" });
            }

            var response = await _authService.RegisterAsync(createUserDto);
            return new OkObjectResult(response);
        }
        catch (InvalidOperationException ex)
        {
            return new BadRequestObjectResult(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred during registration");
            return new ObjectResult(new { message = "An error occurred during registration" })
            {
                StatusCode = 500
            };
        }
    }

    [Function("Login")]
    public async Task<IActionResult> Login([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "auth/login")] HttpRequest req)
    {
        _logger.LogInformation("Processing user login request.");

        try
        {
            var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            var loginDto = JsonSerializer.Deserialize<LoginDto>(requestBody, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (loginDto == null)
            {
                return new BadRequestObjectResult(new { message = "Invalid request body" });
            }

            var response = await _authService.LoginAsync(loginDto);
            return new OkObjectResult(response);
        }
        catch (UnauthorizedAccessException ex)
        {
            return new UnauthorizedObjectResult(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred during login");
            return new ObjectResult(new { message = "An error occurred during login" })
            {
                StatusCode = 500
            };
        }
    }
}