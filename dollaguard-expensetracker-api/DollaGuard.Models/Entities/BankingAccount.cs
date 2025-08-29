using System.ComponentModel.DataAnnotations;

namespace DollaGuard.Models.Entities;

public class BankingAccount
{
    public Guid Id { get; set; }
    
    public Guid UserId { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string AccountName { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string InstitutionName { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(50)]
    public string AccountType { get; set; } = string.Empty; // Checking, Savings, Investment, etc.
    
    [Required]
    [MaxLength(50)]
    public string Provider { get; set; } = string.Empty; // Wealthsimple, NBC, etc.
    
    [MaxLength(100)]
    public string? AccountNumber { get; set; }
    
    [MaxLength(100)]
    public string? RoutingNumber { get; set; }
    
    public decimal CurrentBalance { get; set; }
    
    public string? AccessToken { get; set; }
    
    public string? RefreshToken { get; set; }
    
    public DateTime? TokenExpiresAt { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public DateTime CreatedAt { get; set; }
    
    public DateTime UpdatedAt { get; set; }
    
    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();
}
