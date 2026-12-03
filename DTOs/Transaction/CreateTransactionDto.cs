namespace PersonalFinanceAPI.DTOs.Transaction;

using PersonalFinanceAPI.Enums;
using PersonalFinanceAPI.Models;

public class CreateTransactionDto
{
    public string Title { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public TransactionType Type { get; set; }

    public int CategoryId { get; set; }

    public int WalletId { get; set; }

    public string? Note { get; set; }
}
