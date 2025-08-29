using AutoMapper;
using DollaGuard.Infrastructure.Data;
using DollaGuard.Infrastructure.Mapping;
using DollaGuard.Models.DTOs;
using DollaGuard.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DollaGuard.Infrastructure.Services;

public class BankingAccountService : IBankingAccountService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public BankingAccountService(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<BankingAccountDto>> GetUserBankingAccountsAsync(Guid userId)
    {
        var accounts = await _context.BankingAccounts
            .Where(ba => ba.UserId == userId && ba.IsActive)
            .OrderBy(ba => ba.AccountName)
            .ToListAsync();

        return _mapper.Map<IEnumerable<BankingAccountDto>>(accounts);
    }

    public async Task<BankingAccountDto?> GetBankingAccountAsync(Guid accountId, Guid userId)
    {
        var account = await _context.BankingAccounts
            .FirstOrDefaultAsync(ba => ba.Id == accountId && ba.UserId == userId && ba.IsActive);

        return account != null ? _mapper.Map<BankingAccountDto>(account) : null;
    }

    public async Task<BankingAccountDto> CreateBankingAccountAsync(CreateBankingAccountDto createDto, Guid userId)
    {
        var account = _mapper.Map<BankingAccount>(createDto);
        account.UserId = userId;
        account.CreatedAt = DateTime.UtcNow;
        account.UpdatedAt = DateTime.UtcNow;

        _context.BankingAccounts.Add(account);
        await _context.SaveChangesAsync();

        return _mapper.Map<BankingAccountDto>(account);
    }

    public async Task<BankingAccountDto> UpdateBankingAccountAsync(Guid accountId, UpdateBankingAccountDto updateDto, Guid userId)
    {
        var account = await _context.BankingAccounts
            .FirstOrDefaultAsync(ba => ba.Id == accountId && ba.UserId == userId && ba.IsActive);

        if (account == null)
        {
            throw new InvalidOperationException("Banking account not found");
        }

        _mapper.Map(updateDto, account);
        account.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return _mapper.Map<BankingAccountDto>(account);
    }

    public async Task DeleteBankingAccountAsync(Guid accountId, Guid userId)
    {
        var account = await _context.BankingAccounts
            .FirstOrDefaultAsync(ba => ba.Id == accountId && ba.UserId == userId && ba.IsActive);

        if (account == null)
        {
            throw new InvalidOperationException("Banking account not found");
        }

        account.IsActive = false;
        account.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }

    public async Task<BankingAccountDto> ConnectBankingAccountAsync(ConnectBankingAccountDto connectDto, Guid userId)
    {
        // This would integrate with third-party banking APIs
        // For now, we'll create a basic account connection
        
        var account = new BankingAccount
        {
            UserId = userId,
            AccountName = connectDto.AccountName,
            InstitutionName = GetInstitutionName(connectDto.Provider),
            AccountType = "Checking", // Default, could be determined by provider
            Provider = connectDto.Provider,
            AccountNumber = connectDto.AccountNumber,
            RoutingNumber = connectDto.RoutingNumber,
            CurrentBalance = 0, // Would be fetched from provider
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.BankingAccounts.Add(account);
        await _context.SaveChangesAsync();

        return _mapper.Map<BankingAccountDto>(account);
    }

    private string GetInstitutionName(string provider)
    {
        return provider switch
        {
            "Wealthsimple Trade" => "Wealthsimple",
            "NBC" => "National Bank of Canada",
            _ => provider
        };
    }
}
