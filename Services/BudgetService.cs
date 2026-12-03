using Microsoft.EntityFrameworkCore;
using PersonalFinanceAPI.Data;
using PersonalFinanceAPI.DTOs.Budget;
using PersonalFinanceAPI.Enums;
using PersonalFinanceAPI.Interfaces;
using PersonalFinanceAPI.Models;

namespace PersonalFinanceAPI.Services;

public class BudgetService : IBudgetService
{
    private readonly AppDbContext _appDbContext;

    public BudgetService(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<List<BudgetResponseDto>> GetBudgets(int userId, int month, int year)
    {
        var budgets = await _appDbContext.Budgets
            .Include(b => b.Category)
            .Where(b => b.UserId == userId && b.Month == month && b.Year == year)
            .OrderBy(b => b.Id)
            .ToListAsync();

        return await BuildResponsesAsync(budgets, userId);
    }

    public async Task<BudgetResponseDto?> GetBudgetById(int id, int userId)
    {
        var budget = await _appDbContext.Budgets
            .Include(b => b.Category)
            .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

        if (budget is null)
            return null;

        return (await BuildResponsesAsync([budget], userId)).Single();
    }

    public async Task<BudgetResponseDto> CreateBudget(CreateBudgetDto dto, int userId)
    {
        // Danh mục phải là danh mục hệ thống hoặc do chính user tạo
        var categoryUsable = await _appDbContext.Categories
            .AnyAsync(c => c.Id == dto.CategoryId && (c.UserId == null || c.UserId == userId));

        if (!categoryUsable)
            throw new InvalidOperationException("Danh mục không tồn tại hoặc không thuộc về bạn.");

        var duplicate = await _appDbContext.Budgets.AnyAsync(b =>
            b.UserId == userId &&
            b.CategoryId == dto.CategoryId &&
            b.Month == dto.Month &&
            b.Year == dto.Year);

        if (duplicate)
            throw new InvalidOperationException("Ngân sách cho danh mục này trong tháng đã tồn tại.");

        var budget = new Budget
        {
            UserId = userId,
            CategoryId = dto.CategoryId,
            LimitAmount = dto.LimitAmount,
            Month = dto.Month,
            Year = dto.Year
        };

        _appDbContext.Budgets.Add(budget);
        await _appDbContext.SaveChangesAsync();

        return (await GetBudgetById(budget.Id, userId))!;
    }

    public async Task<BudgetResponseDto?> UpdateBudget(int id, UpdateBudgetDto dto, int userId)
    {
        var budget = await _appDbContext.Budgets
            .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

        if (budget is null)
            return null;

        budget.LimitAmount = dto.LimitAmount;
        await _appDbContext.SaveChangesAsync();

        return await GetBudgetById(id, userId);
    }

    public async Task<bool> DeleteBudget(int id, int userId)
    {
        var budget = await _appDbContext.Budgets
            .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

        if (budget is null)
            return false;

        _appDbContext.Budgets.Remove(budget);
        await _appDbContext.SaveChangesAsync();

        return true;
    }

    // ==========================================
    // Helpers
    // ==========================================

    private static DateTime MonthStart(int year, int month) =>
        new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);

    // Tính "đã chi" cho nhiều ngân sách bằng đúng một truy vấn giao dịch
    private async Task<List<BudgetResponseDto>> BuildResponsesAsync(List<Budget> budgets, int userId)
    {
        if (budgets.Count == 0)
            return [];

        var ranges = budgets
            .Select(b => MonthStart(b.Year, b.Month))
            .ToList();

        var from = ranges.Min();
        var to = ranges.Max().AddMonths(1);

        var expenses = await _appDbContext.Transactions
            .Where(t => t.UserId == userId
                        && t.Type == TransactionType.Expense
                        && t.CreateAt >= from
                        && t.CreateAt < to)
            .Select(t => new { t.CategoryId, t.CreateAt, t.Amount })
            .ToListAsync();

        return budgets.Select(b =>
        {
            var start = MonthStart(b.Year, b.Month);
            var end = start.AddMonths(1);

            var spent = expenses
                .Where(e => e.CategoryId == b.CategoryId && e.CreateAt >= start && e.CreateAt < end)
                .Sum(e => e.Amount);

            var percent = b.LimitAmount > 0
                ? Math.Round(spent / b.LimitAmount * 100, 2)
                : 0m;

            return new BudgetResponseDto
            {
                Id = b.Id,
                CategoryId = b.CategoryId,
                CategoryName = b.Category.Name,
                LimitAmount = b.LimitAmount,
                Month = b.Month,
                Year = b.Year,
                Spent = spent,
                Remaining = b.LimitAmount - spent,
                PercentUsed = percent,
                IsOverLimit = spent > b.LimitAmount
            };
        }).ToList();
    }
}
