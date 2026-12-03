using Microsoft.EntityFrameworkCore;
using PersonalFinanceAPI.Data;
using PersonalFinanceAPI.DTOs.Dashboard;
using PersonalFinanceAPI.Enums;
using PersonalFinanceAPI.Interfaces;

namespace PersonalFinanceAPI.Services;

public sealed class DashboardService(AppDbContext db) : IDashboardService
{
    public async Task<DashboardResponseDto> GetDashboard(int userId, int month, int year)
    {
        var start = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = start.AddMonths(1);

        var transactions = await db.Transactions
            .AsNoTracking()
            .Include(t => t.Category)
            .Where(t => t.UserId == userId && t.CreateAt >= start && t.CreateAt < end)
            .ToListAsync();

        var income = transactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
        var expense = transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);

        var walletBalance = await db.Wallets
            .Where(w => w.UserId == userId)
            .SumAsync(w => (decimal?)w.Balance) ?? 0m;

        return new DashboardResponseDto
        {
            Month = month,
            Year = year,
            TotalIncome = income,
            TotalExpense = expense,
            NetAmount = income - expense,
            TotalWalletBalance = walletBalance,
            ExpenseByCategory = transactions
                .Where(t => t.Type == TransactionType.Expense)
                .GroupBy(t => new { t.CategoryId, t.Category.Name })
                .Select(g => new CategorySummaryDto { CategoryId = g.Key.CategoryId, CategoryName = g.Key.Name, Amount = g.Sum(t => t.Amount) })
                .OrderByDescending(x => x.Amount).ToList(),
            IncomeByCategory = transactions
                .Where(t => t.Type == TransactionType.Income)
                .GroupBy(t => new { t.CategoryId, t.Category.Name })
                .Select(g => new CategorySummaryDto { CategoryId = g.Key.CategoryId, CategoryName = g.Key.Name, Amount = g.Sum(t => t.Amount) })
                .OrderByDescending(x => x.Amount).ToList()
        };
    }
}
