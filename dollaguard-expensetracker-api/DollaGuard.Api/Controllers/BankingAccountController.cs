using DollaGuard.Infrastructure.Services;
using DollaGuard.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DollaGuard.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BankingAccountController : ControllerBase
{
    private readonly IBankingAccountService _bankingAccountService;

    public BankingAccountController(IBankingAccountService bankingAccountService)
    {
        _bankingAccountService = bankingAccountService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BankingAccountDto>>> GetUserBankingAccounts()
    {
        var userId = GetCurrentUserId();
        var accounts = await _bankingAccountService.GetUserBankingAccountsAsync(userId);
        return Ok(accounts);
    }

    [HttpGet("{accountId}")]
    public async Task<ActionResult<BankingAccountDto>> GetBankingAccount(Guid accountId)
    {
        var userId = GetCurrentUserId();
        var account = await _bankingAccountService.GetBankingAccountAsync(accountId, userId);
        
        if (account == null)
            return NotFound(new { message = "Banking account not found" });
        
        return Ok(account);
    }

    [HttpPost]
    public async Task<ActionResult<BankingAccountDto>> CreateBankingAccount([FromBody] CreateBankingAccountDto createDto)
    {
        var userId = GetCurrentUserId();
        var account = await _bankingAccountService.CreateBankingAccountAsync(createDto, userId);
        return CreatedAtAction(nameof(GetBankingAccount), new { accountId = account.Id }, account);
    }

    [HttpPut("{accountId}")]
    public async Task<ActionResult<BankingAccountDto>> UpdateBankingAccount(Guid accountId, [FromBody] UpdateBankingAccountDto updateDto)
    {
        var userId = GetCurrentUserId();
        
        try
        {
            var account = await _bankingAccountService.UpdateBankingAccountAsync(accountId, updateDto, userId);
            return Ok(account);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{accountId}")]
    public async Task<ActionResult> DeleteBankingAccount(Guid accountId)
    {
        var userId = GetCurrentUserId();
        
        try
        {
            await _bankingAccountService.DeleteBankingAccountAsync(accountId, userId);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost("connect")]
    public async Task<ActionResult<BankingAccountDto>> ConnectBankingAccount([FromBody] ConnectBankingAccountDto connectDto)
    {
        var userId = GetCurrentUserId();
        var account = await _bankingAccountService.ConnectBankingAccountAsync(connectDto, userId);
        return CreatedAtAction(nameof(GetBankingAccount), new { accountId = account.Id }, account);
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
