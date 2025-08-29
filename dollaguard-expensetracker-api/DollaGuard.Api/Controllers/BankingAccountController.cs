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
public class BankingAccountController : ControllerBase
{
    private readonly IBankingAccountService _bankingAccountService;

    public BankingAccountController(IBankingAccountService bankingAccountService)
    {
        _bankingAccountService = bankingAccountService;
    }

    /// <summary>
    /// Get all banking accounts for the authenticated user
    /// </summary>
    /// <returns>List of user's banking accounts</returns>
    [HttpGet]
    [SwaggerOperation(
        Summary = "Get user banking accounts",
        Description = "Retrieves all active banking accounts for the authenticated user",
        OperationId = "GetUserBankingAccounts",
        Tags = new[] { "Banking Accounts" }
    )]
    [SwaggerResponse(200, "Banking accounts retrieved successfully", typeof(IEnumerable<BankingAccountDto>))]
    [SwaggerResponse(401, "Unauthorized - Invalid or missing JWT token")]
    public async Task<ActionResult<IEnumerable<BankingAccountDto>>> GetUserBankingAccounts()
    {
        var userId = GetCurrentUserId();
        var accounts = await _bankingAccountService.GetUserBankingAccountsAsync(userId);
        return Ok(accounts);
    }

    /// <summary>
    /// Get a specific banking account by ID
    /// </summary>
    /// <param name="accountId">The unique identifier of the banking account</param>
    /// <returns>Banking account details</returns>
    [HttpGet("{accountId}")]
    [SwaggerOperation(
        Summary = "Get banking account by ID",
        Description = "Retrieves a specific banking account by its unique identifier",
        OperationId = "GetBankingAccount",
        Tags = new[] { "Banking Accounts" }
    )]
    [SwaggerResponse(200, "Banking account retrieved successfully", typeof(BankingAccountDto))]
    [SwaggerResponse(401, "Unauthorized - Invalid or missing JWT token")]
    [SwaggerResponse(404, "Banking account not found")]
    public async Task<ActionResult<BankingAccountDto>> GetBankingAccount(Guid accountId)
    {
        var userId = GetCurrentUserId();
        var account = await _bankingAccountService.GetBankingAccountAsync(accountId, userId);
        
        if (account == null)
            return NotFound(new { message = "Banking account not found" });
        
        return Ok(account);
    }

    /// <summary>
    /// Create a new banking account
    /// </summary>
    /// <param name="createDto">Banking account creation data</param>
    /// <returns>Created banking account details</returns>
    [HttpPost]
    [SwaggerOperation(
        Summary = "Create banking account",
        Description = "Creates a new banking account for the authenticated user",
        OperationId = "CreateBankingAccount",
        Tags = new[] { "Banking Accounts" }
    )]
    [SwaggerResponse(201, "Banking account created successfully", typeof(BankingAccountDto))]
    [SwaggerResponse(400, "Invalid input data")]
    [SwaggerResponse(401, "Unauthorized - Invalid or missing JWT token")]
    public async Task<ActionResult<BankingAccountDto>> CreateBankingAccount([FromBody] CreateBankingAccountDto createDto)
    {
        var userId = GetCurrentUserId();
        var account = await _bankingAccountService.CreateBankingAccountAsync(createDto, userId);
        return CreatedAtAction(nameof(GetBankingAccount), new { accountId = account.Id }, account);
    }

    /// <summary>
    /// Update an existing banking account
    /// </summary>
    /// <param name="accountId">The unique identifier of the banking account</param>
    /// <param name="updateDto">Updated banking account data</param>
    /// <returns>Updated banking account details</returns>
    [HttpPut("{accountId}")]
    [SwaggerOperation(
        Summary = "Update banking account",
        Description = "Updates an existing banking account with new information",
        OperationId = "UpdateBankingAccount",
        Tags = new[] { "Banking Accounts" }
    )]
    [SwaggerResponse(200, "Banking account updated successfully", typeof(BankingAccountDto))]
    [SwaggerResponse(400, "Invalid input data")]
    [SwaggerResponse(401, "Unauthorized - Invalid or missing JWT token")]
    [SwaggerResponse(404, "Banking account not found")]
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

    /// <summary>
    /// Delete a banking account
    /// </summary>
    /// <param name="accountId">The unique identifier of the banking account</param>
    /// <returns>No content on successful deletion</returns>
    [HttpDelete("{accountId}")]
    [SwaggerOperation(
        Summary = "Delete banking account",
        Description = "Soft deletes a banking account (sets IsActive to false)",
        OperationId = "DeleteBankingAccount",
        Tags = new[] { "Banking Accounts" }
    )]
    [SwaggerResponse(204, "Banking account deleted successfully")]
    [SwaggerResponse(401, "Unauthorized - Invalid or missing JWT token")]
    [SwaggerResponse(404, "Banking account not found")]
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

    /// <summary>
    /// Connect to a third-party banking provider
    /// </summary>
    /// <param name="connectDto">Banking provider connection data</param>
    /// <returns>Connected banking account details</returns>
    [HttpPost("connect")]
    [SwaggerOperation(
        Summary = "Connect banking account",
        Description = "Connects to a third-party banking provider (placeholder for future integration)",
        OperationId = "ConnectBankingAccount",
        Tags = new[] { "Banking Accounts" }
    )]
    [SwaggerResponse(201, "Banking account connected successfully", typeof(BankingAccountDto))]
    [SwaggerResponse(400, "Invalid input data")]
    [SwaggerResponse(401, "Unauthorized - Invalid or missing JWT token")]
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
