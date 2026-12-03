using PersonalFinanceAPI.Enums;

namespace PersonalFinanceAPI.Models;

public class RecurringTransaction
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int WalletId { get; set; }
    public int CategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }
    public string? Note { get; set; }
    public RecurringFrequency Frequency { get; set; }
    public DateTime NextOccurrence { get; set; }
    public bool IsActive { get; set; } = true;
    public User User { get; set; } = null!;
    public Wallet Wallet { get; set; } = null!;
    public Category Category { get; set; } = null!;
}
