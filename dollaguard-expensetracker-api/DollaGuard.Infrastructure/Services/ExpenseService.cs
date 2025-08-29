using AutoMapper;
using DollaGuard.Infrastructure.Data;
using DollaGuard.Infrastructure.Mapping;
using DollaGuard.Models.DTOs;
using DollaGuard.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DollaGuard.Infrastructure.Services;

public class ExpenseService : IExpenseService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public ExpenseService(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ExpenseDto>> GetUserExpensesAsync(Guid userId, ExpenseFilterDto filter)
    {
        var query = _context.Expenses
            .Include(e => e.BankingAccount)
            .Where(e => e.UserId == userId);

        // Apply filters
        if (filter.FromDate.HasValue)
            query = query.Where(e => e.TransactionDate >= filter.FromDate.Value);

        if (filter.ToDate.HasValue)
            query = query.Where(e => e.TransactionDate <= filter.ToDate.Value);

        if (filter.MinAmount.HasValue)
            query = query.Where(e => e.Amount >= filter.MinAmount.Value);

        if (filter.MaxAmount.HasValue)
            query = query.Where(e => e.Amount <= filter.MaxAmount.Value);

        if (!string.IsNullOrEmpty(filter.Category))
            query = query.Where(e => e.Category == filter.Category);

        if (!string.IsNullOrEmpty(filter.Merchant))
            query = query.Where(e => e.Merchant == filter.Merchant);

        if (filter.BankingAccountId.HasValue)
            query = query.Where(e => e.BankingAccountId == filter.BankingAccountId.Value);

        if (!string.IsNullOrEmpty(filter.TransactionType))
            query = query.Where(e => e.TransactionType == filter.TransactionType);

        // Order by transaction date (newest first)
        query = query.OrderByDescending(e => e.TransactionDate);

        // Apply pagination
        var expenses = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return _mapper.Map<IEnumerable<ExpenseDto>>(expenses);
    }

    public async Task<ExpenseDto?> GetExpenseAsync(Guid expenseId, Guid userId)
    {
        var expense = await _context.Expenses
            .Include(e => e.BankingAccount)
            .FirstOrDefaultAsync(e => e.Id == expenseId && e.UserId == userId);

        return expense != null ? _mapper.Map<ExpenseDto>(expense) : null;
    }

    public async Task<ExpenseDto> CreateExpenseAsync(CreateExpenseDto createDto, Guid userId)
    {
        var expense = _mapper.Map<Expense>(createDto);
        expense.UserId = userId;
        expense.CreatedAt = DateTime.UtcNow;
        expense.UpdatedAt = DateTime.UtcNow;

        _context.Expenses.Add(expense);
        await _context.SaveChangesAsync();

        // Reload with navigation properties
        await _context.Entry(expense).Reference(e => e.BankingAccount).LoadAsync();

        return _mapper.Map<ExpenseDto>(expense);
    }

    public async Task<ExpenseDto> UpdateExpenseAsync(Guid expenseId, UpdateExpenseDto updateDto, Guid userId)
    {
        var expense = await _context.Expenses
            .FirstOrDefaultAsync(e => e.Id == expenseId && e.UserId == userId);

        if (expense == null)
        {
            throw new InvalidOperationException("Expense not found");
        }

        _mapper.Map(updateDto, expense);
        expense.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        // Reload with navigation properties
        await _context.Entry(expense).Reference(e => e.BankingAccount).LoadAsync();

        return _mapper.Map<ExpenseDto>(expense);
    }

    public async Task DeleteExpenseAsync(Guid expenseId, Guid userId)
    {
        var expense = await _context.Expenses
            .FirstOrDefaultAsync(e => e.Id == expenseId && e.UserId == userId);

        if (expense == null)
        {
            throw new InvalidOperationException("Expense not found");
        }

        _context.Expenses.Remove(expense);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<string>> GetExpenseCategoriesAsync(Guid userId)
    {
        return await _context.Expenses
            .Where(e => e.UserId == userId && !string.IsNullOrEmpty(e.Category))
            .Select(e => e.Category!)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();
    }

    public async Task<IEnumerable<string>> GetExpenseMerchantsAsync(Guid userId)
    {
        return await _context.Expenses
            .Where(e => e.UserId == userId && !string.IsNullOrEmpty(e.Merchant))
            .Select(e => e.Merchant!)
            .Distinct()
            .OrderBy(m => m)
            .ToListAsync();
    }
}
