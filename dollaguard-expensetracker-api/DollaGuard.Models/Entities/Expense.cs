using System.ComponentModel.DataAnnotations;

namespace DollaGuard.Models.Entities;

public class Expense
{
    public Guid Id { get; set; }
    
    public Guid UserId { get; set; }
    
    public Guid? BankingAccountId { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string Description { get; set; } = string.Empty;
    
    [Required]
    public decimal Amount { get; set; }
    
    [Required]
    [MaxLength(3)]
    public string Currency { get; set; } = "CAD";
    
    [Required]
    public DateTime TransactionDate { get; set; }
    
    [MaxLength(100)]
    public string? Category { get; set; }
    
    [MaxLength(100)]
    public string? Merchant { get; set; }
    
    [MaxLength(50)]
    public string TransactionType { get; set; } = "Debit"; // Debit, Credit, Transfer
    
    [MaxLength(500)]
    public string? Notes { get; set; }
    
    public bool IsRecurring { get; set; } = false;
    
    [MaxLength(50)]
    public string? RecurrencePattern { get; set; } // Monthly, Weekly, etc.
    
    public DateTime CreatedAt { get; set; }
    
    public DateTime UpdatedAt { get; set; }
    
    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual BankingAccount? BankingAccount { get; set; }
}
