using DollaGuard.Infrastructure.Services;
using DollaGuard.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Text.Json;

namespace DollaGuard.AzureFunctions;

public class ExpenseFunctions
{
    private readonly ILogger<ExpenseFunctions> _logger;
    private readonly IExpenseService _expenseService;

    public ExpenseFunctions(ILogger<ExpenseFunctions> logger, IExpenseService expenseService)
    {
        _logger = logger;
        _expenseService = expenseService;
    }

    [Function("GetUserExpenses")]
    public async Task<IActionResult> GetUserExpenses([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "expenses")] HttpRequest req)
    {
        _logger.LogInformation("Processing get user expenses request.");

        try
        {
            var userId = GetCurrentUserId(req);
            
            // Parse query parameters for filtering
            var filter = new ExpenseFilterDto();
            
            if (DateTime.TryParse(req.Query["fromDate"], out var fromDate))
                filter.FromDate = fromDate;
            
            if (DateTime.TryParse(req.Query["toDate"], out var toDate))
                filter.ToDate = toDate;
            
            if (!string.IsNullOrEmpty(req.Query["category"]))
                filter.Category = req.Query["category"];
            
            if (!string.IsNullOrEmpty(req.Query["merchant"]))
                filter.Merchant = req.Query["merchant"];

            var expenses = await _expenseService.GetUserExpensesAsync(userId, filter);
            return new OkObjectResult(expenses);
        }
        catch (UnauthorizedAccessException ex)
        {
            return new UnauthorizedObjectResult(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving expenses");
            return new ObjectResult(new { message = "An error occurred while retrieving expenses" })
            {
                StatusCode = 500
            };
        }
    }

    [Function("GetExpense")]
    public async Task<IActionResult> GetExpense([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "expenses/{expenseId}")] HttpRequest req, string expenseId)
    {
        _logger.LogInformation("Processing get expense request for ID: {ExpenseId}", expenseId);

        try
        {
            var userId = GetCurrentUserId(req);
            
            if (!Guid.TryParse(expenseId, out var expenseGuid))
            {
                return new BadRequestObjectResult(new { message = "Invalid expense ID format" });
            }

            var expense = await _expenseService.GetExpenseAsync(expenseGuid, userId);
            
            if (expense == null)
                return new NotFoundObjectResult(new { message = "Expense not found" });
            
            return new OkObjectResult(expense);
        }
        catch (UnauthorizedAccessException ex)
        {
            return new UnauthorizedObjectResult(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving expense");
            return new ObjectResult(new { message = "An error occurred while retrieving expense" })
            {
                StatusCode = 500
            };
        }
    }

    [Function("CreateExpense")]
    public async Task<IActionResult> CreateExpense([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "expenses")] HttpRequest req)
    {
        _logger.LogInformation("Processing create expense request.");

        try
        {
            var userId = GetCurrentUserId(req);
            
            var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            var createDto = JsonSerializer.Deserialize<CreateExpenseDto>(requestBody, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (createDto == null)
            {
                return new BadRequestObjectResult(new { message = "Invalid request body" });
            }

            var expense = await _expenseService.CreateExpenseAsync(createDto, userId);
            
            // Return 201 Created
            var result = new ObjectResult(expense)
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
            _logger.LogError(ex, "An error occurred while creating expense");
            return new ObjectResult(new { message = "An error occurred while creating expense" })
            {
                StatusCode = 500
            };
        }
    }

    [Function("UpdateExpense")]
    public async Task<IActionResult> UpdateExpense([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "expenses/{expenseId}")] HttpRequest req, string expenseId)
    {
        _logger.LogInformation("Processing update expense request for ID: {ExpenseId}", expenseId);

        try
        {
            var userId = GetCurrentUserId(req);
            
            if (!Guid.TryParse(expenseId, out var expenseGuid))
            {
                return new BadRequestObjectResult(new { message = "Invalid expense ID format" });
            }

            var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            var updateDto = JsonSerializer.Deserialize<UpdateExpenseDto>(requestBody, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (updateDto == null)
            {
                return new BadRequestObjectResult(new { message = "Invalid request body" });
            }

            var expense = await _expenseService.UpdateExpenseAsync(expenseGuid, updateDto, userId);
            return new OkObjectResult(expense);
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
            _logger.LogError(ex, "An error occurred while updating expense");
            return new ObjectResult(new { message = "An error occurred while updating expense" })
            {
                StatusCode = 500
            };
        }
    }

    [Function("DeleteExpense")]
    public async Task<IActionResult> DeleteExpense([HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "expenses/{expenseId}")] HttpRequest req, string expenseId)
    {
        _logger.LogInformation("Processing delete expense request for ID: {ExpenseId}", expenseId);

        try
        {
            var userId = GetCurrentUserId(req);
            
            if (!Guid.TryParse(expenseId, out var expenseGuid))
            {
                return new BadRequestObjectResult(new { message = "Invalid expense ID format" });
            }

            await _expenseService.DeleteExpenseAsync(expenseGuid, userId);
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
            _logger.LogError(ex, "An error occurred while deleting expense");
            return new ObjectResult(new { message = "An error occurred while deleting expense" })
            {
                StatusCode = 500
            };
        }
    }

    [Function("GetExpenseCategories")]
    public async Task<IActionResult> GetExpenseCategories([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "expenses/categories")] HttpRequest req)
    {
        _logger.LogInformation("Processing get expense categories request.");

        try
        {
            var userId = GetCurrentUserId(req);
            var categories = await _expenseService.GetExpenseCategoriesAsync(userId);
            return new OkObjectResult(categories);
        }
        catch (UnauthorizedAccessException ex)
        {
            return new UnauthorizedObjectResult(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving categories");
            return new ObjectResult(new { message = "An error occurred while retrieving categories" })
            {
                StatusCode = 500
            };
        }
    }

    [Function("GetExpenseMerchants")]
    public async Task<IActionResult> GetExpenseMerchants([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "expenses/merchants")] HttpRequest req)
    {
        _logger.LogInformation("Processing get expense merchants request.");

        try
        {
            var userId = GetCurrentUserId(req);
            var merchants = await _expenseService.GetExpenseMerchantsAsync(userId);
            return new OkObjectResult(merchants);
        }
        catch (UnauthorizedAccessException ex)
        {
            return new UnauthorizedObjectResult(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving merchants");
            return new ObjectResult(new { message = "An error occurred while retrieving merchants" })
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