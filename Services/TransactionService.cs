using Microsoft.EntityFrameworkCore;
using PersonalFinanceAPI.Data;
using PersonalFinanceAPI.DTOs.Common;
using PersonalFinanceAPI.DTOs.Transaction;
using PersonalFinanceAPI.Enums;
using PersonalFinanceAPI.Extensions;
using PersonalFinanceAPI.Interfaces;
using PersonalFinanceAPI.Mappings;
using PersonalFinanceAPI.Models;

namespace PersonalFinanceAPI.Services;

public class TransactionService : ITransactionService
{
    private readonly AppDbContext _appDbContext;

    public TransactionService(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    // ==========================================
    // Helpers
    // ==========================================

    // Ví phải tồn tại và thuộc về user
    private async Task<Wallet> GetOwnedWalletAsync(int walletId, int userId)
    {
        var wallet = await _appDbContext.Wallets
            .FirstOrDefaultAsync(w => w.Id == walletId && w.UserId == userId);

        return wallet ?? throw new InvalidOperationException(
            "Ví không tồn tại hoặc không thuộc về bạn.");
    }

    // Danh mục phải là danh mục hệ thống (UserId == null) hoặc do chính user tạo
    private async Task EnsureCategoryUsableAsync(int categoryId, int userId)
    {
        var exists = await _appDbContext.Categories
            .AnyAsync(c => c.Id == categoryId && (c.UserId == null || c.UserId == userId));

        if (!exists)
        {
            throw new InvalidOperationException(
                "Danh mục không tồn tại hoặc không thuộc về bạn.");
        }
    }

    // Cộng (direction = 1) hoặc hoàn tác (direction = -1) ảnh hưởng của một giao dịch lên số dư ví
    private static void ApplyToBalance(Wallet wallet, TransactionType type, decimal amount, int direction)
    {
        var delta = type == TransactionType.Income ? amount : -amount;
        wallet.Balance += delta * direction;
    }

    // Sắp xếp theo cột được phép. Luôn thêm ThenBy(Id) để thứ tự ổn định khi phân trang.
    private static IOrderedQueryable<Transaction> ApplySorting(
        IQueryable<Transaction> query,
        PagingQueryDto paging)
    {
        var sortBy = paging.SortBy?.Trim().ToLowerInvariant();

        return sortBy switch
        {
            null or "" or "date" => paging.SortDesc
                ? query.OrderByDescending(t => t.CreateAt).ThenByDescending(t => t.Id)
                : query.OrderBy(t => t.CreateAt).ThenBy(t => t.Id),

            "amount" => paging.SortDesc
                ? query.OrderByDescending(t => t.Amount).ThenByDescending(t => t.Id)
                : query.OrderBy(t => t.Amount).ThenBy(t => t.Id),

            "title" => paging.SortDesc
                ? query.OrderByDescending(t => t.Title).ThenByDescending(t => t.Id)
                : query.OrderBy(t => t.Title).ThenBy(t => t.Id),

            _ => throw new InvalidOperationException("sortBy chỉ nhận: date, amount, title.")
        };
    }

    // ==========================================
    // Read
    // ==========================================

    public async Task<PagedResultDto<TransactionResponseDto>> GetAllTransactions(
        int userId,
        PagingQueryDto paging)
    {
        var query = _appDbContext.Transactions
            .Where(t => t.UserId == userId);

        return await ApplySorting(query, paging)
            .Select(TransactionMappings.ToResponse)
            .ToPagedResultAsync(paging);
    }

    public async Task<TransactionResponseDto?> GetTransactionById(int idTran, int userId)
    {
        var trans = await _appDbContext.Transactions
            .FirstOrDefaultAsync(t => t.Id == idTran && t.UserId == userId);

        return trans?.ToResponseDto();
    }

    public async Task<PagedResultDto<TransactionResponseDto>> FilterTransactions(
        int userId,
        FilterTransactionDto filter)
    {
        var query = _appDbContext.Transactions
            .Where(t => t.UserId == userId);

        if (!string.IsNullOrWhiteSpace(filter.Title))
        {
            query = query.Where(t => t.Title.Contains(filter.Title));
        }

        if (filter.MinAmount.HasValue)
        {
            query = query.Where(t => t.Amount >= filter.MinAmount.Value);
        }

        if (filter.MaxAmount.HasValue)
        {
            query = query.Where(t => t.Amount <= filter.MaxAmount.Value);
        }

        if (filter.Type.HasValue)
        {
            query = query.Where(t => t.Type == filter.Type.Value);
        }

        if (filter.CategoryId.HasValue)
        {
            query = query.Where(t => t.CategoryId == filter.CategoryId.Value);
        }

        if (filter.WalletId.HasValue)
        {
            query = query.Where(t => t.WalletId == filter.WalletId.Value);
        }

        if (filter.StartDate.HasValue)
        {
            var from = DateTime.SpecifyKind(filter.StartDate.Value.Date, DateTimeKind.Utc);
            query = query.Where(t => t.CreateAt >= from);
        }

        if (filter.EndDate.HasValue)
        {
            // EndDate bao gồm cả ngày đó, nên lấy điều kiện nhỏ hơn đầu ngày hôm sau
            var to = DateTime.SpecifyKind(filter.EndDate.Value.Date.AddDays(1), DateTimeKind.Utc);
            query = query.Where(t => t.CreateAt < to);
        }

        return await ApplySorting(query, filter)
            .Select(TransactionMappings.ToResponse)
            .ToPagedResultAsync(filter);
    }

    public async Task<List<TransactionResponseDto>> GetMonthlyTransactions(int userId, int month, int year)
    {
        // Khoảng [đầu tháng, đầu tháng sau) theo UTC, khớp với kiểu timestamptz trong DB
        var startDate = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var endDate = startDate.AddMonths(1);

        return await _appDbContext.Transactions
            .Where(t => t.UserId == userId
                        && t.CreateAt >= startDate
                        && t.CreateAt < endDate)
            .OrderByDescending(t => t.CreateAt)
            .Select(TransactionMappings.ToResponse)
            .ToListAsync();
    }

    public async Task<List<TransactionResponseDto>> GetTransactionsByCategory(int category, int userId)
    {
        return await _appDbContext.Transactions
            .Where(t => t.CategoryId == category && t.UserId == userId)
            .OrderByDescending(t => t.CreateAt)
            .Select(TransactionMappings.ToResponse)
            .ToListAsync();
    }

    // ==========================================
    // Write
    // ==========================================

    public async Task<TransactionResponseDto> CreateTransaction(CreateTransactionDto trans, int userId)
    {
        var wallet = await GetOwnedWalletAsync(trans.WalletId, userId);
        await EnsureCategoryUsableAsync(trans.CategoryId, userId);

        var newTransaction = new Transaction
        {
            Title = trans.Title,
            Amount = trans.Amount,
            Type = trans.Type,
            CategoryId = trans.CategoryId,
            WalletId = trans.WalletId,
            Note = trans.Note,
            UserId = userId,
            CreateAt = DateTime.UtcNow
        };

        ApplyToBalance(wallet, newTransaction.Type, newTransaction.Amount, 1);

        // Một SaveChanges: EF Core tự bọc thay đổi giao dịch và số dư trong cùng một DB transaction
        _appDbContext.Transactions.Add(newTransaction);
        await _appDbContext.SaveChangesAsync();

        return newTransaction.ToResponseDto();
    }

    public async Task<TransactionResponseDto?> UpdateTransaction(
        int idTran,
        UpdateTransactionDto trans,
        int userId)
    {
        var existing = await _appDbContext.Transactions
            .FirstOrDefaultAsync(t => t.Id == idTran && t.UserId == userId);

        if (existing is null)
            return null;

        var newWallet = await GetOwnedWalletAsync(trans.WalletId, userId);
        await EnsureCategoryUsableAsync(trans.CategoryId, userId);

        // Hoàn tác ảnh hưởng cũ lên ví cũ, rồi áp ảnh hưởng mới lên ví mới.
        // Nếu cùng một ví, EF Core trả về cùng một instance nên kết quả vẫn đúng.
        var oldWallet = await _appDbContext.Wallets
            .FirstAsync(w => w.Id == existing.WalletId);

        ApplyToBalance(oldWallet, existing.Type, existing.Amount, -1);
        ApplyToBalance(newWallet, trans.Type, trans.Amount, 1);

        existing.Title = trans.Title;
        existing.Amount = trans.Amount;
        existing.Type = trans.Type;
        existing.CategoryId = trans.CategoryId;
        existing.WalletId = trans.WalletId;
        existing.Note = trans.Note;

        await _appDbContext.SaveChangesAsync();

        return existing.ToResponseDto();
    }

    public async Task<bool> DeleteTransaction(int idTran, int userId)
    {
        var existing = await _appDbContext.Transactions
            .FirstOrDefaultAsync(t => t.Id == idTran && t.UserId == userId);

        if (existing is null)
            return false;

        var wallet = await _appDbContext.Wallets
            .FirstAsync(w => w.Id == existing.WalletId);

        ApplyToBalance(wallet, existing.Type, existing.Amount, -1);

        _appDbContext.Transactions.Remove(existing);
        await _appDbContext.SaveChangesAsync();

        return true;
    }
}
