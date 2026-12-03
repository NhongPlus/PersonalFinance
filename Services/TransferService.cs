using Microsoft.EntityFrameworkCore;
using PersonalFinanceAPI.Data;
using PersonalFinanceAPI.DTOs.Transfer;
using PersonalFinanceAPI.Interfaces;
using PersonalFinanceAPI.Mappings;
using PersonalFinanceAPI.Models;

namespace PersonalFinanceAPI.Services;

public class TransferService : ITransferService
{
    private readonly AppDbContext _appDbContext;

    public TransferService(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    // Vì Transfer không có UserId, quyền sở hữu được xác định qua ví nguồn.
    // Chỉ cho chuyển giữa các ví cùng một user nên hai ví luôn cùng chủ.
    public async Task<List<TransferResponseDto>> GetTransfers(int userId)
    {
        return await _appDbContext.Transfers
            .Where(t => t.FromWallet.UserId == userId)
            .OrderByDescending(t => t.CreateAt)
            .Select(TransferMappings.ToResponse)
            .ToListAsync();
    }

    public async Task<TransferResponseDto?> GetTransferById(int id, int userId)
    {
        var transfer = await _appDbContext.Transfers
            .FirstOrDefaultAsync(t => t.Id == id && t.FromWallet.UserId == userId);

        return transfer?.ToResponseDto();
    }

    public async Task<TransferResponseDto> CreateTransfer(CreateTransferDto dto, int userId)
    {
        if (dto.Amount <= 0)
            throw new InvalidOperationException("Số tiền chuyển phải lớn hơn 0.");

        if (dto.FromWalletId == dto.ToWalletId)
            throw new InvalidOperationException("Không thể chuyển tiền sang cùng một ví.");

        var fromWallet = await GetOwnedWalletAsync(dto.FromWalletId, userId);
        var toWallet = await GetOwnedWalletAsync(dto.ToWalletId, userId);

        if (fromWallet.Balance < dto.Amount)
            throw new InvalidOperationException("Số dư ví nguồn không đủ.");

        fromWallet.Balance -= dto.Amount;
        toWallet.Balance += dto.Amount;

        var transfer = new Transfer
        {
            FromWalletId = fromWallet.Id,
            ToWalletId = toWallet.Id,
            Amount = dto.Amount,
            CreateAt = DateTime.UtcNow
        };

        // Một SaveChanges: EF Core bọc cả hai số dư và bản ghi chuyển tiền trong cùng một DB transaction
        _appDbContext.Transfers.Add(transfer);
        await _appDbContext.SaveChangesAsync();

        return transfer.ToResponseDto();
    }

    public async Task<bool> DeleteTransfer(int id, int userId)
    {
        var transfer = await _appDbContext.Transfers
            .FirstOrDefaultAsync(t => t.Id == id && t.FromWallet.UserId == userId);

        if (transfer is null)
            return false;

        var fromWallet = await _appDbContext.Wallets.FirstAsync(w => w.Id == transfer.FromWalletId);
        var toWallet = await _appDbContext.Wallets.FirstAsync(w => w.Id == transfer.ToWalletId);

        if (toWallet.Balance < transfer.Amount)
            throw new InvalidOperationException(
                "Không thể hoàn tác: ví nhận không còn đủ số dư.");

        toWallet.Balance -= transfer.Amount;
        fromWallet.Balance += transfer.Amount;

        _appDbContext.Transfers.Remove(transfer);
        await _appDbContext.SaveChangesAsync();

        return true;
    }

    // ==========================================
    // Helpers
    // ==========================================

    private async Task<Wallet> GetOwnedWalletAsync(int walletId, int userId)
    {
        var wallet = await _appDbContext.Wallets
            .FirstOrDefaultAsync(w => w.Id == walletId && w.UserId == userId);

        return wallet ?? throw new InvalidOperationException(
            "Ví không tồn tại hoặc không thuộc về bạn.");
    }

}
