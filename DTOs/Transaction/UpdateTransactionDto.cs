
using PersonalFinanceAPI.Enums;
using PersonalFinanceAPI.Models;
namespace PersonalFinanceAPI.DTOs.Transaction;

public class UpdateTransactionDto
{
    public string Title { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public TransactionType Type { get; set; }

    public int CategoryId { get; set; }

    public int WalletId { get; set; }

    public string? Note { get; set; }
}
