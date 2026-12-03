using System.Linq.Expressions;
using PersonalFinanceAPI.DTOs.Transfer;
using PersonalFinanceAPI.Models;

namespace PersonalFinanceAPI.Mappings;

// Chuyển Transfer (entity) sang TransferResponseDto. Cách dùng giống TransactionMappings.
public static class TransferMappings
{
    public static readonly Expression<Func<Transfer, TransferResponseDto>> ToResponse =
        t => new TransferResponseDto
        {
            Id = t.Id,
            FromWalletId = t.FromWalletId,
            ToWalletId = t.ToWalletId,
            Amount = t.Amount,
            CreateAt = t.CreateAt
        };

    private static readonly Func<Transfer, TransferResponseDto> CompiledToResponse =
        ToResponse.Compile();

    public static TransferResponseDto ToResponseDto(this Transfer transfer) =>
        CompiledToResponse(transfer);
}
