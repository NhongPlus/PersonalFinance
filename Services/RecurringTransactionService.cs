using Microsoft.EntityFrameworkCore;
using PersonalFinanceAPI.Data;
using PersonalFinanceAPI.DTOs.Recurring;
using PersonalFinanceAPI.Enums;
using PersonalFinanceAPI.Interfaces;
using PersonalFinanceAPI.Models;

namespace PersonalFinanceAPI.Services;

public sealed class RecurringTransactionService(AppDbContext db) : IRecurringTransactionService
{
    public async Task<List<RecurringTransactionResponseDto>> GetAll(int userId) =>
        await db.RecurringTransactions.AsNoTracking().Where(r => r.UserId == userId)
            .OrderByDescending(r => r.NextOccurrence).Select(r => ToResponse(r)).ToListAsync();

    public async Task<RecurringTransactionResponseDto?> GetById(int id, int userId) =>
        await db.RecurringTransactions.AsNoTracking().Where(r => r.Id == id && r.UserId == userId)
            .Select(r => ToResponse(r)).FirstOrDefaultAsync();

    public async Task<RecurringTransactionResponseDto> Create(CreateRecurringTransactionDto dto, int userId)
    {
        if (await db.Wallets.AllAsync(w => w.Id != dto.WalletId || w.UserId != userId))
            throw new InvalidOperationException("Ví không tồn tại hoặc không thuộc về bạn.");
        if (await db.Categories.AllAsync(c => c.Id != dto.CategoryId || (c.UserId != null && c.UserId != userId)))
            throw new InvalidOperationException("Danh mục không tồn tại hoặc không thuộc về bạn.");

        var recurring = new RecurringTransaction
        {
            UserId = userId, WalletId = dto.WalletId, CategoryId = dto.CategoryId,
            Title = dto.Title.Trim(), Amount = dto.Amount, Type = dto.Type, Note = dto.Note,
            Frequency = dto.Frequency, NextOccurrence = dto.NextOccurrence.ToUniversalTime(), IsActive = true
        };
        db.RecurringTransactions.Add(recurring);
        await db.SaveChangesAsync();
        return ToResponse(recurring);
    }

    public async Task<RecurringTransactionResponseDto?> SetActive(int id, bool isActive, int userId)
    {
        var recurring = await db.RecurringTransactions.FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);
        if (recurring is null) return null;
        recurring.IsActive = isActive;
        await db.SaveChangesAsync();
        return ToResponse(recurring);
    }

    public async Task<bool> Delete(int id, int userId)
    {
        var recurring = await db.RecurringTransactions.FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);
        if (recurring is null) return false;
        db.RecurringTransactions.Remove(recurring);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<int> ProcessDue(int userId)
    {
        var now = DateTime.UtcNow;
        var due = await db.RecurringTransactions.Where(r => r.UserId == userId && r.IsActive && r.NextOccurrence <= now).ToListAsync();
        foreach (var recurring in due)
        {
            var wallet = await db.Wallets.FirstAsync(w => w.Id == recurring.WalletId);
            if (recurring.Type == TransactionType.Income) wallet.Balance += recurring.Amount;
            else wallet.Balance -= recurring.Amount;

            db.Transactions.Add(new Transaction
            {
                UserId = userId, WalletId = wallet.Id, CategoryId = recurring.CategoryId,
                Title = recurring.Title, Amount = recurring.Amount, Type = recurring.Type,
                Note = recurring.Note, CreateAt = now
            });
            recurring.NextOccurrence = Next(recurring.NextOccurrence, recurring.Frequency);
        }
        await db.SaveChangesAsync();
        return due.Count;
    }

    private static DateTime Next(DateTime value, RecurringFrequency frequency) => frequency switch
    {
        RecurringFrequency.Daily => value.AddDays(1),
        RecurringFrequency.Weekly => value.AddDays(7),
        RecurringFrequency.Monthly => value.AddMonths(1),
        RecurringFrequency.Yearly => value.AddYears(1),
        _ => value.AddMonths(1)
    };

    private static RecurringTransactionResponseDto ToResponse(RecurringTransaction r) => new()
    {
        Id = r.Id, Title = r.Title, Amount = r.Amount, Type = r.Type, CategoryId = r.CategoryId,
        WalletId = r.WalletId, Note = r.Note, Frequency = r.Frequency,
        NextOccurrence = r.NextOccurrence, IsActive = r.IsActive
    };
}
