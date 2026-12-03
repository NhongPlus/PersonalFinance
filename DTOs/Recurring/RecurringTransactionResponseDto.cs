using PersonalFinanceAPI.Enums;

namespace PersonalFinanceAPI.DTOs.Recurring;

public class RecurringTransactionResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }
    public int CategoryId { get; set; }
    public int WalletId { get; set; }
    public string? Note { get; set; }
    public RecurringFrequency Frequency { get; set; }
    public DateTime NextOccurrence { get; set; }
    public bool IsActive { get; set; }
}
