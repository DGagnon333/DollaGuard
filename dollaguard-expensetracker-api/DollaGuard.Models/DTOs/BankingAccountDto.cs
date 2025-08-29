namespace DollaGuard.Models.DTOs;

public class BankingAccountDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string AccountName { get; set; } = string.Empty;
    public string InstitutionName { get; set; } = string.Empty;
    public string AccountType { get; set; } = string.Empty;
    public string Provider { get; set; } = string.Empty;
    public string? AccountNumber { get; set; }
    public string? RoutingNumber { get; set; }
    public decimal CurrentBalance { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CreateBankingAccountDto
{
    public string AccountName { get; set; } = string.Empty;
    public string InstitutionName { get; set; } = string.Empty;
    public string AccountType { get; set; } = string.Empty;
    public string Provider { get; set; } = string.Empty;
    public string? AccountNumber { get; set; }
    public string? RoutingNumber { get; set; }
    public decimal CurrentBalance { get; set; }
}

public class UpdateBankingAccountDto
{
    public string AccountName { get; set; } = string.Empty;
    public string InstitutionName { get; set; } = string.Empty;
    public string AccountType { get; set; } = string.Empty;
    public decimal CurrentBalance { get; set; }
    public bool IsActive { get; set; }
}

public class ConnectBankingAccountDto
{
    public string Provider { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string? AccountNumber { get; set; }
    public string? RoutingNumber { get; set; }
}
