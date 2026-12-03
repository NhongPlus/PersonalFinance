namespace PersonalFinanceAPI.DTOs.Transaction;

using PersonalFinanceAPI.Enums;
using PersonalFinanceAPI.Models;

public class TransactionResponseDto
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public TransactionType Type { get; set; }

    public int CategoryId { get; set; }

    public int WalletId { get; set; }

    public string? Note { get; set; }

    public DateTime CreateAt { get; set; }
}
