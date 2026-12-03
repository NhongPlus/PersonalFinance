using Microsoft.EntityFrameworkCore;
using PersonalFinanceAPI.Models;

namespace PersonalFinanceAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    
    }
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    // Ví nguồn: Wallet -> Transfer
    modelBuilder.Entity<Transfer>()
        .HasOne(t => t.FromWallet)
        .WithMany(w => w.SentTransfers)
        .HasForeignKey(t => t.FromWalletId)
        .OnDelete(DeleteBehavior.Restrict);

    // Ví đích: Wallet -> Transfer
    modelBuilder.Entity<Transfer>()
        .HasOne(t => t.ToWallet)
        .WithMany(w => w.ReceivedTransfers)
        .HasForeignKey(t => t.ToWalletId)
        .OnDelete(DeleteBehavior.Restrict);

    // Mỗi user chỉ có một ngân sách cho một danh mục trong một tháng
    modelBuilder.Entity<Budget>()
        .HasIndex(b => new { b.UserId, b.CategoryId, b.Month, b.Year })
        .IsUnique();

    modelBuilder.Entity<RecurringTransaction>()
        .HasOne(r => r.User)
        .WithMany()
        .HasForeignKey(r => r.UserId)
        .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<RecurringTransaction>()
        .HasOne(r => r.Wallet)
        .WithMany()
        .HasForeignKey(r => r.WalletId)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<RecurringTransaction>()
        .HasOne(r => r.Category)
        .WithMany()
        .HasForeignKey(r => r.CategoryId)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<SavingsGoal>()
        .HasOne(g => g.User)
        .WithMany()
        .HasForeignKey(g => g.UserId)
        .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<Notification>()
        .HasOne(n => n.User)
        .WithMany()
        .HasForeignKey(n => n.UserId)
        .OnDelete(DeleteBehavior.Cascade);
}
    public DbSet<User> Users { get; set; }
    public DbSet<Wallet> Wallets { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Budget> Budgets { get; set; }
    public DbSet<Transfer> Transfers { get; set; }
    public DbSet<RecurringTransaction> RecurringTransactions { get; set; }
    public DbSet<SavingsGoal> SavingsGoals { get; set; }
    public DbSet<Notification> Notifications { get; set; }
}