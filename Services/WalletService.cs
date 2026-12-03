
using Microsoft.EntityFrameworkCore;
using PersonalFinanceAPI.Data;
using PersonalFinanceAPI.DTOs;
using PersonalFinanceAPI.Interfaces;
using PersonalFinanceAPI.Models;

namespace PersonalFinanceAPI.Services;

public class WalletService : IWalletService
{
    private readonly AppDbContext _appDbContext;

    public WalletService(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    // GET: Lấy tất cả Wallet của User hiện tại
    public async Task<List<ResponseWalletDto>> GetAllWallet(int userId)
    {
        var wallets = await _appDbContext.Wallets
            .Where(w => w.UserId == userId)
            .Select(w => new ResponseWalletDto
            {
                Id = w.Id,
                Name = w.Name,
                Balance = w.Balance
            })
            .ToListAsync();

        return wallets;
    }

    // GET: Lấy Wallet theo ID
    public async Task<ResponseWalletDto?> GetWalletAsync(int idWallet, int userId)
    {
        var wallet = await _appDbContext.Wallets
            .FirstOrDefaultAsync(w =>
                w.Id == idWallet &&
                w.UserId == userId);

        if (wallet == null)
        {
            return null;
        }

        return new ResponseWalletDto
        {
            Id = wallet.Id,
            Name = wallet.Name,
            Balance = wallet.Balance
        };
    }

    // POST: Tạo Wallet
    public async Task<ResponseWalletDto> CreateWalletAsync(
        CreateWalletDto wallet,
        int userId)
    {
        var findWallet = await _appDbContext.Wallets
            .AnyAsync(w =>
                w.Name == wallet.Name &&
                w.UserId == userId);

        if (findWallet)
        {
            throw new InvalidOperationException("Wallet already exists");
        }

        var newWallet = new Wallet
        {
            Name = wallet.Name,
            Balance = Convert.ToDecimal(wallet.Balance),
            UserId = userId
        };

        _appDbContext.Wallets.Add(newWallet);

        await _appDbContext.SaveChangesAsync();

        return new ResponseWalletDto
        {
            Id = newWallet.Id,
            Name = newWallet.Name,
            Balance = newWallet.Balance
        };
    }

    // PUT: Cập nhật Wallet
    public async Task<ResponseWalletDto?> UpdateWallet(
        int idWallet,
        UpdateWalletDto wallet,
        int userId)
    {
        var existingWallet = await _appDbContext.Wallets
            .FirstOrDefaultAsync(w =>
                w.Id == idWallet &&
                w.UserId == userId);

        if (existingWallet == null)
        {
            return null;
        }

        var duplicateName = await _appDbContext.Wallets
            .AnyAsync(w =>
                w.Name == wallet.Name &&
                w.UserId == userId &&
                w.Id != idWallet);

        if (duplicateName)
        {
            throw new InvalidOperationException("Wallet already exists");
        }

        existingWallet.Name = wallet.Name;
        existingWallet.Balance = wallet.Balance;

        await _appDbContext.SaveChangesAsync();

        return new ResponseWalletDto
        {
            Id = existingWallet.Id,
            Name = existingWallet.Name,
            Balance = existingWallet.Balance
        };
    }

    // DELETE: Xóa Wallet
    public async Task<bool> DeleteWallet(int idWallet, int userId)
    {
        var wallet = await _appDbContext.Wallets
            .FirstOrDefaultAsync(w =>
                w.Id == idWallet &&
                w.UserId == userId);

        if (wallet == null)
        {
            return false;
        }

        // Transfer có khóa ngoại RESTRICT, xóa ví đã có chuyển tiền sẽ lỗi ở DB
        var hasTransfers = await _appDbContext.Transfers
            .AnyAsync(t => t.FromWalletId == idWallet || t.ToWalletId == idWallet);

        if (hasTransfers)
        {
            throw new InvalidOperationException(
                "Không thể xóa ví đã có giao dịch chuyển tiền.");
        }

        _appDbContext.Wallets.Remove(wallet);

        await _appDbContext.SaveChangesAsync();

        return true;
    }
}
