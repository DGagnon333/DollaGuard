using DollaGuard.Infrastructure.Services;
using DollaGuard.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;

namespace DollaGuard.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ExpenseController : ControllerBase
{
    private readonly IExpenseService _expenseService;

    public ExpenseController(IExpenseService expenseService)
    {
        _expenseService = expenseService;
    }

    /// <summary>
    /// Get user expenses with optional filtering
    /// </summary>
    /// <param name="filter">Optional filters for expenses</param>
    /// <returns>List of filtered expenses</returns>
    [HttpGet]
    [SwaggerOperation(
        Summary = "Get user expenses",
        Description = "Retrieves expenses for the authenticated user with optional filtering and pagination",
        OperationId = "GetUserExpenses",
        Tags = new[] { "Expenses" }
    )]
    [SwaggerResponse(200, "Expenses retrieved successfully", typeof(IEnumerable<ExpenseDto>))]
    [SwaggerResponse(401, "Unauthorized - Invalid or missing JWT token")]
    public async Task<ActionResult<IEnumerable<ExpenseDto>>> GetUserExpenses([FromQuery] ExpenseFilterDto filter)
    {
        var userId = GetCurrentUserId();
        var expenses = await _expenseService.GetUserExpensesAsync(userId, filter);
        return Ok(expenses);
    }

    /// <summary>
    /// Get a specific expense by ID
    /// </summary>
    /// <param name="expenseId">The unique identifier of the expense</param>
    /// <returns>Expense details</returns>
    [HttpGet("{expenseId}")]
    [SwaggerOperation(
        Summary = "Get expense by ID",
        Description = "Retrieves a specific expense by its unique identifier",
        OperationId = "GetExpense",
        Tags = new[] { "Expenses" }
    )]
    [SwaggerResponse(200, "Expense retrieved successfully", typeof(ExpenseDto))]
    [SwaggerResponse(401, "Unauthorized - Invalid or missing JWT token")]
    [SwaggerResponse(404, "Expense not found")]
    public async Task<ActionResult<ExpenseDto>> GetExpense(Guid expenseId)
    {
        var userId = GetCurrentUserId();
        var expense = await _expenseService.GetExpenseAsync(expenseId, userId);
        
        if (expense == null)
            return NotFound(new { message = "Expense not found" });
        
        return Ok(expense);
    }

    /// <summary>
    /// Create a new expense
    /// </summary>
    /// <param name="createDto">Expense creation data</param>
    /// <returns>Created expense details</returns>
    [HttpPost]
    [SwaggerOperation(
        Summary = "Create expense",
        Description = "Creates a new expense for the authenticated user",
        OperationId = "CreateExpense",
        Tags = new[] { "Expenses" }
    )]
    [SwaggerResponse(201, "Expense created successfully", typeof(ExpenseDto))]
    [SwaggerResponse(400, "Invalid input data")]
    [SwaggerResponse(401, "Unauthorized - Invalid or missing JWT token")]
    public async Task<ActionResult<ExpenseDto>> CreateExpense([FromBody] CreateExpenseDto createDto)
    {
        var userId = GetCurrentUserId();
        var expense = await _expenseService.CreateExpenseAsync(createDto, userId);
        return CreatedAtAction(nameof(GetExpense), new { expenseId = expense.Id }, expense);
    }

    /// <summary>
    /// Update an existing expense
    /// </summary>
    /// <param name="expenseId">The unique identifier of the expense</param>
    /// <param name="updateDto">Updated expense data</param>
    /// <returns>Updated expense details</returns>
    [HttpPut("{expenseId}")]
    [SwaggerOperation(
        Summary = "Update expense",
        Description = "Updates an existing expense with new information",
        OperationId = "UpdateExpense",
        Tags = new[] { "Expenses" }
    )]
    [SwaggerResponse(200, "Expense updated successfully", typeof(ExpenseDto))]
    [SwaggerResponse(400, "Invalid input data")]
    [SwaggerResponse(401, "Unauthorized - Invalid or missing JWT token")]
    [SwaggerResponse(404, "Expense not found")]
    public async Task<ActionResult<ExpenseDto>> UpdateExpense(Guid expenseId, [FromBody] UpdateExpenseDto updateDto)
    {
        var userId = GetCurrentUserId();
        
        try
        {
            var expense = await _expenseService.UpdateExpenseAsync(expenseId, updateDto, userId);
            return Ok(expense);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Delete an expense
    /// </summary>
    /// <param name="expenseId">The unique identifier of the expense</param>
    /// <returns>No content on successful deletion</returns>
    [HttpDelete("{expenseId}")]
    [SwaggerOperation(
        Summary = "Delete expense",
        Description = "Permanently deletes an expense",
        OperationId = "DeleteExpense",
        Tags = new[] { "Expenses" }
    )]
    [SwaggerResponse(204, "Expense deleted successfully")]
    [SwaggerResponse(401, "Unauthorized - Invalid or missing JWT token")]
    [SwaggerResponse(404, "Expense not found")]
    public async Task<ActionResult> DeleteExpense(Guid expenseId)
    {
        var userId = GetCurrentUserId();
        
        try
        {
            await _expenseService.DeleteExpenseAsync(expenseId, userId);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Get all expense categories for the user
    /// </summary>
    /// <returns>List of unique expense categories</returns>
    [HttpGet("categories")]
    [SwaggerOperation(
        Summary = "Get expense categories",
        Description = "Retrieves all unique expense categories for the authenticated user",
        OperationId = "GetExpenseCategories",
        Tags = new[] { "Expenses" }
    )]
    [SwaggerResponse(200, "Categories retrieved successfully", typeof(IEnumerable<string>))]
    [SwaggerResponse(401, "Unauthorized - Invalid or missing JWT token")]
    public async Task<ActionResult<IEnumerable<string>>> GetExpenseCategories()
    {
        var userId = GetCurrentUserId();
        var categories = await _expenseService.GetExpenseCategoriesAsync(userId);
        return Ok(categories);
    }

    /// <summary>
    /// Get all merchant names for the user
    /// </summary>
    /// <returns>List of unique merchant names</returns>
    [HttpGet("merchants")]
    [SwaggerOperation(
        Summary = "Get expense merchants",
        Description = "Retrieves all unique merchant names for the authenticated user",
        OperationId = "GetExpenseMerchants",
        Tags = new[] { "Expenses" }
    )]
    [SwaggerResponse(200, "Merchants retrieved successfully", typeof(IEnumerable<string>))]
    [SwaggerResponse(401, "Unauthorized - Invalid or missing JWT token")]
    public async Task<ActionResult<IEnumerable<string>>> GetExpenseMerchants()
    {
        var userId = GetCurrentUserId();
        var merchants = await _expenseService.GetExpenseMerchantsAsync(userId);
        return Ok(merchants);
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            throw new UnauthorizedAccessException("Invalid user ID");
        }
        return userId;
    }
}
