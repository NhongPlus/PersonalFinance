using Microsoft.EntityFrameworkCore;
using PersonalFinanceAPI.Data;
using PersonalFinanceAPI.DTOs.Goal;
using PersonalFinanceAPI.Interfaces;
using PersonalFinanceAPI.Models;

namespace PersonalFinanceAPI.Services;

public sealed class SavingsGoalService(AppDbContext db) : ISavingsGoalService
{
    public async Task<List<SavingsGoalResponseDto>> GetAll(int userId) =>
        await db.SavingsGoals.AsNoTracking().Where(g => g.UserId == userId)
            .OrderBy(g => g.Id).Select(g => ToResponse(g)).ToListAsync();

    public async Task<SavingsGoalResponseDto?> GetById(int id, int userId) =>
        await db.SavingsGoals.AsNoTracking().Where(g => g.Id == id && g.UserId == userId)
            .Select(g => ToResponse(g)).FirstOrDefaultAsync();

    public async Task<SavingsGoalResponseDto> Create(CreateSavingsGoalDto dto, int userId)
    {
        var goal = new SavingsGoal
        {
            UserId = userId, Name = dto.Name.Trim(), TargetAmount = dto.TargetAmount,
            CurrentAmount = dto.CurrentAmount, TargetDate = dto.TargetDate,
            IsCompleted = dto.CurrentAmount >= dto.TargetAmount
        };
        db.SavingsGoals.Add(goal);
        await db.SaveChangesAsync();
        return ToResponse(goal);
    }

    public async Task<SavingsGoalResponseDto?> Contribute(int id, decimal amount, int userId)
    {
        if (amount <= 0) throw new InvalidOperationException("Số tiền đóng góp phải lớn hơn 0.");
        var goal = await db.SavingsGoals.FirstOrDefaultAsync(g => g.Id == id && g.UserId == userId);
        if (goal is null) return null;
        goal.CurrentAmount += amount;
        goal.IsCompleted = goal.CurrentAmount >= goal.TargetAmount;
        await db.SaveChangesAsync();
        return ToResponse(goal);
    }

    public async Task<bool> Delete(int id, int userId)
    {
        var goal = await db.SavingsGoals.FirstOrDefaultAsync(g => g.Id == id && g.UserId == userId);
        if (goal is null) return false;
        db.SavingsGoals.Remove(goal);
        await db.SaveChangesAsync();
        return true;
    }

    private static SavingsGoalResponseDto ToResponse(SavingsGoal g) => new()
    {
        Id = g.Id, Name = g.Name, TargetAmount = g.TargetAmount, CurrentAmount = g.CurrentAmount,
        RemainingAmount = Math.Max(0, g.TargetAmount - g.CurrentAmount),
        PercentCompleted = g.TargetAmount > 0 ? Math.Round(g.CurrentAmount / g.TargetAmount * 100, 2) : 0,
        TargetDate = g.TargetDate, IsCompleted = g.IsCompleted
    };
}
