using PersonalFinanceAPI.DTOs.Dashboard;

namespace PersonalFinanceAPI.Interfaces;

public interface IDashboardService
{
    Task<DashboardResponseDto> GetDashboard(int userId, int month, int year);
}
