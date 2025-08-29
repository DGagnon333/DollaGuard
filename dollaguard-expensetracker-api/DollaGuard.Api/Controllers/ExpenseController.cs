using DollaGuard.Infrastructure.Services;
using DollaGuard.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ExpenseDto>>> GetUserExpenses([FromQuery] ExpenseFilterDto filter)
    {
        var userId = GetCurrentUserId();
        var expenses = await _expenseService.GetUserExpensesAsync(userId, filter);
        return Ok(expenses);
    }

    [HttpGet("{expenseId}")]
    public async Task<ActionResult<ExpenseDto>> GetExpense(Guid expenseId)
    {
        var userId = GetCurrentUserId();
        var expense = await _expenseService.GetExpenseAsync(expenseId, userId);
        
        if (expense == null)
            return NotFound(new { message = "Expense not found" });
        
        return Ok(expense);
    }

    [HttpPost]
    public async Task<ActionResult<ExpenseDto>> CreateExpense([FromBody] CreateExpenseDto createDto)
    {
        var userId = GetCurrentUserId();
        var expense = await _expenseService.CreateExpenseAsync(createDto, userId);
        return CreatedAtAction(nameof(GetExpense), new { expenseId = expense.Id }, expense);
    }

    [HttpPut("{expenseId}")]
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

    [HttpDelete("{expenseId}")]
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

    [HttpGet("categories")]
    public async Task<ActionResult<IEnumerable<string>>> GetExpenseCategories()
    {
        var userId = GetCurrentUserId();
        var categories = await _expenseService.GetExpenseCategoriesAsync(userId);
        return Ok(categories);
    }

    [HttpGet("merchants")]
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
