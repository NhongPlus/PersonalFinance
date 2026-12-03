using PersonalFinanceAPI.DTOs.Transfer;

namespace PersonalFinanceAPI.Interfaces;

public interface ITransferService
{
    Task<List<TransferResponseDto>> GetTransfers(int userId);

    Task<TransferResponseDto?> GetTransferById(int id, int userId);

    Task<TransferResponseDto> CreateTransfer(CreateTransferDto dto, int userId);

    // Hoàn tác một lần chuyển tiền: trả tiền về ví nguồn và trừ khỏi ví đích
    Task<bool> DeleteTransfer(int id, int userId);
}
