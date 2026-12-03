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
}
    public DbSet<User> Users { get; set; }
    public DbSet<Wallet> Wallets { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Budget> Budgets { get; set; }
    public DbSet<Transfer> Transfers { get; set; }
}