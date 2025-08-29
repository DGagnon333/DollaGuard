using DollaGuard.Models.DTOs;

namespace DollaGuard.Infrastructure.Services;

public interface IBankingAccountService
{
    Task<IEnumerable<BankingAccountDto>> GetUserBankingAccountsAsync(Guid userId);
    Task<BankingAccountDto?> GetBankingAccountAsync(Guid accountId, Guid userId);
    Task<BankingAccountDto> CreateBankingAccountAsync(CreateBankingAccountDto createDto, Guid userId);
    Task<BankingAccountDto> UpdateBankingAccountAsync(Guid accountId, UpdateBankingAccountDto updateDto, Guid userId);
    Task DeleteBankingAccountAsync(Guid accountId, Guid userId);
    Task<BankingAccountDto> ConnectBankingAccountAsync(ConnectBankingAccountDto connectDto, Guid userId);
}
