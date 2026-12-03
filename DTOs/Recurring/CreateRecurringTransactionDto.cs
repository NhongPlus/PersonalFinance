using System.ComponentModel.DataAnnotations;
using PersonalFinanceAPI.Enums;

namespace PersonalFinanceAPI.DTOs.Recurring;

public class CreateRecurringTransactionDto
{
    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;
    [Range(typeof(decimal), "0.01", "999999999999")]
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }
    [Required]
    public int CategoryId { get; set; }
    [Required]
    public int WalletId { get; set; }
    public string? Note { get; set; }
    public RecurringFrequency Frequency { get; set; }
    public DateTime NextOccurrence { get; set; }
}
