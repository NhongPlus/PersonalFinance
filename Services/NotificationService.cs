using Microsoft.EntityFrameworkCore;
using PersonalFinanceAPI.Data;
using PersonalFinanceAPI.DTOs.Notification;
using PersonalFinanceAPI.Enums;
using PersonalFinanceAPI.Interfaces;
using PersonalFinanceAPI.Models;

namespace PersonalFinanceAPI.Services;

public sealed class NotificationService(AppDbContext db) : INotificationService
{
    public async Task<List<NotificationResponseDto>> GetAll(int userId) =>
        await db.Notifications.AsNoTracking().Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt).Select(n => new NotificationResponseDto
            {
                Id = n.Id, Title = n.Title, Message = n.Message,
                IsRead = n.IsRead, CreatedAt = n.CreatedAt
            }).ToListAsync();

    public Task<int> GetUnreadCount(int userId) =>
        db.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead);

    public async Task<bool> MarkAsRead(int id, int userId)
    {
        var notification = await db.Notifications.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);
        if (notification is null) return false;
        notification.IsRead = true;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task GenerateBudgetNotifications(int userId)
    {
        var now = DateTime.UtcNow;
        var budgets = await db.Budgets.Include(b => b.Category)
            .Where(b => b.UserId == userId && b.Month == now.Month && b.Year == now.Year).ToListAsync();

        foreach (var budget in budgets)
        {
            var start = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var spent = await db.Transactions.Where(t =>
                t.UserId == userId && t.CategoryId == budget.CategoryId &&
                t.Type == TransactionType.Expense && t.CreateAt >= start).SumAsync(t => (decimal?)t.Amount) ?? 0m;
            if (spent <= budget.LimitAmount) continue;

            var title = $"Vượt ngân sách: {budget.Category.Name}";
            var exists = await db.Notifications.AnyAsync(n => n.UserId == userId && n.Title == title &&
                n.CreatedAt >= start);
            if (exists) continue;

            db.Notifications.Add(new Notification
            {
                UserId = userId, Title = title,
                Message = $"Đã chi {spent:N0} / hạn mức {budget.LimitAmount:N0}.",
                CreatedAt = now
            });
        }
        await db.SaveChangesAsync();
    }
}
