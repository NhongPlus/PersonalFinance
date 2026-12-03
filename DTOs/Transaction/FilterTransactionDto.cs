using PersonalFinanceAPI.DTOs.Common;
using PersonalFinanceAPI.Enums;

namespace PersonalFinanceAPI.DTOs.Transaction;

// Kế thừa PagingQueryDto để có page, pageSize, sortBy, sortDesc
public class FilterTransactionDto : PagingQueryDto
{
    public string? Title { get; set; }

    public TransactionType? Type { get; set; }

    public int? CategoryId { get; set; }

    public int? WalletId { get; set; }

    // Ngày bắt đầu và kết thúc (bao gồm cả hai ngày), tính theo UTC
    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public decimal? MinAmount { get; set; }

    public decimal? MaxAmount { get; set; }
}
