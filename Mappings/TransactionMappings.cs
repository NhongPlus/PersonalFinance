using System.Linq.Expressions;
using PersonalFinanceAPI.DTOs.Transaction;
using PersonalFinanceAPI.Models;

namespace PersonalFinanceAPI.Mappings;

// Chuyển Transaction (entity trong DB) sang TransactionResponseDto.
//
// Có hai cách dùng:
// 1. Trong truy vấn EF: .Select(TransactionMappings.ToResponse)
//    EF dịch expression thành SQL và chỉ SELECT các cột cần thiết.
// 2. Với object đã có trong bộ nhớ: transaction.ToResponseDto()
public static class TransactionMappings
{
    public static readonly Expression<Func<Transaction, TransactionResponseDto>> ToResponse =
        t => new TransactionResponseDto
        {
            Id = t.Id,
            Title = t.Title,
            Amount = t.Amount,
            Type = t.Type,
            CategoryId = t.CategoryId,
            WalletId = t.WalletId,
            Note = t.Note,
            CreateAt = t.CreateAt
        };

    // Biên dịch expression một lần, tái sử dụng cho mọi lần gọi
    private static readonly Func<Transaction, TransactionResponseDto> CompiledToResponse =
        ToResponse.Compile();

    public static TransactionResponseDto ToResponseDto(this Transaction transaction) =>
        CompiledToResponse(transaction);
}
