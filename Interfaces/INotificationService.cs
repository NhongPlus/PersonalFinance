using PersonalFinanceAPI.DTOs.Notification;

namespace PersonalFinanceAPI.Interfaces;

public interface INotificationService
{
    Task<List<NotificationResponseDto>> GetAll(int userId);
    Task<int> GetUnreadCount(int userId);
    Task<bool> MarkAsRead(int id, int userId);
    Task GenerateBudgetNotifications(int userId);
}
