using System.ComponentModel.DataAnnotations;

namespace DollaGuard.Models.Entities;

public class User
{
    public Guid Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;
    
    [Required]
    public string PasswordHash { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; }
    
    public DateTime UpdatedAt { get; set; }
    
    // Navigation properties
    public virtual ICollection<BankingAccount> BankingAccounts { get; set; } = new List<BankingAccount>();
    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();
}
