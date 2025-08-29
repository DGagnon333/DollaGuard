using DollaGuard.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DollaGuard.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<BankingAccount> BankingAccounts { get; set; }
    public DbSet<Expense> Expenses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PasswordHash).IsRequired();
        });

        // BankingAccount configuration
        modelBuilder.Entity<BankingAccount>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.User)
                .WithMany(u => u.BankingAccounts)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.Property(e => e.AccountName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.InstitutionName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.AccountType).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Provider).IsRequired().HasMaxLength(50);
            entity.Property(e => e.CurrentBalance).HasPrecision(18, 2);
        });

                        // Expense configuration
                modelBuilder.Entity<Expense>(entity =>
                {
                    entity.HasKey(e => e.Id);
                    entity.HasOne(e => e.User)
                        .WithMany(u => u.Expenses)
                        .HasForeignKey(e => e.UserId)
                        .OnDelete(DeleteBehavior.NoAction);
                    
                    entity.HasOne(e => e.BankingAccount)
                        .WithMany(b => b.Expenses)
                        .HasForeignKey(e => e.BankingAccountId)
                        .OnDelete(DeleteBehavior.SetNull);
                    
                    entity.Property(e => e.Description).IsRequired().HasMaxLength(200);
                    entity.Property(e => e.Amount).HasPrecision(18, 2);
                    entity.Property(e => e.Currency).IsRequired().HasMaxLength(3);
                    entity.Property(e => e.TransactionDate).IsRequired();
                    entity.Property(e => e.Category).HasMaxLength(100);
                    entity.Property(e => e.Merchant).HasMaxLength(100);
                    entity.Property(e => e.TransactionType).IsRequired().HasMaxLength(50);
                    entity.Property(e => e.Notes).HasMaxLength(500);
                    entity.Property(e => e.RecurrencePattern).HasMaxLength(50);
                });

        // Seed data for testing
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Add some sample categories
        var sampleCategories = new[] { "Food & Dining", "Transportation", "Shopping", "Entertainment", "Utilities", "Healthcare", "Education", "Travel" };
        
        // Add some sample providers
        var sampleProviders = new[] { "Wealthsimple Trade", "NBC", "RBC", "TD Bank", "Scotiabank" };
    }
}
