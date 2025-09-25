using DollaGuard.Infrastructure.Services;
using DollaGuard.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Text.Json;

namespace DollaGuard.AzureFunctions;

public class BankingFunctions
{
    private readonly ILogger<BankingFunctions> _logger;
    private readonly IBankingAccountService _bankingAccountService;

    public BankingFunctions(ILogger<BankingFunctions> logger, IBankingAccountService bankingAccountService)
    {
        _logger = logger;
        _bankingAccountService = bankingAccountService;
    }

    [Function("GetUserBankingAccounts")]
    public async Task<IActionResult> GetUserBankingAccounts([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "banking-accounts")] HttpRequest req)
    {
        _logger.LogInformation("Processing get user banking accounts request.");

        try
        {
            var userId = GetCurrentUserId(req);
            var accounts = await _bankingAccountService.GetUserBankingAccountsAsync(userId);
            return new OkObjectResult(accounts);
        }
        catch (UnauthorizedAccessException ex)
        {
            return new UnauthorizedObjectResult(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving banking accounts");
            return new ObjectResult(new { message = "An error occurred while retrieving banking accounts" })
            {
                StatusCode = 500
            };
        }
    }

    [Function("GetBankingAccount")]
    public async Task<IActionResult> GetBankingAccount([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "banking-accounts/{accountId}")] HttpRequest req, string accountId)
    {
        _logger.LogInformation("Processing get banking account request for ID: {AccountId}", accountId);

        try
        {
            var userId = GetCurrentUserId(req);
            
            if (!Guid.TryParse(accountId, out var accountGuid))
            {
                return new BadRequestObjectResult(new { message = "Invalid account ID format" });
            }

            var account = await _bankingAccountService.GetBankingAccountAsync(accountGuid, userId);
            
            if (account == null)
                return new NotFoundObjectResult(new { message = "Banking account not found" });
            
            return new OkObjectResult(account);
        }
        catch (UnauthorizedAccessException ex)
        {
            return new UnauthorizedObjectResult(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving banking account");
            return new ObjectResult(new { message = "An error occurred while retrieving banking account" })
            {
                StatusCode = 500
            };
        }
    }

    [Function("CreateBankingAccount")]
    public async Task<IActionResult> CreateBankingAccount([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "banking-accounts")] HttpRequest req)
    {
        _logger.LogInformation("Processing create banking account request.");

        try
        {
            var userId = GetCurrentUserId(req);
            
            var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            var createDto = JsonSerializer.Deserialize<CreateBankingAccountDto>(requestBody, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (createDto == null)
            {
                return new BadRequestObjectResult(new { message = "Invalid request body" });
            }

            var account = await _bankingAccountService.CreateBankingAccountAsync(createDto, userId);
            
            // Return 201 Created
            var result = new ObjectResult(account)
            {
                StatusCode = 201
            };
            
            return result;
        }
        catch (UnauthorizedAccessException ex)
        {
            return new UnauthorizedObjectResult(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while creating banking account");
            return new ObjectResult(new { message = "An error occurred while creating banking account" })
            {
                StatusCode = 500
            };
        }
    }

    [Function("UpdateBankingAccount")]
    public async Task<IActionResult> UpdateBankingAccount([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "banking-accounts/{accountId}")] HttpRequest req, string accountId)
    {
        _logger.LogInformation("Processing update banking account request for ID: {AccountId}", accountId);

        try
        {
            var userId = GetCurrentUserId(req);
            
            if (!Guid.TryParse(accountId, out var accountGuid))
            {
                return new BadRequestObjectResult(new { message = "Invalid account ID format" });
            }

            var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            var updateDto = JsonSerializer.Deserialize<UpdateBankingAccountDto>(requestBody, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (updateDto == null)
            {
                return new BadRequestObjectResult(new { message = "Invalid request body" });
            }

            var account = await _bankingAccountService.UpdateBankingAccountAsync(accountGuid, updateDto, userId);
            return new OkObjectResult(account);
        }
        catch (UnauthorizedAccessException ex)
        {
            return new UnauthorizedObjectResult(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return new NotFoundObjectResult(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while updating banking account");
            return new ObjectResult(new { message = "An error occurred while updating banking account" })
            {
                StatusCode = 500
            };
        }
    }

    [Function("DeleteBankingAccount")]
    public async Task<IActionResult> DeleteBankingAccount([HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "banking-accounts/{accountId}")] HttpRequest req, string accountId)
    {
        _logger.LogInformation("Processing delete banking account request for ID: {AccountId}", accountId);

        try
        {
            var userId = GetCurrentUserId(req);
            
            if (!Guid.TryParse(accountId, out var accountGuid))
            {
                return new BadRequestObjectResult(new { message = "Invalid account ID format" });
            }

            await _bankingAccountService.DeleteBankingAccountAsync(accountGuid, userId);
            return new NoContentResult();
        }
        catch (UnauthorizedAccessException ex)
        {
            return new UnauthorizedObjectResult(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return new NotFoundObjectResult(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while deleting banking account");
            return new ObjectResult(new { message = "An error occurred while deleting banking account" })
            {
                StatusCode = 500
            };
        }
    }

    [Function("ConnectBankingAccount")]
    public async Task<IActionResult> ConnectBankingAccount([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "banking-accounts/connect")] HttpRequest req)
    {
        _logger.LogInformation("Processing connect banking account request.");

        try
        {
            var userId = GetCurrentUserId(req);
            
            var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            var connectDto = JsonSerializer.Deserialize<ConnectBankingAccountDto>(requestBody, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (connectDto == null)
            {
                return new BadRequestObjectResult(new { message = "Invalid request body" });
            }

            var account = await _bankingAccountService.ConnectBankingAccountAsync(connectDto, userId);
            
            // Return 201 Created
            var result = new ObjectResult(account)
            {
                StatusCode = 201
            };
            
            return result;
        }
        catch (UnauthorizedAccessException ex)
        {
            return new UnauthorizedObjectResult(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while connecting banking account");
            return new ObjectResult(new { message = "An error occurred while connecting banking account" })
            {
                StatusCode = 500
            };
        }
    }

    private static Guid GetCurrentUserId(HttpRequest req)
    {
        var user = req.HttpContext.User;
        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            throw new UnauthorizedAccessException("Invalid user ID");
        }
        
        return userId;
    }
}