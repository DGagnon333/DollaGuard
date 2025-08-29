using DollaGuard.Models.DTOs;

namespace DollaGuard.Infrastructure.Services;

public interface IExpenseService
{
    Task<IEnumerable<ExpenseDto>> GetUserExpensesAsync(Guid userId, ExpenseFilterDto filter);
    Task<ExpenseDto?> GetExpenseAsync(Guid expenseId, Guid userId);
    Task<ExpenseDto> CreateExpenseAsync(CreateExpenseDto createDto, Guid userId);
    Task<ExpenseDto> UpdateExpenseAsync(Guid expenseId, UpdateExpenseDto updateDto, Guid userId);
    Task DeleteExpenseAsync(Guid expenseId, Guid userId);
    Task<IEnumerable<string>> GetExpenseCategoriesAsync(Guid userId);
    Task<IEnumerable<string>> GetExpenseMerchantsAsync(Guid userId);
}
