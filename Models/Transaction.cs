
namespace PersonalFinanceAPI.Models;
using PersonalFinanceAPI.Enums;
public class Transaction
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }
    public string? Note { get; set; }
    public DateTime CreateAt { get; set; }
    // User relationship
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    // Wallet relationship
    public int WalletId { get; set; }
    public Wallet Wallet { get; set; } = null!;
    // Category relationship
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}
